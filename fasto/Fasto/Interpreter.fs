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
type TypeVarTable = Map<char, Type> // A type var needs to bind to some CONCRETE Type. (Basically the transitive closure)


(* Build a function table, which associates a function names with function
   declarations. *)
let rec buildFtab (fdecs : UntypedFunDec list) : FunTable =
  match fdecs with
  | [] -> let p  = (0, 0)
          let ch = 'a'
          let fdec_chr = FunDec ("chr", [], AbsBase Char, [Param (Variable "n", AbsBase Int) ], Constant (CharVal ch, p), p)
          let fdec_ord = FunDec ("ord", [], AbsBase Int,  [Param (Variable "c", AbsBase Char)], Constant (IntVal   1, p), p)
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


(* Check whether a value matches a type. *)
let rec typeMatch (tpval : Type * Value) : bool =
    match tpval with
      | ( Base Int,  IntVal _ ) -> true
      | ( Base Bool, BoolVal _) -> true
      | ( Base Char, CharVal _) -> true
      | ( Array t, ArrayVal (vals, tp) ) ->
        (t = tp) && (List.map (fun value -> typeMatch (t, value)) vals |> List.fold (&&) true)
      | (Tuple t, TupleVal vs) ->
        match t with
          | [] ->
            // If tuple type is unit
            vs = []
          | _ ->
            // Else
            List.fold2 (fun b t v -> b || (typeMatch (t, v))) false t vs
      // | (TypeVar _, _) -> true // ??
      | (_, _) -> false

let rec AbsTypeToType tvtab abstp : Type option =
  match abstp with
  | AbsBase btp -> Some (Base btp)
  | AbsTuple abstps -> List.map (AbsTypeToType tvtab) abstps
                       |> List.fold (Option.map2 (fun lst tp -> lst@[tp])) (Some [])
                       |> Option.map (fun tps -> Tuple tps)
  | AbsArray abstp -> AbsTypeToType tvtab abstp |> Option.map (fun tp -> Array tp)
  | TypeVar c -> Map.tryFind c tvtab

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

let getRetTypeOfFunArg tvtab abs_farg_ret_type pcall = 
  match AbsTypeToType tvtab abs_farg_ret_type with
  | Some tp -> tp
  | None -> raise (MyError ((sprintf "Return type %s uses an unbound type variable." (ppAbsType abs_farg_ret_type)), pcall))



let rec bindPattern (pos : Position) (vtab : VarTable) (pat : Pat) (v : Value) : VarTable =
  match pat with
      Wildcard -> vtab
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
let rec bindParams (fargs : Param<AbsType> list)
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
                match AbsTypeToType tvtab absfatp with
                | Some fatp ->
                  if not (typeMatch(fatp, v)) then
                    reportWrongType ("argument " + (ppPat 0 pat) + " of function " + fid)
                                    fatp v pcall
                | None ->
                  raise (MyError ((sprintf "Trying to bind %s to a type %s with an unbound type variable." (ppPat 0 pat) (ppAbsType absfatp)), pcall))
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
let rec evalExp (e : UntypedExp, vtab : VarTable, ftab : FunTable, tvtab : TypeVarTable) : Value =
  match e with
  | Constant (v,_) -> v
  | ArrayLit (l, t, pos) ->
        let els = (List.map (fun x -> evalExp(x, vtab, ftab, tvtab)) l)
        let elt = match els with
                    | []   -> Base Int (* Arbitrary *)
                    | v::_ -> valueType v
        ArrayVal (els, elt)
  | TupleLit (l, _, pos) ->
        let els = List.map (fun x -> evalExp(x, vtab, ftab, tvtab)) l
        TupleVal els
  | StringLit(s, pos) -> // POSSIBLE SIMPLY REMOVE THIS <3
        let cvs = List.map (fun c -> CharVal c) (Seq.toList s)
        ArrayVal (cvs, Base Char)
  | Var(id, pos) ->
        let res = SymTab.lookup id vtab
        match res with
          | None   -> raise (MyError("Unknown variable "+id, pos))
          | Some m -> m
  | Plus(e1, e2, pos) ->
        let res1   = evalExp(e1, vtab, ftab, tvtab)
        let res2   = evalExp(e2, vtab, ftab, tvtab)
        match (res1, res2) with
          | (IntVal n1, IntVal n2) -> IntVal (n1+n2)
          | (IntVal _, _) -> reportWrongType "right operand of +" (Base Int) res2 (expPos e2)
          | (_, _) -> reportWrongType "left operand of +" (Base Int) res1 (expPos e1)
  | Minus(e1, e2, pos) ->
        let res1   = evalExp(e1, vtab, ftab, tvtab)
        let res2   = evalExp(e2, vtab, ftab, tvtab)
        match (res1, res2) with
          | (IntVal n1, IntVal n2) -> IntVal (n1-n2)
          | (IntVal _, _) -> reportWrongType "right operand of -" (Base Int) res2 (expPos e2)
          | (_, _) -> reportWrongType "left operand of -" (Base Int) res1 (expPos e1)
  | Times(e1, e2, pos) ->
        let res1   = evalExp(e1, vtab, ftab, tvtab)
        let res2   = evalExp(e2, vtab, ftab, tvtab)
        match (res1, res2) with
          | (IntVal n1, IntVal n2) -> IntVal (n1*n2)
          | (IntVal _, _) -> reportWrongType "right operand of *" (Base Int) res2 (expPos e2)
          | (_, _) -> reportWrongType "left operand of *" (Base Int) res1 (expPos e1)
  | Divide(e1, e2, pos) ->
        let res1   = evalExp(e1, vtab, ftab, tvtab)
        let res2   = evalExp(e2, vtab, ftab, tvtab)
        match (res1, res2) with
          | (IntVal _, IntVal 0) -> raise (MyError ("Division by 0. ", pos))
          | (IntVal n1, IntVal n2) -> IntVal (n1/n2)
          | (IntVal _, _) -> reportWrongType "right operand of /" (Base Int) res2 (expPos e2)
          | (_, _) -> reportWrongType "left operand of /" (Base Int) res1 (expPos e1)
  | And (e1, e2, pos) ->
      let res1 = evalExp(e1, vtab, ftab, tvtab)
      match res1 with
        | BoolVal true ->
          let res2 = evalExp(e2, vtab, ftab, tvtab)
          match res2 with
            | BoolVal _ -> res2
            | _ -> reportWrongType "right operand of and" (Base Bool) res2 (expPos e2)
        | BoolVal false -> BoolVal false
        | _ -> reportWrongType "left operand of and" (Base Bool) res1 (expPos e1)
  | Or (e1, e2, pos) ->
      let res1 = evalExp(e1, vtab, ftab, tvtab)
      match res1 with
        | BoolVal true -> BoolVal true
        | BoolVal false ->
          let res2 = evalExp(e2, vtab, ftab, tvtab)
          match res2 with
            | BoolVal _ -> res2
            | _ -> reportWrongType "right operand of or" (Base Bool) res2 (expPos e2)
        | _ -> reportWrongType "left operand of or" (Base Bool) res1 (expPos e1)
  | Not(e, pos) ->
      let res = evalExp(e, vtab, ftab, tvtab)
      match res with
        | BoolVal a -> BoolVal (not a)
        | _ -> reportWrongType "operand of not" (Base Bool) res (expPos e)
  | Negate(e, pos) ->
      let res = evalExp(e, vtab, ftab, tvtab)
      match res with
        | IntVal a -> IntVal (-a)
        | _ -> reportWrongType "operand of ~" (Base Int) res (expPos e)
  | Equal(e1, e2, _, pos) ->
        let r1 = evalExp(e1, vtab, ftab, tvtab)
        let r2 = evalExp(e2, vtab, ftab, tvtab)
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
          | (_, _) -> reportWrongType "operands of = do not match" (valueType r1) r2 pos
  | Less(e1, e2, pos) ->
        let r1 = evalExp(e1, vtab, ftab, tvtab)
        let r2 = evalExp(e2, vtab, ftab, tvtab)
        match (r1, r2) with
          | (IntVal  n1,    IntVal  n2  ) -> BoolVal (n1 < n2)
          | (BoolVal false, BoolVal true) -> BoolVal true
          | (BoolVal _,     BoolVal _   ) -> BoolVal false
          | (CharVal c1,    CharVal c2  ) -> BoolVal ( (int c1) < (int c2) )
          | (ArrayVal _, _) -> reportBadType "left operand of <" "a base type" r1 pos
          | (_, _) -> reportWrongType "right operand of <" (valueType r1) r2 pos
  | If(e1, e2, e3, pos) ->
        let cond = evalExp(e1, vtab, ftab, tvtab)
        match cond with
          | BoolVal true  -> evalExp(e2, vtab, ftab, tvtab)
          | BoolVal false -> evalExp(e3, vtab, ftab, tvtab)
          | other         -> reportWrongType "if condition" (Base Bool) cond (expPos e1)
  | Apply(fid, abstps, args_tps, pos) ->
        let (args, _) = List.unzip args_tps
        let evargs = List.map (fun e -> evalExp(e, vtab, ftab, tvtab)) args
        match (SymTab.lookup fid ftab) with
          | Some f -> callFunWithVtable(f, evargs, SymTab.empty(), ftab, tvtab, abstps, pos)
          | None   -> raise (MyError("Call to unknown function "+fid, pos))
  | Let (pat, e1, _, e2, pos) ->
        let res = evalExp(e1, vtab, ftab, tvtab)
        // Now we need to handle the pattern match on the result
        let nvtab = bindLet pos vtab pat res
        evalExp(e2, nvtab, ftab, tvtab)
  | Index(a_e, i_e, tp, pos) ->
        let arrv = evalExp(a_e, vtab, ftab, tvtab)
        let indv = evalExp(i_e, vtab, ftab, tvtab)
        match (arrv, indv) with
          | (ArrayVal(lst, tp), IntVal ind) ->
               let len = List.length lst
               if 0 <= ind && ind < len
               then lst.Item ind
               else let msg = sprintf "Array index out of bounds! Array length: %i, index: %i" len ind
                    raise (MyError( msg, pos ))
          | (m, IntVal _) -> reportNonArray ("indexing into " + (ppExp ppAbsType 0 a_e)) m pos
          | (_, _) -> reportWrongType "indexing expression" (Base Int) indv pos
  | TupleEntry (e, e_tp, i, pos) ->
        let tup = evalExp(e, vtab, ftab, tvtab)
        match tup with
          | TupleVal tp-> 
            let len = List.length tp
            if 0 <= i && i < len then
              tp[i]
            else
              let msg = sprintf "Tuple index out of bounds! Tuple of length: %i, index: %i" len i
              raise (MyError( msg, pos ))
          | m -> reportNonTuple ("indexing into "+ (ppExp ppAbsType 0 e)) m pos
  | Iota (e, pos) ->
        let sz = evalExp(e, vtab, ftab, tvtab)
        match sz with
          | IntVal size ->
              if size >= 0
              then ArrayVal( List.map (fun x -> IntVal x) [0..size-1], Base Int )
              else let msg = sprintf "Argument of \"iota\" is negative: %i" size
                   raise (MyError(msg, pos))
          | _ -> reportWrongType "argument of \"iota\"" (Base Int) sz pos
  | Length (e, _, pos) ->
        let arr = evalExp(e, vtab, ftab, tvtab)
        match arr with
          | ArrayVal (lst, _) -> IntVal (List.length lst)
          | _ -> reportNonArray "argument of \"length\"" arr pos
  | Map (farg, arrexp, _, _, pos) ->
        let arr  = evalExp(arrexp, vtab, ftab, tvtab)
        let farg_ret_type = getRetTypeOfFunArg tvtab (rtpFunArg farg ftab pos) pos
        match arr with
          | ArrayVal (lst,tp1) ->
               let mlst = List.map (fun x -> evalFunArg (farg, vtab, ftab, tvtab, pos, [x])) lst
               ArrayVal (mlst, farg_ret_type)
          | otherwise -> reportNonArray "2nd argument of \"map\"" arr pos
  | Reduce (farg, ne, arrexp, tp, pos) ->
        let farg_ret_type = getRetTypeOfFunArg tvtab (rtpFunArg farg ftab pos) pos
        let arr  = evalExp(arrexp, vtab, ftab, tvtab)
        let nel  = evalExp(ne, vtab, ftab, tvtab)
        match arr with
          | ArrayVal (lst,tp1) ->
               List.fold (fun acc x -> evalFunArg (farg, vtab, ftab, tvtab, pos, [acc;x])) nel lst
          | otherwise -> reportNonArray "3rd argument of \"reduce\"" arr pos
  | Replicate (ne, ve, _, pos) ->
        let res1 = evalExp(ne, vtab, ftab, tvtab)
        match res1 with
          | IntVal n when n >= 0 ->
            let v = evalExp(ve, vtab, ftab, tvtab)
            ArrayVal ((List.replicate n v), (valueType v))
          | IntVal _ -> raise (MyError( "argument n needs to >= 0", pos ))
          | _ -> reportWrongType "argument of \"replicate\"" (Base Int) res1 pos
  | Filter (farg, arrexp, _, pos) ->
        let arr  = evalExp(arrexp, vtab, ftab, tvtab)
        match arr with
          | ArrayVal (lst,tp1) ->
               let flst = List.filter (fun x ->
                                        let v = evalFunArg (farg, vtab, ftab, tvtab, pos, [x])
                                        match v with
                                          | BoolVal v' -> v'
                                          | _ -> reportWrongType "function of \"filter\" needs to return" (Base Bool) v pos // MAYBE POSITION IS BAD HERE?
                                        ) lst
               ArrayVal (flst,tp1)
          | otherwise -> reportNonArray "2nd argument of \"filter\"" arr pos
  | Scan (farg, ne, arrexp, _, pos) ->
        let farg_ret_type = getRetTypeOfFunArg tvtab (rtpFunArg farg ftab pos) pos
        let arr  = evalExp(arrexp, vtab, ftab, tvtab)
        let nel  = evalExp(ne, vtab, ftab, tvtab)
        match arr with
          | ArrayVal (lst,tp1) ->
              if farg_ret_type = tp1 then
                ArrayVal ((List.scan (fun acc x -> evalFunArg (farg, vtab, ftab, tvtab, pos, [acc;x])) nel lst) |> List.tail, tp1)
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
        let vs  = List.map (fun (exp, _) -> evalExp(exp, vtab, ftab, tvtab)) es_tps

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
and rtpFunArg  (funarg  : UntypedFunArg)
               (ftab    : FunTable)
               (callpos : Position)
             : AbsType =
  match funarg with
    | FunName (fid, []) ->
        match SymTab.lookup fid ftab with
          | None   -> raise (MyError("Unknown argument function "+fid, callpos))
          | Some (FunDec (_, _, rettype, _, _, _)) -> rettype
    | FunName _ -> failwith "FunArg with type variables not yet implemented."
    | Lambda (rettype, _, _, _) -> rettype

(* evalFunArg takes as argument a FunArg, a vtable, an ftable, the
position where the call is performed, and the list of actual arguments.
It returns the result of calling the (lambda) function.
 *)
and evalFunArg  ( funarg  : UntypedFunArg
                , vtab    : VarTable
                , ftab    : FunTable
                , tvtab   : TypeVarTable
                , callpos : Position
                , aargs   : Value list
                ) : Value =
  match funarg with
  | FunName (fid, var_tps) ->
    let fexp = SymTab.lookup fid ftab
    match fexp with
      | None   -> raise (MyError("Call to unknown argument function "+fid, callpos))
      | Some f -> callFunWithVtable(f, aargs, SymTab.empty(), ftab, tvtab, var_tps, callpos)
  | Lambda (rettype, parms, body, fpos) ->
    callFunWithVtable ( FunDec ("<anonymous>", [], rettype, parms, body, fpos)
                      , aargs, vtab, ftab, tvtab, [], callpos )

(* Interpreter for Fasto function calls:
    1. f is the function declaration.
    2. args is a list of (already interpreted) arguments.
    3. vtab is the variable symbol table
    4. ftab is the function symbol table (containing f itself).
    5. pcall is the position of the function call. *)


and callFunWithVtable (fundec   : UntypedFunDec
                      , aargs   : Value list
                      , vtab    : VarTable
                      , ftab    : FunTable
                      , tvtab   : TypeVarTable
                      , var_tps : AbsType list
                      , pcall   : Position
                      ) : Value =
    let (FunDec (fid, tpvars, absrtp, fargs, body, pdcl)) = fundec
    // if tpvars <> [] then failwith "Type vars for function declarations not yet implemented."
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
        if var_tps.Length <> tpvars.Length then
          raise (MyError ("Length of variable types doesn't match length of type variables for ", pcall))
        
        let tvtab' = List.fold2 (fun tvtab tpvar var_tp ->
                                  match AbsTypeToType tvtab var_tp with
                                  | Some tp -> Map.add tpvar tp tvtab
                                  | None -> raise (MyError ((sprintf "Trying to bind unbound type variable '%c to a type %s with an unbound type variable." tpvar (ppAbsType var_tp)), pcall))
                                ) tvtab tpvars var_tps
        let vtab' = SymTab.combine (bindParams fargs tvtab' aargs fid pdcl pcall) vtab
        let res  = evalExp (body, vtab', ftab, tvtab')
        let rtp = match AbsTypeToType tvtab' absrtp with
                  | Some tp -> tp
                  | None -> raise (MyError ((sprintf "Return type %s uses an unbound type variable." (ppAbsType absrtp)), pcall))
        if typeMatch (rtp, res)
        then res
        else reportWrongType ("result of function \"" + fid + "\"") rtp res pcall

(* Interpreter for Fasto programs:
    1. builds the function symbol table,
    2. interprets the body of "main", and
    3. returns its result. *)
and evalProg (prog : UntypedProg) : Value =
    let ftab  = buildFtab prog
    let mainf = SymTab.lookup "main" ftab
    match mainf with
      | None   -> raise (MyError("Could not find the main function", (0,0)))
      | Some m ->
          match getFunArgs m with
            | [] -> callFunWithVtable(m, [], SymTab.empty(), ftab, Map.empty , [], (0,0))
            | _  -> raise (MyError("The main function is not allowed to have parameters", getFunPos m))
