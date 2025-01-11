(* An interpreter for Fasto. *)

module Interpreter

(*

An interpreter executes a (Fasto) program by inspecting the abstract syntax
tree of the program, and doing what needs to be done in another programming
language (F#).

As mentioned in AbSyn.fs, some Fasto expressions are implicitly typed. The
interpreter infers the missing types, and checks the types of the operands
before performing any Fasto operation. Some type errors might still occur though.

Any valid Fasto program must contain a "main" function, which is the entry
point of the program. The return value of this function is the result of the
Fasto program.

The main function of interest in this module is:

  val evalProg : AbSyn.UntypedProg -> AbSyn.Value

*)

open System
open AbSyn

(* An exception for reporting run-time errors. *)
exception MyError of string * Position

type FunTable = SymTab.SymTab<UntypedFunDec>
type VarTable = SymTab.SymTab<Value>
type TypeVarTable = SymTab.SymTab<Type> // A type var needs to bind to some CONCRETE Type. (Basically the transitive closure)
type ConstantTables = { ttab: TypeTable; ctab: ConsTable; ftab: FunTable}
(* Build a function table, which associates a function names with function
   declarations. *)
let rec buildFtab (fdecs : UntypedFunDec list) : FunTable =
  match fdecs with
  | [] -> let p  = (0, 0)
          let ch = 'a'
          let fdec_chr = FunDec ("chr", [], Type (Base Char), [Param (Variable "n", Type (Base Int)) ], Constant (CharVal ch, p), p)
          let fdec_ord = FunDec ("ord", [], Type (Base Int),  [Param (Variable "c", Type (Base Char))], Constant (IntVal   1, p), p)
          SymTab.fromList [("chr", fdec_chr); ("ord", fdec_ord)]
  | ( fdcl::fs ) ->
    (* Bind the user-defined functions, in reverse order. *)
    let fid   = getFunName fdcl
    let pos   = getFunPos fdcl
    let ftab  = buildFtab fs
    match SymTab.lookup fid ftab with
    | None        -> SymTab.bind fid fdcl ftab
    | Some ofdecl ->
        (* Report the first occurrence of the name. *)
        raise (MyError ("Already defined function: "+fid, getFunPos ofdecl))

let getTypeFromCons (const_tabs : ConstantTables) (cons : ConsName) (pos : Position) =
  let (ttab, ctab) = (const_tabs.ttab, const_tabs.ctab)
  match SymTab.lookup cons ctab with
  | Some tp_id ->
    match SymTab.lookup tp_id ttab with
    | Some (tp_pars, tp_in_tpdec) -> (tp_id, tp_pars, tp_in_tpdec)
    | None -> failwith (sprintf "TypeId %s for constructor %s is not in Type Table" tp_id cons)
  | None -> raise (MyError(sprintf "Constructor %s is not defined" cons, pos))

let rec absTypeToType ttab tvtab abstp pos : Type =
  match abstp with
  | Base btp -> Base btp
  | Tuple abstps -> Tuple (List.map (fun abstp -> absTypeToType ttab tvtab abstp pos) abstps)
  | Array abstp -> Array (absTypeToType ttab tvtab abstp pos)
  | TypeVar s -> 
    match SymTab.lookup s tvtab with
    | Some tp -> tp
    | _ -> raise (MyError(sprintf "Unbound type variabe: %s is being used" s, pos))
  | TypeId (id, abstp_args) ->
    let tp_args = List.map (fun abstp -> absTypeToType ttab tvtab abstp pos) abstp_args
    TypeId (id, tp_args)
  
let rec unTypeToType ttab tvtab untp pos : Type =
  match untp with
  | Unit -> failwithf "Untype was expected to be Type of AbsType but was Unit. This should not be possible after parsing. At position %A" pos
  | Type abstp -> absTypeToType ttab tvtab abstp pos

(* Check whether a value matches a type. *)
let rec typeMatch (ttab : TypeTable) (tpval : Type * Value) : bool =
    match tpval with
    | ( Base Int,  IntVal _ ) -> true
    | ( Base Bool, BoolVal _) -> true
    | ( Base Char, CharVal _) -> true
    | ( Array t, ArrayVal (vals, tp) ) ->
      (t = tp) && (List.map (fun value -> typeMatch ttab (t, value)) vals |> List.fold (&&) true)
    | (Tuple t, TupleVal vs) when t.Length = vs.Length ->
      List.fold2 (fun b t v -> b && (typeMatch ttab (t, v))) true t vs
    | (TypeId (id, tp_args), v) ->
      match SymTab.lookup id ttab with
      | Some (tp_pars, tp_in_tpdec) ->
        let tvtab = SymTab.fromList (List.zip tp_pars tp_args)
        match tp_in_tpdec with
        | Alias abstp ->
          let tp = absTypeToType ttab tvtab abstp (0,0)
          typeMatch ttab (tp, v)
        | Sum cons_abstp_opt_lst ->
          match v with
          | SumVal (cons, val_opt, _) ->
            let cons_tp_opt_opt = List.tryFind (fun (cons', _) -> cons' = cons) cons_abstp_opt_lst
            match cons_tp_opt_opt with
            | Some (cons', tp_opt) ->
              match (tp_opt, val_opt) with
              | (None, None) -> true
              | (Some abstp, Some v) ->
                typeMatch ttab (absTypeToType ttab tvtab abstp (0,0), v)
              | _ -> false
            | None -> false
          | _ -> false
      | None -> raise (MyError((sprintf "Type %s not defined" id), (0,0)))
    | (_, _) -> false

let reportBadType (str : string)
                  (want : string)
                  (v    : Value)
                  (pos  : Position) =
    let msg = "Bad type for " + str + ": expected " + want + ", but got " +
              ppType (valueType v) + " (" + (ppVal 0 v) + ")"
    raise (MyError(msg, pos))

let reportBadValue (str  : string)
                   (want : Value)
                   (v    : Value)
                   (pos  : Position ) =
    let msg = "Bad value for " + str + ": expected " + (ppVal 0 want) + ", but got " + (ppVal 0 v)
    raise (MyError(msg, pos))

let reportWrongValuePat (str : string)
                        (want : Pat)
                        (v : Value)
                        (pos : Position) =
    let msg = "Bad " + str + " for pattern: " + (ppPat 0 want) + " got value: " + (ppVal 0 v)
    raise (MyError(msg, pos))

let reportTypePatternWrong place tExp pat pos =
  raise (MyError (("Mismatch in " + place + ": pattern expected value with shape " +
               (ppPat 0 pat) + ", but got value of type " + (ppType tExp)), pos))

let reportWrongType str tp v pos = reportBadType str (ppType tp) v pos

let reportNonArray str v pos = reportBadType str "an array" v pos

let reportNonTuple str v pos = reportBadType str "a tuple" v pos

let checkPattern (pos : Position) where_str (pat : Pat) (tp : Type) =
  let rec checkPatterHelper (pat' : Pat) (tp' : Type) =
    match (pat', tp') with
    | (Variable _, Base _)   | (Wildcard, Base _)
    | (Variable _, Array _)  | (Wildcard, Array _) 
    | (Variable _, TypeId _) | (Wildcard, TypeId _)
    | (Variable _, Tuple _)  | (Wildcard, Tuple _) -> ()
    | (TuplePat pats, Tuple tps) -> List.iter2 checkPatterHelper pats tps 
    | _ -> reportTypePatternWrong where_str tp pat pos
  checkPatterHelper pat tp

let bindPattern (pos : Position) (vtab : VarTable) (pat : Pat) (v : Value) : VarTable =
  let rec bindPatternHelper (vtab : VarTable) (pat' : Pat) (v' : Value) : VarTable = // Helper is to give better error-messages (so we get the full pattern and value)
    match pat' with
    | Wildcard -> vtab
    | Variable id ->
      SymTab.bind id v' vtab
    | TuplePat pats ->
      // We want to check that the pattern has appropriate dimensions with regards to the value
      // We can do this by checking the length and then recursively bind the values in the tuples
      match v' with
      | TupleVal vals ->
        if (List.length vals) = (List.length pats) then
          List.fold2 bindPatternHelper vtab pats vals // This will catch if any of the dimensions do not fit futher down.
        else
          reportWrongValuePat "dimensions" pat v pos // IF we have a let (a,b,(c,d,e)) = (1,2,(3,4)) in ... this will result in the error "Bad dimensions for tuple value, pattern was: (c, d, e) but got tuple value: (3, 4)" and some position information.
      | _ -> reportWrongValuePat "value" pat v pos
  bindPatternHelper vtab pat v

(* Bind the formal parameters of a function declaration to actual parameters in
   a new vtab. *)
let bindParams (fargs : Param<Untype> list)
                   (ttab  : TypeTable)
                   (tvtab : TypeVarTable)
                   (aargs : Value list)
                   (fid   : String)
                   (pdec  : Position)
                   (pcall : Position) : VarTable =
  if (List.length fargs) <> (List.length aargs) then
    raise (MyError("Number of formal and actual params do not match in call to "+fid,
                              pcall))
  else
    let pats = List.map (fun (Param (pat, _)) -> pat) fargs
    // Check the same argument name is not used multiple times
    let names_num =  List.collect extractNamesFromPattern pats
                  |> List.countBy id
    List.iter (fun (name, n) ->
                if n > 1 then
                  raise (MyError( "Formal argument is already in symbol table!"+
                                          " In function: "+fid+" formal argument: "+name
                                        , pdec ))                
              ) names_num
    // Check types of arguments and types of values match
    List.iter (fun (Param (pat, absfatp), v) ->
                let absfatp = untypeToAbsType absfatp
                let fatp = absTypeToType ttab tvtab absfatp pcall
                if not (typeMatch ttab (fatp, v)) then
                  reportWrongType ("argument " + (ppPat 0 pat) + " of function " + fid) fatp v pcall
              ) (List.zip fargs aargs)
    List.fold2 (bindPattern pcall) (SymTab.empty ()) pats aargs

let rec bindLet (pos : Position) where_str (vtab : VarTable) (pat : Pat) (v : Value) : VarTable = // We evaluate the pattern as F# does.
  // Check none of the variable names in the pattern are not the same
  let names_num = extractNamesFromPattern pat |> List.countBy id
  List.iter (fun (name, n) ->
              if n > 1 then
                raise (MyError(sprintf "Variable name %s is used multiple times in same %s-pattern." name where_str, pos ))
              else ()
            ) names_num
  bindPattern pos vtab pat v

(* Interpreter for Fasto expressions:
    1. vtab holds bindings between variable names and
       their interpreted value (Fasto.Value).
    2. ftab holds bindings between function names and
       function declarations (Fasto.FunDec).
    3. Returns the interpreted value. *)
let rec evalExp (e : UntypedExp, vtab : VarTable, const_tabs    : ConstantTables, tvtab : TypeVarTable) : Value =
  let (ttab, ctab, ftab) = (const_tabs.ttab, const_tabs.ctab, const_tabs.ftab)
  match e with
  | Constant (v,_) -> v
  | ArrayLit (l, t, pos) ->
        let els = (List.map (fun x -> evalExp(x, vtab, const_tabs, tvtab)) l)
        let elt = match els with
                  | []   -> Base Int (* Arbitrary *)
                  | v::_ -> valueType v
        ArrayVal (els, elt)
  | TupleLit (l, _, pos) ->
        let els = List.map (fun x -> evalExp(x, vtab, const_tabs, tvtab)) l
        TupleVal els
  | StringLit(s, pos) -> // POSSIBLE SIMPLY REMOVE THIS <3
        let cvs = List.map (fun c -> CharVal c) (Seq.toList s)
        ArrayVal (cvs, Base Char)
  | SumLit (cons, untp_lst_opt, exp_opt, pos) ->
        // What do we need to check:
        // - That the constructor exists.
        let (tp_id, _, cons_tp_in_tpdec) = getTypeFromCons const_tabs cons pos
        let cons_tps_opt_lst =
          match cons_tp_in_tpdec with
          | Sum (cons_tps_opt_lst) -> cons_tps_opt_lst
          | _ -> failwith "ConsTable contained a non-sum type type."

        // - Its expression has the correct type. (This is done through typeMatch)
        let tp_args = Option.map (List.map (fun untp -> unTypeToType ttab tvtab untp pos)) untp_lst_opt |> Option.defaultValue []
        let cons_tp = TypeId (tp_id, tp_args)
        let val_opt = Option.map (fun exp -> evalExp (exp, vtab, const_tabs, tvtab)) exp_opt
        let sum_val = SumVal (cons, val_opt, cons_tp)
        if typeMatch ttab (cons_tp, sum_val) then sum_val
        else reportWrongType "Sum Type literal" cons_tp sum_val pos
  | Var(id, pos) ->
        let res = SymTab.lookup id vtab
        match res with
        | None   -> raise (MyError("Unknown variable "+id, pos))
        | Some m -> m
  | Plus(e1, e2, pos) ->
        let res1   = evalExp(e1, vtab, const_tabs, tvtab)
        let res2   = evalExp(e2, vtab, const_tabs, tvtab)
        match (res1, res2) with
        | (IntVal n1, IntVal n2) -> IntVal (n1+n2)
        | (IntVal _, _) -> reportWrongType "right operand of +" (Base Int) res2 (expPos e2)
        | (_, _) -> reportWrongType "left operand of +" (Base Int) res1 (expPos e1)
  | Minus(e1, e2, pos) ->
        let res1   = evalExp(e1, vtab, const_tabs, tvtab)
        let res2   = evalExp(e2, vtab, const_tabs, tvtab)
        match (res1, res2) with
        | (IntVal n1, IntVal n2) -> IntVal (n1-n2)
        | (IntVal _, _) -> reportWrongType "right operand of -" (Base Int) res2 (expPos e2)
        | (_, _) -> reportWrongType "left operand of -" (Base Int) res1 (expPos e1)
  | Times(e1, e2, pos) ->
        let res1   = evalExp(e1, vtab, const_tabs, tvtab)
        let res2   = evalExp(e2, vtab, const_tabs, tvtab)
        match (res1, res2) with
        | (IntVal n1, IntVal n2) -> IntVal (n1*n2)
        | (IntVal _, _) -> reportWrongType "right operand of *" (Base Int) res2 (expPos e2)
        | (_, _) -> reportWrongType "left operand of *" (Base Int) res1 (expPos e1)
  | Divide(e1, e2, pos) ->
        let res1   = evalExp(e1, vtab, const_tabs, tvtab)
        let res2   = evalExp(e2, vtab, const_tabs, tvtab)
        match (res1, res2) with
        | (IntVal _, IntVal 0) -> raise (MyError ("Division by 0. ", pos))
        | (IntVal n1, IntVal n2) -> IntVal (n1/n2)
        | (IntVal _, _) -> reportWrongType "right operand of /" (Base Int) res2 (expPos e2)
        | (_, _) -> reportWrongType "left operand of /" (Base Int) res1 (expPos e1)
  | And (e1, e2, pos) ->
      let res1 = evalExp(e1, vtab, const_tabs, tvtab)
      match res1 with
      | BoolVal true ->
        let res2 = evalExp(e2, vtab, const_tabs, tvtab)
        match res2 with
        | BoolVal _ -> res2
        | _ -> reportWrongType "right operand of and" (Base Bool) res2 (expPos e2)
      | BoolVal false -> BoolVal false
      | _ -> reportWrongType "left operand of and" (Base Bool) res1 (expPos e1)
  | Or (e1, e2, pos) ->
      let res1 = evalExp(e1, vtab, const_tabs, tvtab)
      match res1 with
      | BoolVal true -> BoolVal true
      | BoolVal false ->
        let res2 = evalExp(e2, vtab, const_tabs, tvtab)
        match res2 with
        | BoolVal _ -> res2
        | _ -> reportWrongType "right operand of or" (Base Bool) res2 (expPos e2)
      | _ -> reportWrongType "left operand of or" (Base Bool) res1 (expPos e1)
  | Not(e, pos) ->
      let res = evalExp(e, vtab, const_tabs, tvtab)
      match res with
      | BoolVal a -> BoolVal (not a)
      | _ -> reportWrongType "operand of not" (Base Bool) res (expPos e)
  | Negate(e, pos) ->
      let res = evalExp(e, vtab, const_tabs, tvtab)
      match res with
      | IntVal a -> IntVal (-a)
      | _ -> reportWrongType "operand of ~" (Base Int) res (expPos e)
  | Equal(e1, e2, _, pos) ->
        let r1 = evalExp(e1, vtab, const_tabs, tvtab)
        let r2 = evalExp(e2, vtab, const_tabs, tvtab)
        match (r1, r2) with
        | (IntVal  n1, IntVal  n2)   -> BoolVal (n1 = n2)
        | (BoolVal b1, BoolVal b2)   -> BoolVal (b1 = b2)
        | (CharVal c1, CharVal c2)   -> BoolVal (c1 = c2)
        | (ArrayVal (a1, t1) , ArrayVal (a2, t2)) when t1 = t2 ->
          BoolVal (a1 = a2)
        | (TupleVal t1, TupleVal t2) ->
          let tps_t1 = List.map valueType t1
          let tps_t2 = List.map valueType t2
          if tps_t1 = tps_t2 then
            BoolVal (t1 = t2)
          else reportWrongType "operands of = do not match" (Tuple tps_t1) r2 pos
        | (SumVal (cons1, val_opt1, tp1) , SumVal (cons2, val_opt2, tp2)) ->
          BoolVal ((cons1 = cons2) && (val_opt1 = val_opt2) && (tp1 = tp2))
        | (_, _) -> reportWrongType "operands of = do not match" (valueType r1) r2 pos
  | Less(e1, e2, pos) ->
        let r1 = evalExp(e1, vtab, const_tabs, tvtab)
        let r2 = evalExp(e2, vtab, const_tabs, tvtab)
        match (r1, r2) with
        | (IntVal  n1,    IntVal  n2  ) -> BoolVal (n1 < n2)
        | (BoolVal false, BoolVal true) -> BoolVal true
        | (BoolVal _,     BoolVal _   ) -> BoolVal false
        | (CharVal c1,    CharVal c2  ) -> BoolVal ( (int c1) < (int c2) )
        | (ArrayVal _, _) -> reportBadType "left operand of <" "a base type" r1 pos
        | (_, _) -> reportWrongType "right operand of <" (valueType r1) r2 pos
  | If(e1, e2, e3, pos) ->
        let cond = evalExp(e1, vtab, const_tabs, tvtab)
        match cond with
        | BoolVal true  -> evalExp(e2, vtab, const_tabs, tvtab)
        | BoolVal false -> evalExp(e3, vtab, const_tabs, tvtab)
        | other         -> reportWrongType "if condition" (Base Bool) cond (expPos e1)
  | Case (match_exp, _, cases, pos) ->
    // Checking that the cases are correct themselves.
    let (cons_lst, pat_opt_lst, cons_exps) = List.unzip3 cases
    // Check that all cases map to the same TypeId.
    let (tp_pars, tp_id, cons_abstp_opt_lst)  = 
      List.map (fun cons -> 
        let (tp_id, _, _) = getTypeFromCons const_tabs cons pos in tp_id
      ) cons_lst 
      |> Set.ofList 
      |> function 
          | s when (Set.count s) = 1 ->
            let tp_id = Set.minElement s 
            match SymTab.lookup tp_id ttab with
            | Some (tp_pars, Sum cons_abstp_opt_lst) -> (tp_pars, tp_id, cons_abstp_opt_lst)
            | _ -> failwith "Type of constructors in case-of was not sum type"
          | _ -> raise (MyError ("Types of constructors in case-of do not match", pos))
    // Check that the constructors that binds values, actually need values and vice versa.
    let checkCases match_tp_args = 
      let (const_lst_from_tp, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
      if cons_lst.Length < const_lst_from_tp.Length then
        let missing_cases = Set.difference (Set.ofList const_lst_from_tp) (Set.ofList cons_lst) |> Set.toList
        raise (MyError ((sprintf "Missing cases: %s for the sum type %s" (String.concat ", " missing_cases) tp_id), pos))
      elif cons_lst.Length > const_lst_from_tp.Length then
        let undefinded_cases = Set.difference (Set.ofList cons_lst) (Set.ofList const_lst_from_tp) |> Set.toList
        raise (MyError ((sprintf "The cases: %s are not defined for the sum type %s" (String.concat ", " undefinded_cases) tp_id), pos))
      else
        let match_tp_tvtab = SymTab.fromList (List.zip tp_pars match_tp_args)
        List.iter2 (fun (case_cons, pat_opt) (cons, abstp_opt) ->
          if case_cons = cons then
            match (pat_opt, abstp_opt) with
            | (Some pat, Some abstp) -> checkPattern pos (sprintf "%s case" case_cons) pat (absTypeToType ttab match_tp_tvtab abstp pos)
            | (None, None) -> ()
            | (Some _, None) -> 
              raise (MyError (sprintf "Constructor %s has no payload but has pattern" cons, pos))
            | (None, Some _) -> 
              raise (MyError (sprintf "Constructor %s has payload but has no pattern" cons, pos))
          else 
            raise (MyError (sprintf "Costructors have to come in the order they are defined, expected %s but was %s" 
              cons case_cons, pos))
        ) (List.zip cons_lst pat_opt_lst) cons_abstp_opt_lst
      

    // Evaluate the match_exp
    let match_v = evalExp (match_exp, vtab, const_tabs, tvtab)
    // Finds its constructor and bind the possible value (if Some)
    match match_v with
    | SumVal (cons', v_opt, tp) ->
      match tp with
      | TypeId (tp_id', tp_args) when tp_id' = tp_id ->
        checkCases tp_args
        let (_, pat_opt, cons_exp) = List.find (fun (cons,_,_) -> cons = cons') cases
        let vtab' =
          match (pat_opt, v_opt) with
          | (Some pat, Some v) -> bindLet pos "case" vtab pat v
          | (None, None) -> vtab
          | _ -> failwith "Incongruency between expected payload. Should have been caught above."
        evalExp (cons_exp, vtab', const_tabs, tvtab)
      | TypeId (tp_id', tp_args) -> raise (MyError (sprintf "Constructors in case-exp expect the type to be of %s but scrutinee expression had type %s" tp_id (ppType tp), pos))
      | _ -> failwith "SumVal type was not TypeId."
    | _ -> failwith "Type of expression is not sum type and was not caught above."
  | Apply(fid, abstp_args_opt, args_tps, pos) ->
        let (args, _) = List.unzip args_tps
        let evargs = List.map (fun e -> evalExp(e, vtab, const_tabs, tvtab)) args
        match (SymTab.lookup fid ftab) with
        | Some f -> callFunWithVtable(f, evargs, SymTab.empty(), const_tabs, tvtab, abstp_args_opt, pos)
        | None   -> raise (MyError("Call to unknown function "+fid, pos))
  | Let (pat, e1, _, e2, pos) ->
        let res = evalExp(e1, vtab, const_tabs, tvtab)
        // Now we need to handle the pattern match on the result
        let nvtab = bindLet pos "let" vtab pat res
        evalExp(e2, nvtab, const_tabs, tvtab)
  | Index(a_e, i_e, tp, pos) ->
        let arrv = evalExp(a_e, vtab, const_tabs, tvtab)
        let indv = evalExp(i_e, vtab, const_tabs, tvtab)
        match (arrv, indv) with
        | (ArrayVal(lst, tp), IntVal ind) ->
              let len = List.length lst
              if 0 <= ind && ind < len
              then lst.Item ind
              else let msg = sprintf "Array index out of bounds! Array length: %i, index: %i" len ind
                   raise (MyError( msg, pos ))
        | (m, IntVal _) -> reportNonArray ("indexing into " + (ppExp ppUntype 0 a_e)) m pos
        | (_, _) -> reportWrongType "indexing expression" (Base Int) indv pos
  | TupleEntry (e, e_tp, i, pos) ->
        let tup = evalExp(e, vtab, const_tabs, tvtab)
        match tup with
        | TupleVal tp-> 
          let len = List.length tp
          if 0 <= i && i < len then
            tp[i]
          else
            let msg = sprintf "Tuple index out of bounds! Tuple of length: %i, index: %i" len i
            raise (MyError( msg, pos ))
        | m -> reportNonTuple ("indexing into "+ (ppExp ppUntype 0 e)) m pos
  | Iota (e, pos) ->
        let sz = evalExp(e, vtab, const_tabs, tvtab)
        match sz with
        | IntVal size ->
            if size >= 0
            then ArrayVal( List.map (fun x -> IntVal x) [0..size-1], Base Int )
            else let msg = sprintf "Argument of \"iota\" is negative: %i" size
                 raise (MyError(msg, pos))
        | _ -> reportWrongType "argument of \"iota\"" (Base Int) sz pos
  | Length (e, _, pos) ->
        let arr = evalExp(e, vtab, const_tabs, tvtab)
        match arr with
        | ArrayVal (lst, _) -> IntVal (List.length lst)
        | _ -> reportNonArray "argument of \"length\"" arr pos
  | Map (farg, arrexp, _, _, pos) ->
        let arr  = evalExp(arrexp, vtab, const_tabs, tvtab)
        let farg_ret_type = rtpFunArg farg const_tabs tvtab pos
        match arr with
        | ArrayVal (lst,tp1) ->
              let mlst = List.map (fun x -> evalFunArg (farg, vtab, const_tabs, tvtab, pos, [x])) lst
              ArrayVal (mlst, farg_ret_type)
        | otherwise -> reportNonArray "2nd argument of \"map\"" arr pos
  | Reduce (farg, ne, arrexp, tp, pos) ->
        let farg_ret_type = rtpFunArg farg const_tabs tvtab pos
        let arr  = evalExp(arrexp, vtab, const_tabs, tvtab)
        let nel  = evalExp(ne, vtab, const_tabs, tvtab)
        match arr with
        | ArrayVal (lst,tp1) ->
              List.fold (fun acc x -> evalFunArg (farg, vtab, const_tabs, tvtab, pos, [acc;x])) nel lst
        | otherwise -> reportNonArray "3rd argument of \"reduce\"" arr pos
  | Replicate (ne, ve, _, pos) ->
        let res1 = evalExp(ne, vtab, const_tabs, tvtab)
        match res1 with
        | IntVal n when n >= 0 ->
          let v = evalExp(ve, vtab, const_tabs, tvtab)
          ArrayVal ((List.replicate n v), (valueType v))
        | IntVal _ -> raise (MyError( "argument n needs to >= 0", pos ))
        | _ -> reportWrongType "argument of \"replicate\"" (Base Int) res1 pos
  | Filter (farg, arrexp, _, pos) ->
        let arr  = evalExp(arrexp, vtab, const_tabs, tvtab)
        match arr with
        | ArrayVal (lst,tp1) ->
              let flst = List.filter (fun x ->
                                      let v = evalFunArg (farg, vtab, const_tabs, tvtab, pos, [x])
                                      match v with
                                      | BoolVal v' -> v'
                                      | _ -> reportWrongType "function of \"filter\" needs to return" (Base Bool) v pos // MAYBE POSITION IS BAD HERE?
                                      ) lst
              ArrayVal (flst,tp1)
        | otherwise -> reportNonArray "2nd argument of \"filter\"" arr pos
  | Scan (farg, ne, arrexp, _, pos) ->
        let farg_ret_type = rtpFunArg farg const_tabs tvtab pos
        let arr  = evalExp(arrexp, vtab, const_tabs, tvtab)
        let nel  = evalExp(ne, vtab, const_tabs, tvtab)
        match arr with
        | ArrayVal (lst,tp1) ->
            if farg_ret_type = tp1 then
              ArrayVal ((List.scan (fun acc x -> evalFunArg (farg, vtab, const_tabs, tvtab, pos, [acc;x])) nel lst) |> List.tail, tp1)
            else reportWrongType "function of \"scan\" needs to return" tp1 arr pos
        | otherwise -> reportNonArray "3rd argument of \"scan\"" arr pos
  | Read (t,p) ->
        let str = Console.ReadLine()
        match t with
        | Int -> let v : int = int str
                 IntVal v
        | Char -> let v : char = char str
                  CharVal v
        | otherwise -> raise (MyError("Read operation is valid only on int and char types ", p))
  | Write(es_tps,p) ->
        let vs  = List.map (fun (exp, _) -> evalExp(exp, vtab, const_tabs, tvtab)) es_tps

        let rec writeValComp v : unit =
          match v with
          | IntVal  n -> printf "%i" n
          | BoolVal b -> let res = if (b) then "true" else "false"
                         printf "%s" res
          | CharVal c -> printf "\'%c\'" c
          | ArrayVal (a, Base Char) ->
            let mapfun = function
                  | CharVal c -> c
                  | otherwise -> raise (MyError("Write argument " +
                                                  ppVal 0 v +
                                                  " should have been evaluated to string", p))
            printf "\"%s\"" ( System.String.Concat (List.map mapfun a) )
          | ArrayVal (a, tp) ->
            printf "{"
            List.iteri (fun i v ->
                        do writeValComp v
                        if i < (List.length a)-1 then
                          printf ", ") a
            printf "}"
          | TupleVal (ts) ->
            printf "("
            List.iteri (fun i v ->
                        do writeValComp v
                        if i < (List.length ts)-1 then
                          printf ", ") ts
            printf ")"
          | SumVal (cons, val_opt, tp) ->
            printf "%s" cons
            match val_opt with
            | Some (SumVal (cons', val_opt', tp')) ->
              printf " ("
              writeValComp (SumVal (cons', val_opt', tp'))
              printf ")"
            | Some v ->
              printf " "
              writeValComp v
            | None -> ()
        let writeVal v : unit =
          match v with
          | IntVal  n -> printf "%i " n
          | BoolVal b ->
            let res = if (b) then "true " else "false "
            printf "%s" res
          | CharVal c -> printf "%c " c
          | ArrayVal (a, Base Char) ->
            let mapfun = function
                  | CharVal c -> c
                  | otherwise -> raise (MyError("Write argument " +
                                                  ppVal 0 v +
                                                  " should have been evaluated to string", p))
            printf "%s" ( System.String.Concat (List.map mapfun a) )
          | _ -> writeValComp v
        List.iteri (fun i v ->
                      do writeVal v
                      if i < (List.length vs)-1 then
                        match valueType v with
                        | Base Bool | Base Char | Base Int -> ()
                        | _ -> printf " ") vs
        |> ignore
        match vs with
        | [v] -> v
        | _ -> TupleVal vs


(* finds the return type of a function argument *)
and rtpFunArg  (funarg     : UntypedFunArg)
               (const_tabs : ConstantTables)
               (tvtab      : TypeVarTable)
               (callpos    : Position)
             : Type =
  let (ttab, ftab) = (const_tabs.ttab, const_tabs.ftab)
  match funarg with
  | FunName (fid, var_tps_opt) ->
    let (tpvars, rettype, decpos) =
      match SymTab.lookup fid ftab with
      | None   -> raise (MyError("Unknown argument function "+fid, callpos))
      | Some (FunDec (_, tpvars, rettype, _, _, decpos)) -> (tpvars, rettype, decpos)
    let absrettype = untypeToAbsType rettype
    let tvtab' =
      match var_tps_opt with
      | None -> tvtab
      | Some var_tps ->
        if var_tps.Length <> tpvars.Length then
          raise (MyError ("Length of variable types doesn't match length of type variables for ", callpos))
        else List.fold2 (fun tvtab tpvar var_tp -> SymTab.bind tpvar (absTypeToType ttab tvtab var_tp callpos) tvtab) tvtab tpvars var_tps
    absTypeToType ttab tvtab' absrettype callpos
  | Lambda (rettype, _, _, _) ->
    match rettype with
    | Unit -> failwith "Return type of function was Unit. This should not be possible after parsing."
    | Type rtp -> absTypeToType ttab tvtab rtp callpos

(* evalFunArg takes as argument a FunArg, a vtable, an ftable, the
position where the call is performed, and the list of actual arguments.
It returns the result of calling the (lambda) function.
 *)
and evalFunArg  ( funarg  : UntypedFunArg
                , vtab    : VarTable
                , const_tabs    : ConstantTables
                , tvtab   : TypeVarTable
                , callpos : Position
                , aargs   : Value list
                ) : Value =
  let ftab = const_tabs.ftab
  match funarg with
  | FunName (fid, var_tps) ->
    let fexp = SymTab.lookup fid ftab
    match fexp with
    | None   -> raise (MyError("Call to unknown argument function "+fid, callpos))
    | Some f -> callFunWithVtable(f, aargs, SymTab.empty(), const_tabs, tvtab, var_tps, callpos)
  | Lambda (rettype, parms, body, fpos) ->
    callFunWithVtable ( FunDec ("<anonymous>", [], rettype, parms, body, fpos)
                      , aargs, vtab, const_tabs, tvtab, None, callpos )

(* Interpreter for Fasto function calls:
    1. f is the function declaration.
    2. args is a list of (already interpreted) arguments.
    3. vtab is the variable symbol table
    4. ftab is the function symbol table (containing f itself).
    5. pcall is the position of the function call. *)
and callFunWithVtable (fundec       : UntypedFunDec
                      , aargs       : Value list
                      , vtab        : VarTable
                      , const_tabs  : ConstantTables
                      , tvtab       : TypeVarTable
                      , var_tps_opt : (AbsType list) option
                      , pcall       : Position
                      ) : Value =
    let (FunDec (fid, tpvars, absrtp, fargs, body, pdcl)) = fundec
    let ttab = const_tabs.ttab
    match fid with
    (* treat the special functions *)
    | "ord" -> match aargs with
               | [CharVal c] -> IntVal (int c)
               | [v] -> reportWrongType "argument of \"ord\"" (Base Char) v pcall
               | _ -> raise (MyError ("Wrong argument count for \"ord\"", pcall))
    | "chr" -> match aargs with
               | [IntVal n] -> CharVal (char n)
               | [v] -> reportWrongType "argument of \"chr\"" (Base Int) v pcall
               | _ -> raise (MyError ("Wrong argument count for \"chr\"", pcall))
    | _ ->
      let tvtab' =
        match var_tps_opt with
        | None ->
          if tpvars.Length = 0 then tvtab
          else raise (MyError (sprintf "Function %s expected type arguments but none were given" fid, pcall))
        | Some var_tps ->
          if var_tps.Length <> tpvars.Length then
            raise (MyError (sprintf "Number of type parameters does not match number of type arguments for function %s" fid, pcall))
          else SymTab.fromList (List.zip tpvars (List.map (fun var_tp -> (absTypeToType ttab tvtab var_tp pcall)) var_tps))
      let vtab' = SymTab.combine (bindParams fargs ttab tvtab' aargs fid pdcl pcall) vtab
      let res  = evalExp (body, vtab', const_tabs, tvtab')
      let rtp = absTypeToType ttab tvtab' (untypeToAbsType absrtp) pcall
      if typeMatch ttab (rtp, res)
      then res
      else reportWrongType ("result of function \"" + fid + "\"") rtp res pcall

(* Interpreter for Fasto programs:
    1. builds the function symbol table,
    2. interprets the body of "main", and
    3. returns its result. *)
and evalProg (pgm : UntypedProg) : Value =
    let (tdecs, fdecs) = pgm
    let const_tabs = {ttab = buildTtab tdecs; ctab = buildCtab tdecs; ftab = buildFtab fdecs}
    let mainf = SymTab.lookup "main" const_tabs.ftab
    match mainf with
    | None   -> raise (MyError("Could not find the main function", (0,0)))
    | Some m ->
      match getFunArgs m with
      | [] -> callFunWithVtable(m, [], SymTab.empty(), const_tabs, SymTab.empty() , None, (0,0))
      | _  -> raise (MyError("The main function is not allowed to have parameters", getFunPos m))