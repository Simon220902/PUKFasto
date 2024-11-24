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
type TypeTable = SymTab.SymTab<(TypeParam list)*AbsType> // (TypeParameter list * AbsType)
type ConsTable = SymTab.SymTab<string> // Though this we specifically want to be a Sum type.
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

let buildTtab (tdecs : TypeDec<AbsType> list) : TypeTable =
  let rec extractTypeVars abstp : Set<TypeVar> =
    match abstp with
      Base _ -> Set.empty
    | Array abstp' -> extractTypeVars abstp'
    | Tuple abstps
    | TypeId (_, abstps) -> List.fold (Set.union) Set.empty (List.map extractTypeVars abstps)
    | Sum cons_abstp_opt_lst ->
      let (_, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
      let abstps = List.filter (Option.isSome) abstp_opt_lst |> List.map (Option.get)
      List.fold (Set.union) Set.empty (List.map extractTypeVars abstps)
    | TypeVar n -> Set.singleton n

  let checkUndeclaredType ttab tp_name abstp =
    let rec helper part_of_sumtype abstp =
      match abstp with
      | Base _ | TypeVar _ -> ()
      | Array abstp' -> helper part_of_sumtype abstp'
      | Tuple abstp' -> List.iter (helper part_of_sumtype) abstp'
      | TypeId (tp_name', tp_args) ->
        if not part_of_sumtype then
          if tp_name' = tp_name then raise (MyError((sprintf "Type alias %s is recursive" tp_name), (0,0)))
          List.iter (helper part_of_sumtype) tp_args
        if part_of_sumtype && tp_name' = tp_name then ()
        else
          match SymTab.lookup tp_name' ttab with
          | Some _ -> ()
          | None -> raise (MyError((sprintf "Type alias %s refers to undefined type %s" tp_name tp_name'), (0,0)))
      | Sum cons_abstp_opt_lst ->
        let (_, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
        List.iter (function Some tp -> helper true tp | _ -> ()) abstp_opt_lst
    helper false abstp

  // A type has to be declared prior to it being used in a following type declaration.
  List.fold (fun ttab (tp_name, (tp_parm_lst, abstp)) ->
              // check that tp_name is not already in ttab
              match SymTab.lookup tp_name ttab with
              | Some _ -> raise (MyError (sprintf "Multiple Type Declartions use the name %s" tp_name, (0,0)))
              | None -> ()
              // check for valid use of type parameters.
              let used_tp_vars_set = extractTypeVars abstp
              let tp_parm_set = Set.ofList tp_parm_lst
              if not (Set.isSubset used_tp_vars_set tp_parm_set) then
                raise (MyError ((sprintf "Type declaration for %s uses Type Variables that are not given as parameters: %s" tp_name (String.concat ", " (List.map (fun n -> "'"+n) (Set.toList (used_tp_vars_set - tp_parm_set))))), (0,0)))
              if not (Set.isSubset tp_parm_set used_tp_vars_set) then
                printWarning (sprintf "Type declaration for %s has unused Type Parameters: %s" tp_name (String.concat ", " (List.map (fun n -> "'"+n) (Set.toList (tp_parm_set - used_tp_vars_set)))))
              // check for use of undeclared types.
              // check if it's own type is used. Only allow this for Sum types.
              checkUndeclaredType ttab tp_name abstp
              SymTab.bind tp_name (tp_parm_lst, abstp) ttab
            ) (SymTab.empty()) tdecs

let buildCtab (tdecs : TypeDec<AbsType> list) : ConsTable =
  let cons_tpid_ls = List.map (fun (tpid, (tp_pars, abstp)) ->
                                match abstp with
                                | Sum (cons_tps_opt_lst) ->
                                  List.map (fun (cons, _) -> (cons, tpid)) cons_tps_opt_lst
                                | _ -> []
                              ) tdecs
                      |> List.concat
  List.iter (fun (cons, num) ->
              if num > 1 then raise (MyError(sprintf "Constructor %s was used multiple times" cons, (0,0)))
              else ()
            ) (List.countBy fst cons_tpid_ls)
  |> ignore
  SymTab.fromList cons_tpid_ls

let getTypeFromCons (const_tabs : ConstantTables) (cons : ConsName) (pos : Position) =
  let (ttab, ctab) = (const_tabs.ttab, const_tabs.ctab)

  match SymTab.lookup cons ctab with
  | Some tp_id ->
    match SymTab.lookup tp_id ttab with
    | Some (tp_pars_opt, abstp) -> (tp_pars_opt, abstp)
    | None -> failwith (sprintf "TypeId %s for constructor %s is not in Type Table" tp_id cons)
  | None -> raise (MyError(sprintf "Constructor %s is not defined" cons, pos))

let rec absTypeToType ttab tvtab abstp pos : Type = // Remove ttab as argument if it is not used.
  match abstp with
  | Base btp -> Base btp
  | Tuple abstps -> Tuple (List.map (fun abstp -> absTypeToType ttab tvtab abstp pos) abstps)
  | Array abstp -> Array (absTypeToType ttab tvtab abstp pos)
  | TypeVar s -> 
    match SymTab.lookup s tvtab with
    | Some tp -> tp
    | _ -> raise (MyError(sprintf "Unbound type variabe: %s is being used" s, pos))
  | Sum (cons_tps_opt_lst) ->
    let cons_tps_opt_lst' =  List.map (fun (cons, abstp_opt) -> (cons, Option.map (fun abstp -> absTypeToType ttab tvtab abstp (0,0)) abstp_opt)) cons_tps_opt_lst
    Sum (cons_tps_opt_lst')
  | TypeId (id, abstp_args) ->
    let tp_args = List.map (fun abstp -> absTypeToType ttab tvtab abstp pos) abstp_args
    TypeId (id, tp_args)
    // // Unfold until hit first proper type.
    // match SymTab.lookup id ttab with
    // | Some (tp_pars, abstp) ->
    //   let tp_args = List.map (fun abstp -> absTypeToType ttab tvtab abstp pos) abstp_args
    //   let tvtab' =
    //       // - Its type arguments fit with what the constructor expects.
    //       match (tp_pars, tp_args) with
    //       | ([], []) -> SymTab.empty()
    //       | _ ->
    //         if tp_pars.Length <> tp_args.Length then raise (MyError(sprintf "Type %s expects %i Type Parameters but was given %i" (id) tp_pars.Length tp_args.Length, pos))
    //         SymTab.fromList (List.zip tp_pars tp_args)
      
    //   absTypeToType ttab tvtab' abstp pos
    // | None -> raise (MyError(sprintf "Type %s is not defined" id, pos))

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
      | Some (tp_pars, abstp) ->
        let tvtab =
          if tp_args.Length = tp_pars.Length then SymTab.fromList (List.zip tp_pars tp_args)
          else raise (MyError((sprintf "Type %s expects %i Type Arguments but was given %i" id (tp_pars.Length) (tp_args.Length), (0,0))))
        typeMatch ttab ((absTypeToType ttab tvtab abstp (0,0)), v)
      | None -> raise (MyError((sprintf "Type %s not defined" id), (0,0)))
      // failwith "Type should never be TypeId" // Possible parametrize TypeId's id with the same as TypeVar so it is empty when it is Type.
      // let tp =
      //   match SymTab.lookup id ttab with
      //   | Some (Sum (Some tp_pars, cons_tps_opt_lst)) ->
      //     let tp_args = match tp_args_opt with Some tp_args -> tp_args | None -> failwith "Expected TypeId to have Type Arguments when Sum type has type parameters."
      //     let tvtab = SymTab.fromList (List.zip tp_pars tp_args) // ALSO GIVE GOOD ERROR MESSAGE IF WRONG LENGTH?
      //     absTypeToType tvtab (Sum (Some tp_pars, cons_tps_opt_lst)) (0,0)
      //   | Some abstp ->
      //     absTypeToType (SymTab.empty()) abstp (0,0) // Therefore this should also never fail!
      //   | None -> raise (MyError((sprintf "Type %s not defined" id), (0,0)))
      // typeMatch ttab (tp, v)
    | (Sum (cons_tps_opt_lst), SumVal (cons, val_opt, _)) ->
      let cons_tp_opt_opt = List.tryFind (fun (cons', _) -> cons' = cons) cons_tps_opt_lst
      match cons_tp_opt_opt with
      | Some (cons', tp_opt) ->
        match (tp_opt, val_opt) with
        | (None, None) -> true
        | (Some tp, Some v) ->
          typeMatch ttab (tp, v)
        | _ -> false
      | None -> false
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

let reportWrongType str tp v pos = reportBadType str (ppType tp) v pos

let reportNonArray str v pos = reportBadType str "an array" v pos

let reportNonTuple str v pos = reportBadType str "a tuple" v pos

let rec bindPattern (pos : Position) (vtab : VarTable) (pat : Pat) (v : Value) : VarTable =
  match pat with
  | Wildcard -> vtab
  // | ConstantPat want -> raise (MyError ("Constant patterns are not allowed in let destructurings.", pos)) // SHOULD NOT BE PARSEABLE.
  | Variable id ->
    SymTab.bind id v vtab
  | TuplePat pats ->
    // We want to check that the pattern has appropriate dimensions with regards to the value
    // We can do this by checking the length and then recursively bind the values in the tuples
    match v with
    | TupleVal vals ->
      if (List.length vals) = (List.length pats) then
        List.fold2 (bindPattern pos) vtab pats vals // This will catch if any of the dimensions do not fit futher down.
      else
        reportWrongValuePat "dimensions" pat v pos // IF we have a let (a,b,(c,d,e)) = (1,2,(3,4)) in ... this will result in the error "Bad dimensions for tuple value, pattern was: (c, d, e) but got tuple value: (3, 4)" and some position information.
    | _ -> reportWrongValuePat "value" pat v pos

(* Bind the formal parameters of a function declaration to actual parameters in
   a new vtab. *)
let rec bindParams (fargs : Param<Untype> list)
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
                let absfatp = untypeToAbsType absfatp pdec
                let fatp = absTypeToType ttab tvtab absfatp pcall
                if not (typeMatch ttab (fatp, v)) then
                  reportWrongType ("argument " + (ppPat 0 pat) + " of function " + fid) fatp v pcall
              ) (List.zip fargs aargs)
    List.fold2 (bindPattern pcall) (SymTab.empty ()) pats aargs

let rec bindLet (pos : Position) (vtab : VarTable) (pat : Pat) (v : Value) : VarTable = // We evaluate the pattern as F# does.
  // Check none of the variable names in the pattern are not the same
  let names_num = extractNamesFromPattern pat |> List.countBy id
  List.iter (fun (name, n) ->
              if n > 1 then
                raise (MyError( "Variable name " + name + " is used multiple times in same let binding.", pos ))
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
  | SumLit (cons, abs_tp_lst_opt, exp_opt, pos) ->
        // What do we need to check:
        // - That the constructor exists.
        let (cons_tp_pars, cons_abstp) = getTypeFromCons const_tabs cons pos
        let cons_tps_opt_lst =
          match cons_abstp with
          | Sum (cons_tps_opt_lst) -> cons_tps_opt_lst
          | _ -> failwith "ConsTable contained a non-sum type type."

        let tvtab' =
          // - Its type arguments fit with what the constructor expects.
          match (cons_tp_pars, Option.defaultValue [] abs_tp_lst_opt) with
          | ([], []) -> SymTab.empty()
          | (tp_pars, abs_tp_lst) ->
            if tp_pars.Length <> abs_tp_lst.Length then raise (MyError(sprintf "Constructor %s expects %i Type Parameters but was given %i" cons tp_pars.Length abs_tp_lst.Length, pos))
            SymTab.fromList (List.zip tp_pars (List.map (fun abstp -> absTypeToType ttab tvtab abstp pos)  abs_tp_lst))
        // - Its expression has the correct type. (This is done through typeMatch)
        let cons_tp = absTypeToType ttab tvtab' cons_abstp pos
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
  | Case (match_exp, cases, pos) ->
    // Checking that the cases are correct themselves.
    // Check that all cases map to the same TypeId.
    let (cons_lst, abstp_lst_opt_lst, v_opt_lst, cons_exps) = List.foldBack (fun (c, t, v, e) (cs, ts, vs, es) -> (c::cs, t::ts, v::vs, e::es)) cases ([],[],[],[])
    let (tp_pars, abstp) = List.map (fun cons -> getTypeFromCons const_tabs cons pos) cons_lst |> Set.ofList |> function s when (Set.count s) = 1 -> Set.minElement s | _ -> raise (MyError ("Types of constructors in case-of do not match", pos))
    // Get the Type and parameters from the TypeId.
    // - If it has type parameters, check that all cases have the correct number of arguments and that they are the same.
    let abstp_lst_opt = Set.ofList abstp_lst_opt_lst |> function s when (Set.count s) = 1 -> Set.minElement s | _ -> raise (MyError ("Argument types of constructors in case-of do not match", pos))
    let tvtab' =
      match (tp_pars, abstp_lst_opt) with
        ([], None) -> SymTab.empty()
      | (tp_pars, Some abstp_lst) ->
        SymTab.combine tvtab (SymTab.fromList (List.zip tp_pars (List.map (fun abstp -> absTypeToType ttab tvtab abstp pos) abstp_lst)))
      | _ -> raise (MyError (sprintf "Constructor type expected %i type parameters but got %i type arguments" (List.length tp_pars) (List.length (Option.defaultValue [] abstp_lst_opt)), pos))
    // - Check that the constructors that binds values, actually need values and vice versa.
    match abstp with
    | Sum cons_abstp_opt_lst ->
      List.iter2 (fun (cons, v_opt) (cons', abstp_opt) ->
                  if cons <> cons' then raise (MyError (sprintf "Constructors need to be in the order of definition (expected %s got %s)" cons' cons, pos))
                  match (v_opt, abstp_opt) with
                    (None, None)
                  | (Some _, Some _) -> ()
                  | (Some _, None) -> raise (MyError ("Constructor %s has no value but has variable", pos))
                  | (None, Some _) -> raise (MyError ("Constructor %s has value but has no variable", pos))
                ) (List.zip cons_lst v_opt_lst) cons_abstp_opt_lst
    | _ -> failwith "Type in ConsTable was not sum type."
    let tp = absTypeToType ttab tvtab' abstp pos
    // Evaluate the match_exp
    let match_v = evalExp (match_exp, vtab, const_tabs, tvtab)
    // Check that it has the correct type
    if not (typeMatch ttab (tp, match_v)) then reportWrongType "expression in case-of" tp match_v pos
    // Finds its constructor and bind the possible value (if Some)
    match match_v with
        | SumVal (cons', v_opt, tp) ->
          let (_, _, vname_opt, cons_exp) = List.find (fun (cons, _,_,_) -> cons = cons') cases // BETTER ERROR MESSAGE HERE AS WELL
          let vtab' = match (vname_opt, v_opt) with
                      | (Some vname, Some v) -> SymTab.bind vname v vtab
                      | (None, None) -> vtab
                      | _ -> failwith "Incongruency between expected sattelite data. Should have been caught above."
          evalExp (cons_exp, vtab', const_tabs, tvtab)
        | _ -> failwith "Type of expression is not sum type and was not caught above."
  | Apply(fid, abstps, args_tps, pos) ->
        let (args, _) = List.unzip args_tps
        let evargs = List.map (fun e -> evalExp(e, vtab, const_tabs, tvtab)) args
        match (SymTab.lookup fid ftab) with
        | Some f -> callFunWithVtable(f, evargs, SymTab.empty(), const_tabs, tvtab, abstps, pos)
        | None   -> raise (MyError("Call to unknown function "+fid, pos))
  | Let (pat, e1, _, e2, pos) ->
        let res = evalExp(e1, vtab, const_tabs, tvtab)
        // Now we need to handle the pattern match on the result
        let nvtab = bindLet pos vtab pat res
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
    let absrettype = untypeToAbsType rettype decpos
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
        | None -> tvtab
        | Some var_tps ->
          if var_tps.Length <> tpvars.Length then
            raise (MyError ("Length of variable types doesn't match length of type variables for ", pcall))
          else List.fold2 (fun tvtab tpvar var_tp -> SymTab.bind tpvar (absTypeToType ttab tvtab var_tp pcall) tvtab) tvtab tpvars var_tps
      let vtab' = SymTab.combine (bindParams fargs ttab tvtab' aargs fid pdcl pcall) vtab
      let res  = evalExp (body, vtab', const_tabs, tvtab')
      let rtp = absTypeToType ttab tvtab' (untypeToAbsType absrtp pdcl) pcall
      if typeMatch ttab (rtp, res)
      then res
      else reportWrongType ("result of function \"" + fid + "\"") rtp res pcall

(* Interpreter for Fasto programs:
    1. builds the function symbol table,
    2. interprets the body of "main", and
    3. returns its result. *)
and evalProg (prog : UntypedProg) : Value =
    let (untype_tdecs, fdecs) = prog
    let tdecs = List.map (fun (tpid, (tp_pars, untype_tp)) ->
                            match untype_tp with
                            | Type abstp -> (tpid, (tp_pars, abstp))
                            | Unit -> failwith "Type declaration type was Unit."
                         ) untype_tdecs
    let const_tabs = {ttab = buildTtab tdecs; ctab = buildCtab tdecs; ftab = buildFtab fdecs}
    let mainf = SymTab.lookup "main" const_tabs.ftab
    match mainf with
    | None   -> raise (MyError("Could not find the main function", (0,0)))
    | Some m ->
      match getFunArgs m with
      | [] -> callFunWithVtable(m, [], SymTab.empty(), const_tabs, SymTab.empty() , None, (0,0))
      | _  -> raise (MyError("The main function is not allowed to have parameters", getFunPos m))
