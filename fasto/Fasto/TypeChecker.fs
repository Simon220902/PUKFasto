(* A type-checker for Fasto. *)

module TypeChecker

(*

A type-checker checks that all operations in a (Fasto) program are performed on
operands of an appropriate type. Furthermore, a type-checker infers any types
missing in the original program text, necessary for well-defined machine code
generation.

The main function of interest in this module is:

  val checkProg : Fasto.UnknownTypes.Prog -> Fasto.KnownTypes.Prog

*)

open AbSyn

(* An exception for reporting type errors. *)
exception MyError of string * Position
//                     number of typevaribles, ..., ..., ...
type FunTable = SymTab.SymTab<(string list * AbsType * AbsType list * Position)>
type VarTable = SymTab.SymTab<AbsType>
type TypeVarTable = SymTab.SymTab<AbsType>
type ConstantTables = { ttab: TypeTable; ctab: ConsTable; ftab: FunTable}

// THIS WAS COPIED FROM INTERPRETER THINK ABOUT MOVING TO ABSYN (REQUIRES ALSO MOVING ConstantTables)
let getTypeFromCons (const_tabs : ConstantTables) (cons : ConsName) (pos : Position) =
  let (ttab, ctab) = (const_tabs.ttab, const_tabs.ctab)
  match SymTab.lookup cons ctab with
  | Some tp_id ->
    match SymTab.lookup tp_id ttab with
    | Some (tp_pars_opt, abstp) -> (tp_pars_opt, abstp)
    | None -> failwith (sprintf "TypeId %s for constructor %s is not in Type Table" tp_id cons)
  | None -> raise (MyError(sprintf "Constructor %s is not defined" cons, pos))


(* Table of predefined conversion functions *)
let initFunctionTable : FunTable =
    SymTab.fromList
        [("chr", ([], Base Char, [Base Int], (0,0)));
         ("ord", ([], Base Int, [Base Char], (0,0)))
        ]

(* Pretty-printer for function types, for error messages *)
let showFunType (args : AbsType list, res : AbsType) : string =
  match args with
    | []   -> " () -> " + ppAbsType res
    | args -> (String.concat " * " (List.map ppAbsType args))
                             + " -> " + ppAbsType res

let reportError msg pos = raise (MyError (msg, pos))

let reportTypePatternWrong place tExp pat pos =
  reportError ("Mismatch in " + place + ": pattern expected value with shape " +
               (ppPat 0 pat) + ", but got value of type" + (ppAbsType tExp)) pos

let reportTypeWrong place tExp tFound pos =
  reportError ("Type mismatch in " + place + ": expected " +
               ppAbsType tExp + ", but got " + ppAbsType tFound) pos

let reportNotTupleType place tFound pos =
  reportError ("Type mismatch in " + place + ": expected a tuple, but got " + ppAbsType tFound) pos

let reportWrongTupleSize place sizeExp sizeFound pos =
  reportError ("Type mismatch in " + place + ": expected a tuple of at least size " + (sprintf "%i" sizeExp)
               + ", but got a tuple of size " + (sprintf "%i" sizeFound)) pos

let reportTypesDifferent place tFound1 tFound2 pos =
  reportError ("Type mismatch in " + place + ": expected " +
               "equal types, but got " + ppAbsType tFound1 +
               " and " + ppAbsType tFound2) pos

let reportTypeWrongKind place kExp tFound pos =
  reportError ("Type mismatch in " + place + ": expected a(n) " +
               kExp + " type, but got " + ppAbsType tFound) pos

let reportArityWrong place nExp (args, res) pos =
  reportError ("Arity mismatch in " + place + ": expected " +
               "a function of arity " + string nExp + ", but got " +
               showFunType (args, res)) pos

let reportUnknownId kind name pos =
  reportError ("Unkown " + kind + " identifier: " + name) pos

let reportOther msg pos = reportError msg pos

let rec typeToAbsType (tp : Type) : AbsType =
  match tp with
  | Base btp -> Base btp
  | Tuple tps -> Tuple (List.map typeToAbsType tps)
  | Array tp -> Array (typeToAbsType tp)
  | TypeVar e -> TypeVar (impossible e)
  | TypeId (tp_id, tp_args) -> TypeId (tp_id, List.map typeToAbsType tp_args)
  | Sum cons_tp_opt_lst ->
    let (cons_lst, tp_opt_lst) = List.unzip cons_tp_opt_lst
    Sum (List.zip cons_lst (List.map (Option.map typeToAbsType) tp_opt_lst))

let makeTypeVarTable fname pos var_tps_opt tp_vars : TypeVarTable =
  match var_tps_opt with
  | Some var_tps ->
    if (List.length tp_vars) <> (List.length var_tps)
    then reportError (sprintf "Function %s expects %i type variables to be set but %i were set." fname (List.length tp_vars) (List.length var_tps)) pos
    else SymTab.fromList (List.zip tp_vars var_tps) // We know the two lists are of the same length because of the if-statement above
  | None -> 
    if tp_vars <> [] 
    then reportError (sprintf "Function %s expects %i type variables to be set but none were set." fname (List.length tp_vars)) pos // This needs to be changed if we implement type inference.
    else  SymTab.empty()
        
let rec substituteTypeVars tvtab abstp =
  match abstp with
  | Base btp -> Base btp
  | Array abstp -> Array (substituteTypeVars tvtab abstp)
  | Tuple asbtps -> Tuple (List.map (substituteTypeVars tvtab) asbtps)
  | TypeVar s ->
    match SymTab.lookup s tvtab with
    | Some abstp -> abstp
    | None -> failwith "Type variable not bound to type. Should have been caught by above if-statement."
  | TypeId (tp_id, tp_args) ->
    TypeId (tp_id, List.map (substituteTypeVars tvtab) tp_args)
  | Sum cons_abstp_opt_lst ->
    let (cons_lst, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
    Sum (List.zip cons_lst (List.map (Option.map (substituteTypeVars tvtab)) abstp_opt_lst))

let typeNormalForm (const_tabs : ConstantTables) (tp : AbsType) : AbsType =
  let (ttab, ctab) = (const_tabs.ttab, const_tabs.ctab)
<<<<<<< Updated upstream
  let rec typeNormalForm' (id_opt : TypeName option) (tp : AbsType) : AbsType =
    match tp with
    | Array arrtp -> Array (typeNormalForm' id_opt arrtp)
    | Tuple tps -> Tuple (List.map (typeNormalForm' id_opt) tps)
    | TypeVar v -> TypeVar v
    | Base btp -> Base btp
    | Sum cons_abstp_opt_lst -> // Unused TypeParameters makes it so we can't reconstruct the Type Arguments.
      let (cons_lst, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
      let tp_id =
        match SymTab.lookup cons_lst[0] ctab with
        | Some tp_id -> tp_id
        | None -> failwith "Constructor's type not part of ctab."
      let abstp_opt_lst' = List.map (Option.map (typeNormalForm' (Some tp_id))) abstp_opt_lst
      Sum (List.zip cons_lst abstp_opt_lst')
    | TypeId (tp_id, tp_args) ->
      let tp_args' = List.map (typeNormalForm' id_opt) tp_args
      if Some tp_id = id_opt 
      then TypeId (tp_id, tp_args')
      else 
        match SymTab.lookup tp_id ttab with
        | Some (tp_pars, tp') ->
          let tvtab = 
            if tp_pars.Length <> tp_args.Length 
            then raise (MyError(sprintf "Type %s expects %i type arguments but got %i" tp_id (tp_pars.Length) (tp_args.Length), (0,0)))
            else SymTab.fromList (List.zip tp_pars tp_args')
          typeNormalForm' id_opt (substituteTypeVars tvtab tp')
        | None -> raise (MyError (sprintf "Type %s was used but is not declared" tp_id, (0,0)))
  typeNormalForm' None tp 
  
// let rec typeNormalForm (const_tabs : ConstantTables) (tp : AbsType) : AbsType =
//   let (ttab, ctab) = (const_tabs.ttab, const_tabs.ctab)
//   match tp with
//   | TypeId (tp_id, tp_args) ->
//     let tp_args' = List.map (typeNormalForm const_tabs) tp_args
//     match SymTab.lookup tp_id ttab with
//     | Some (tp_pars, tp') ->
//       let tvtab = 
//         if tp_pars.Length <> tp_args.Length 
//         then raise (MyError(sprintf "Type %s expects %i type arguments but got %i" tp_id (tp_pars.Length) (tp_args.Length), (0,0)))
//         else SymTab.fromList (List.zip tp_pars tp_args')
//       match substituteTypeVars tvtab tp' with
//       | Sum (cons_abstp_opt_lst) -> // TypeId (tp_id, tp_args)
//         let (cons_lst, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
//         let abstp_opt_lst' = List.map (Option.map (substituteTypeVars tvtab)) abstp_opt_lst
//         Sum (List.zip cons_lst abstp_opt_lst')
//       | tp -> typeNormalForm const_tabs tp
//       // | TypeId (tp_id', tp_args') ->    
//       //   typeNormalForm const_tabs (TypeId (tp_id', tp_args'))
//       // | Array arrtp -> Array (typeNormalForm const_tabs arrtp)
//       // | Tuple tps -> Tuple (List.map (fun tp -> typeNormalForm const_tabs tp) tps)
//       // | TypeVar v -> failwith "After calling substituteTypeVars it should never be a TypeVar."
//       // | Base btp -> Base btp
//     | None -> raise (MyError (sprintf "Type %s was used but is not declared" tp_id, (0,0)))
//   | Array arrtp -> Array (typeNormalForm const_tabs arrtp)
//   | Tuple tps -> Tuple (List.map (fun tp -> typeNormalForm const_tabs tp) tps)
//   | TypeVar v -> TypeVar v
//   | Base btp -> Base btp
//   | Sum cons_abstp_opt_lst -> // Unused TypeParameters makes it so we can't reconstruct the Type Arguments.
//     let (cons_lst, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
//     let tp_id =
//       match SymTab.lookup cons_lst[0] ctab with
//       | Some (_, tp_id) -> tp_id
//       | None -> failwith "Constructor's type not part of ctab."
//     let rec helper tp =
//       match tp with
//       | TypeId (tp_id', tp_args) when tp_id' = tp_id -> TypeId (tp_id', tp_args)
//       | TypeId (tp_id', tp_args) -> 
//     List.map
=======
  match tp with
  | TypeId (tp_id, tp_args) ->
    let tp_args' = List.map (typeNormalForm const_tabs) tp_args
    match SymTab.lookup tp_id ttab with
    | Some (tp_pars, tp') ->
      let tvtab = 
        if tp_pars.Length <> tp_args.Length 
        then raise (MyError(sprintf "Type %s expects %i type arguments but got %i" tp_id (tp_pars.Length) (tp_args.Length), (0,0)))
        else SymTab.fromList (List.zip tp_pars tp_args')
      match substituteTypeVars tvtab tp' with
      | Sum (cons_abstp_opt_lst) -> TypeId (tp_id, tp_args)
        // let (cons_lst, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
        // let abstp_opt_lst' = List.map (Option.map (substituteTypeVars tvtab)) abstp_opt_lst
        // Sum (List.zip cons_lst abstp_opt_lst')
      | tp -> typeNormalForm const_tabs tp
      // | TypeId (tp_id', tp_args') ->    
      //   typeNormalForm const_tabs (TypeId (tp_id', tp_args'))
      // | Array arrtp -> Array (typeNormalForm const_tabs arrtp)
      // | Tuple tps -> Tuple (List.map (fun tp -> typeNormalForm const_tabs tp) tps)
      // | TypeVar v -> failwith "After calling substituteTypeVars it should never be a TypeVar."
      // | Base btp -> Base btp
    | None -> raise (MyError (sprintf "Type %s was used but is not declared" tp_id, (0,0)))
  | Array arrtp -> Array (typeNormalForm const_tabs arrtp)
  | Tuple tps -> Tuple (List.map (fun tp -> typeNormalForm const_tabs tp) tps)
  | TypeVar v -> TypeVar v
  | Base btp -> Base btp
  | Sum cons_abstp_opt_lst -> // Unused TypeParameters makes it so we can't reconstruct the Type Arguments.
    let (cons_lst, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
    let tp_id =
      match SymTab.lookup cons_lst[0] ctab with
      | Some tp_id -> tp_id
      | None -> failwith "Constructor's type not part of ctab."
    // Reconstructing type parameters.
    let tp_pars = 
    TypeId (tp_id, tp_pars)

    // let rec helper tp =
    //   match tp with
    //   | TypeId (tp_id', tp_args) when tp_id' = tp_id -> TypeId (tp_id', tp_args)
    //   | TypeId (tp_id', tp_args) -> 
    // List.map
>>>>>>> Stashed changes
//type int_ = int
//type tree<<'a>> = Leaf of 'a | Branch of (tree<<'a>>, 'a, tree<<'a>>)

let compareTypes (const_tab : ConstantTables) (tp1 : AbsType) (tp2 : AbsType) =
  printfn "%A" (typeNormalForm const_tab tp1)
  printfn "%A" (typeNormalForm const_tab tp2)
  printfn "Are they equal: %A" ((typeNormalForm const_tab tp1) = (typeNormalForm const_tab tp2))
  (typeNormalForm const_tab tp1) = (typeNormalForm const_tab tp2)

// let rec compareTypes (ttab : TypeTable) (tp1 : AbsType) (tp2 : AbsType) =
//   match (tp1, tp2) with
//   | (tp1, tp2) when tp1 = tp2 -> true
//   | (TypeId (tp_id, tp_args), tp')
//   | (tp', TypeId (tp_id, tp_args)) ->
//     printfn "EXPANDING %s" tp_id
//     match SymTab.lookup tp_id ttab with
//     | Some (tp_pars, tp) ->
//       if tp_pars.Length <> tp_args.Length then raise (MyError(sprintf "Type %s expects %i type arguments but got %i" tp_id (tp_pars.Length) (tp_args.Length), (0,0)))
//       else
//         let tvtab = SymTab.fromList (List.zip tp_pars tp_args)
//         compareTypes ttab (substituteTypeVars tvtab tp) tp'
//     | None -> raise (MyError (sprintf "Type %s was used but is not declared" tp_id, (0,0)))
//   // | (Base btp1, Base btp2) -> btp1 = btp2 
//   | (Array atp1, Array atp2) -> compareTypes ttab atp1 atp2
//   | (Tuple tps1, Tuple tps2) -> List.fold2 (fun b tp1 tp2 -> b && (compareTypes ttab tp1 tp2)) true tps1 tps2
//   // | (TypeVar v1, TypeVar v2) -> v1 = v2
//   | (Sum cons_abstp_opt_lst1, Sum cons_abstp_opt_lst2) ->
//     List.fold2 (fun b (cons1, abstp_opt1) (cons2, abstp_opt2) ->
//                   b &&
//                   (if cons1 = cons2 then
//                     match (abstp_opt1, abstp_opt2) with
//                     | (Some abstp1, Some abstp2) -> compareTypes ttab abstp1 abstp2
//                     | (None, None) -> true
//                     | _ -> failwith "Did not expect one constructors to have different value types."
//                   else false)
//                ) true cons_abstp_opt_lst1 cons_abstp_opt_lst2
//   | _ -> false

  

// let compareTypes (ttab : TypeTable) (tp1 : AbsType) (tp2 : AbsType) =
//   let rec recursiveTtabLookup tp =
//     match tp with
//     | TypeId (tp_id, tp_args) ->
//       match SymTab.lookup tp_id ttab with
//       | Some (tp_pars, tp) ->
//         if tp_pars.Length <> tp_args.Length then raise (MyError(sprintf "Type %s expects %i type arguments but got %i" tp_id (tp_pars.Length) (tp_args.Length), (0,0)))
//         else
//           let tvtab = SymTab.fromList (List.zip tp_pars tp_args)
//           recursiveTtabLookup (substituteTypeVars tvtab tp)
//       | None -> raise (MyError (sprintf "Type %s was used but is not declared" tp_id, (0,0)))
//     | _ -> tp
//   let tp1' = recursiveTtabLookup tp1
//   let tp2' = recursiveTtabLookup tp1
//   tp1' = tp2'

(* Type-check the two operands to a binary operator - they must both be
   of type 't'. Returns the decorated operands on success. *)
let rec checkBinOp  (const_tabs : ConstantTables)
                    (vtab : VarTable)
                    (pos : Position, t  : AbsType, e1 : UntypedExp, e2 : UntypedExp)
                  : (TypedExp * TypedExp) =
    let (t1, e1') = checkExp const_tabs vtab e1
    let (t2, e2') = checkExp const_tabs vtab e2
    if t1 <> t then
      reportTypeWrong "1st argument of binary operator" t t1 pos
    if t2 <> t then
      reportTypeWrong "2nd argument of binary operator" t t2 pos
    (e1', e2')

(* Determine the type of an expression.  On the way, decorate each
   node in the syntax tree with inferred types.  The result consists
   of a pair: the result type tupled with the type-decorated
   expression. An exception is raised immediately on the first type mismatch
   by reportError. (We could instead collect each error as part of the
   result of checkExp and report all errors at the end.) *)

and checkExp  (const_tabs : ConstantTables)
              (vtab : VarTable)
              (exp  : UntypedExp)
            : (AbsType * TypedExp) =
    let (ttab, ctab, ftab) = (const_tabs.ttab, const_tabs.ctab, const_tabs.ftab)
    match exp with
    | Constant  (v, pos) -> (typeToAbsType (valueType v), Constant (v, pos))
    | StringLit (s, pos) -> (Array (Base Char), StringLit (s, pos))
    | ArrayLit  ([], _, pos) -> reportOther "Impossible empty array" pos
    | ArrayLit  (exp::exps, _, pos) ->
        let (type_exp, exp_dec) = checkExp const_tabs vtab exp
        let exps_dec =
          List.map (fun ei -> let (ti, ei') = checkExp const_tabs vtab ei
                              if ti <> type_exp then
                                reportTypesDifferent "components of array literal"
                                                    type_exp ti pos
                              ei')
                  exps
        (Array type_exp, ArrayLit (exp_dec :: exps_dec, type_exp, pos))
    | TupleLit (exps, _, pos) ->
        let (tps, exps) = (List.map (checkExp const_tabs vtab) exps) |> List.unzip
        (Tuple tps, TupleLit (exps, Tuple tps, pos))
    | SumLit (cons, abstp_args_opt, exp_opt, pos) -> //    of ConsName * (AbsType list) option * Exp<'T> option * Position
        // - That the constructor exists.
        let cons_tp_id =
          match SymTab.lookup cons ctab with
          | None -> raise (MyError (sprintf "Constructor %s does not belong to a defined type" cons, pos))
          | Some tp_id -> tp_id
        let (tp_pars, tp_with_type_vars) =
          match SymTab.lookup cons_tp_id ttab with
          | None ->  failwith "TypeId in ConsTable was not in TypeTable"
          | Some tup -> tup       
        // - Its type arguments fit with what the constructor expects.
        let tvtab =
          match (tp_pars, Option.defaultValue [] abstp_args_opt) with
          | (tp_pars, abstp_args) when tp_pars.Length = abstp_args.Length ->
            SymTab.fromList (List.zip tp_pars abstp_args)
          | (tp_pars, abstp_args) -> 
            raise (MyError (sprintf "Type %s expects %i type arguments but was given %i" cons_tp_id (tp_pars.Length) (abstp_args.Length), pos))
        let tp = substituteTypeVars tvtab tp_with_type_vars
        match tp with
        | Sum cons_abstp_opt_lst -> //Sum of (((ConsName * (GType<'V> option)) list))
          // Find the cons and the possible sattelite data:
          let exp_expected_tp_opt =
            match List.tryFind (fun (cons', _) -> cons' = cons) cons_abstp_opt_lst with
            | None -> failwith "Type in ConsTable did not contain itself."
            | Some (_, exp_expected_tp_opt) -> exp_expected_tp_opt
          match (exp_expected_tp_opt, exp_opt) with
          | (None, None) -> (tp,  SumLit (cons, abstp_args_opt, None, pos))//AbsType * TypedExp)
          | (Some exp_expected_tp, Some exp) ->
            // - Its expression has the correct type.
            let (exp_actual_tp, typed_exp) = checkExp const_tabs vtab exp
            if compareTypes const_tabs exp_expected_tp exp_actual_tp then // POSSIBLY MODULO TYPEID DIFFERENCES????
              (tp,  SumLit (cons, abstp_args_opt, Some typed_exp, pos))
            else reportTypeWrong (sprintf "data to constructor %s" cons) exp_expected_tp exp_actual_tp pos
          | (Some exp_expected_tp, None) -> raise (MyError (sprintf "Constructor %s expected a value of type %s but none was given" cons (ppAbsType exp_expected_tp), pos))
          | (None, Some _) -> raise (MyError (sprintf "Constructor %s does not expect a value but was given one" cons, pos))
        | _ -> failwith "TypeId from ConsTable was not sum type."
    | Var (s, pos) ->
        match SymTab.lookup s vtab with
          | None   -> reportUnknownId "variable" s pos
          | Some t -> (t, Var (s, pos))
    | Plus (e1, e2, pos) ->
        let (e1_dec, e2_dec) = checkBinOp const_tabs vtab (pos, Base Int, e1, e2)
        (Base Int, Plus (e1_dec, e2_dec, pos))
    | Minus (e1, e2, pos) ->
        let (e1_dec, e2_dec) = checkBinOp const_tabs vtab (pos, Base Int, e1, e2)
        (Base Int, Minus (e1_dec, e2_dec, pos))
    | Times (e1, e2, pos) ->
        let (e1_dec, e2_dec) = checkBinOp const_tabs vtab (pos, Base Int, e1, e2)
        (Base Int, Times (e1_dec, e2_dec, pos))
    | Divide (e1, e2, pos) ->
        let (e1_dec, e2_dec) = checkBinOp const_tabs vtab (pos, Base Int, e1, e2)
        (Base Int, Divide (e1_dec, e2_dec, pos))
    | And (e1, e2, pos) ->
        let (e1_dec, e2_dec) = checkBinOp const_tabs vtab (pos, Base Bool, e1, e2)
        (Base Bool, And (e1_dec, e2_dec, pos))
    | Or (e1, e2, pos) ->
        let (e1_dec, e2_dec) = checkBinOp const_tabs vtab (pos, Base Bool, e1, e2)
        (Base Bool, Or (e1_dec, e2_dec, pos))
    | Not (e, pos) ->
        let (t, e') = checkExp const_tabs vtab e
        if t = Base Bool then (Base Bool, Not (e', pos))
        else reportTypeWrong "argument to not" (Base Bool) t pos
    | Negate (e, pos) ->
        let (t, e') = checkExp const_tabs vtab e
        if t = Base Int then (Base Int, Negate (e', pos))
        else reportTypeWrong "argument to negate" (Base Int) t pos
    (* The types for e1, e2 must be the same. The result is always a Bool. *)
    | Equal (e1, e2, _, pos) ->
        let  (t1, e1') = checkExp const_tabs vtab e1
        let  (t2, e2') = checkExp const_tabs vtab e2
        if t1 = t2 then
          (Base Bool, Equal (e1', e2', t1, pos))
        else
          reportTypesDifferent "arguments of == " t1 t2 pos
    | Less (e1, e2, pos) ->
        let  (t1, e1') = checkExp const_tabs vtab e1
        let  (t2, e2') = checkExp const_tabs vtab e2
        match (t1 = t2, t1) with
          | (false, _) -> reportTypesDifferent "arguments of < " t1 t2 pos
          | (true, Array _) -> reportTypeWrongKind "arguments of < " "base" t1 pos
          | (true, Tuple _) -> reportTypeWrongKind "arguments of < " "TUPLES NOT IMPLEMENTED YET" t1 pos
          | _ -> (Base Bool, Less (e1', e2', pos))
    | If (pred, e1, e2, pos) ->
        let (pred_t, pred') = checkExp const_tabs vtab pred
        let (t1, e1') = checkExp const_tabs vtab e1
        let (t2, e2') = checkExp const_tabs vtab e2
        let target_type = if t1 = t2 then t1
                          else reportTypesDifferent "branches of conditional"
                                                    t1 t2 pos
        match pred_t with
          | Base Bool -> (target_type, If (pred', e1', e2', pos))
          | _ -> reportTypeWrong "predicate in conditional" (Base Bool) pred_t pos
    (* Look up f in function table, get a list of expected types for each
       function argument and an expected type for the return value. Check
       each actual argument.  Ensure that each actual argument type has the
       expected type. *)
    | Case (match_exp, cases, pos) -> //Exp<'T> * ((ConsName * ((AbsType list) option) * (VarName option) * Exp<'T>) list) * Position
        // Checking that the cases are correct themselves:
        // Check that all cases map to the same TypeId.
        let (cons_lst, tp_args_opt_lst, vname_opt_lst, case_exp_lst) = List.foldBack (fun (c, t, v, e) (cs, ts, vs, es) -> (c::cs, t::ts, v::vs, e::es)) cases ([],[],[],[])
        // Get the Type and parameters from the TypeId.
        let (tp_pars, abstp) = List.map (fun cons -> getTypeFromCons const_tabs cons pos) cons_lst |> Set.ofList |> function s when (Set.count s) = 1 -> Set.minElement s | _ -> raise (MyError ("Types of constructors in case-of do not match", pos))
        // - If it has type parameters, check that all cases have the correct number of arguments and that they are the same.
        let tp_args_opt = Set.ofList tp_args_opt_lst |> function s when (Set.count s) = 1 -> Set.minElement s | _ -> raise (MyError ("Type arguments of constructors in case-of do not match", pos))
        let tvtab =
          match (tp_pars, tp_args_opt) with
          | ([], None) -> SymTab.empty()
          | (tp_pars, Some abstp_lst) when tp_pars.Length = abstp_lst.Length ->
            SymTab.fromList (List.zip tp_pars abstp_lst)
          | _ -> raise (MyError (sprintf "Constructor type expected %i type parameters but got %i type arguments" (List.length tp_pars) (List.length (Option.defaultValue [] tp_args_opt)), pos))
        // - Check that the constructors that binds values, actually need values and vice versa.
        let cons_abstp_opt_lst =
          match abstp with
          | Sum cons_abstp_opt_lst ->
            List.iter2 (fun (cons, v_opt) (cons', abstp_opt) ->
                        if cons <> cons' then raise (MyError (sprintf "Constructors need to be in the order of definition (expected %s got %s)" cons' cons, pos))
                        match (v_opt, abstp_opt) with
                          (None, None)
                        | (Some _, Some _) -> ()
                        | (Some _, None) -> raise (MyError ("Constructor %s has no value but has variable", pos))
                        | (None, Some _) -> raise (MyError ("Constructor %s has value but has no variable", pos))
                      ) (List.zip cons_lst vname_opt_lst) cons_abstp_opt_lst
            cons_abstp_opt_lst
          | _ -> failwith "Type in ConsTable was not sum type."
        let expected_tp = substituteTypeVars tvtab abstp
        // Check the match_exp
        let (match_tp, match_exp_typed) = checkExp const_tabs vtab match_exp
        // Check that it has the correct type
        if not (compareTypes const_tabs expected_tp match_tp) then
          reportTypeWrong "expression in case-of" expected_tp match_tp pos
        // For all constructors bind the possible type and check their expression evaluate to the same type.
        let (tp_cases, typed_exp_cases) = List.map3 (fun cons vname_opt case_exp ->
                                                      let (_, cons_val_tp_opt) = List.find (fun (cons', _) -> cons = cons') cons_abstp_opt_lst
                                                      let vtab' =
                                                        match (vname_opt, cons_val_tp_opt) with
                                                        | (Some vn, Some cons_val_tp) -> SymTab.bind vn cons_val_tp vtab
                                                        | (None, None) -> vtab
                                                        | _ -> failwith "Incongruency between constructor possible varname and constructor possible type should have been caught above."
                                                      checkExp const_tabs vtab' case_exp
                                                    ) cons_lst vname_opt_lst case_exp_lst |> List.unzip
        let tp_case =
          List.fold2 (fun prior_tp cur_tp cons ->
                        if prior_tp = cur_tp then cur_tp
                        else reportTypeWrong (sprintf "case for constructor %s" cons) prior_tp cur_tp pos
                     ) tp_cases[0] tp_cases cons_lst
        let cases_typed = List.map2 (fun (cons, tp_args_opt, vname_opt) typed_exp_case -> (cons, tp_args_opt, vname_opt, typed_exp_case)) (List.zip3 cons_lst tp_args_opt_lst vname_opt_lst) typed_exp_cases
        (tp_case, Case (match_exp_typed, cases_typed, pos))

    | Apply (f, var_tps_opt, args_tps, pos) ->
        let (tp_vars, result_type, expected_arg_types, _) =
            match SymTab.lookup f ftab with
              | Some tup -> tup
              | None     -> reportUnknownId "function" f pos
        let (args, _) = List.unzip args_tps
        let nargs = List.length args
        let ntypes =  List.length expected_arg_types
        if nargs <> ntypes then
          reportOther ("Arity mismatch: expected " + string ntypes +
                       " argument(s), but got " + string nargs) pos
        let tvtab = makeTypeVarTable f pos var_tps_opt tp_vars
        let (tps_args, args_dec) =
            List.mapi2 (fun i ti ai ->
                          let (ti', ai') = checkExp const_tabs vtab ai
                          let renamed_ti = substituteTypeVars tvtab ti
                          if not (compareTypes const_tabs ti renamed_ti) then
                            reportTypeWrong ("function argument #"+string (i+1))
                                            renamed_ti ti' pos
                          else (ti', ai')
                        ) expected_arg_types args
            |> List.unzip
        let substitued_result_type = substituteTypeVars tvtab result_type
        (substitued_result_type, Apply (f, var_tps_opt, (List.zip args_dec tps_args), pos))

    | Let (pat, exp, _, exp_body, pos) ->
      // Check that none of the variables in the pattern have the same name
      let names_num = extractNamesFromPattern pat |> List.countBy id
      List.iter (fun (name, n) ->
              if n > 1 then
                raise (MyError( "Variable name " + name + " is used multiple times in same let binding.", pos ))
              else ()
            ) names_num
      
      let (t1, exp_dec) = checkExp const_tabs vtab exp

      let rec bindPatToType pat' tp vtab =
        match (pat', tp) with
          | (TuplePat pats, Tuple tps) when pats.Length = tps.Length ->
            List.fold2 (fun vtab' pat' tp -> bindPatToType pat' tp vtab') vtab pats tps
          | (Wildcard, _) -> vtab
          | (Variable name, tp) -> SymTab.bind name tp vtab
          | _ -> reportTypePatternWrong "let-pattern" t1 pat pos

      let new_vtab = bindPatToType pat t1 vtab
      let (t2, exp_body_dec) = (checkExp const_tabs new_vtab exp_body)
      (t2, Let (pat, exp_dec, t1, exp_body_dec, pos))

            //   (ftab : FunTable)
            //   (vtab : VarTable)
            //   (exp  : UntypedExp)
            // : (Type * TypedExp) =
    | Read (t, pos) ->
        match t with
          | Int | Char ->  (Base t, Read (t, pos))
          | _ -> reportTypeWrongKind "argument of read" "int or char" (Base t) pos
    | Write (ets, pos) ->
        let tes = List.map (fun (e, _ ) -> checkExp const_tabs vtab e) (ets)
        let ets' = List.map (fun (a, b) -> (b, a)) tes
        match List.unzip ets' with
          | (_, [t]) -> (t, Write (ets', pos))
          | (_, ts) -> (Tuple ts, Write (ets', pos))
    | Index (a_exp, i_exp, _, pos) ->
        let (a_type, a_exp_dec) = checkExp const_tabs vtab a_exp
        let (i_type, i_exp_dec) = checkExp const_tabs vtab i_exp
        if i_type <> Base Int then
          reportTypeWrong "indexing expression" (Base Int) i_type pos
        let elem_type =
          match a_type with
            | Array t -> t
            | other -> reportTypeWrongKind ("indexed array expression (" + (ppExp ppUntype 0 a_exp) + ")") "array" other pos
        (elem_type, Index (a_exp_dec, i_exp_dec, elem_type, pos))
    | TupleEntry (t_exp, _, i, pos) ->
      let (t_type, t_exp_dec) = checkExp const_tabs vtab t_exp
      // Chech that the expression has an i'th entry
      match t_type with
        | Tuple tps when (List.length tps) > i ->
          (tps.[i], TupleEntry (t_exp_dec, t_type, i, pos))
        | Tuple tps ->
          reportWrongTupleSize "tuple entry" (i+1) (List.length tps) pos
        | _ ->
          reportNotTupleType "tuple entry" t_type pos
    | Iota (n_exp, pos) ->
        let  (e_type, n_exp_dec) = checkExp const_tabs vtab n_exp
        if e_type <> Base Int then
          reportTypeWrong "argument of iota" (Base Int) e_type pos
        (Array (Base Int), Iota (n_exp_dec, pos))
    | Length (arr_exp, _, pos) ->
        let  (arr_type, arr_exp_dec) = checkExp const_tabs vtab arr_exp
        match arr_type with
          | Array t -> (Base Int, Length(arr_exp_dec, t, pos))
          | _ -> reportTypeWrongKind "argument of length" "array" arr_type pos
    | Map (f, arr_exp, _, _, pos) ->
        let (arr_type, arr_exp_dec) = checkExp const_tabs vtab arr_exp
        let elem_type =
            match arr_type with
              | Array t -> t
              | _ -> reportTypeWrongKind "second argument of map" "array" arr_type pos
        let (f', f_res_type, f_arg_type) =
            match checkFunArg const_tabs vtab pos f with
              | (f', res, [a1]) -> (f', res, a1)
              | (_, res, args) ->
                   reportArityWrong "first argument of map" 1 (args,res) pos
        if elem_type <> f_arg_type then
          reportTypesDifferent "function-argument and array-element types in map"
                               f_arg_type elem_type pos
        (Array f_res_type, Map (f', arr_exp_dec, elem_type, f_res_type, pos))

    | Reduce (f, e_exp, arr_exp, _, pos) ->
        let (e_type  , e_dec  ) = checkExp const_tabs vtab e_exp
        let (arr_type, arr_dec) = checkExp const_tabs vtab arr_exp
        let elem_type =
            match arr_type with
              | Array t -> t
              | _ -> reportTypeWrongKind "third argument of reduce" "array" arr_type pos
        let (f', f_argres_type) =
            match checkFunArg const_tabs vtab pos f with
              | (f', res, [a1; a2]) ->
                  if a1 <> a2 then
                     reportTypesDifferent "argument types of operation in reduce"
                                          a1 a2 pos
                  if res <> a1 then
                     reportTypesDifferent "argument and return type of operation in reduce"
                                          a1 res pos
                  (f', res)
              | (_, res, args) ->
                  reportArityWrong "operation in reduce" 2 (args,res) pos
        if elem_type <> f_argres_type then
          reportTypesDifferent "operation and array-element types in reduce"
                               f_argres_type elem_type pos
        if e_type <> f_argres_type then
          reportTypesDifferent "operation and start-element types in scan"
                               f_argres_type e_type pos
        (f_argres_type, Reduce (f', e_dec, arr_dec, elem_type, pos))

    | Replicate (ne, ae, _, pos) ->
        let (ne_type, ne_dec) = checkExp const_tabs vtab ne
        let (ae_type, ae_dec) = checkExp const_tabs vtab ae
        if ne_type = Base Int then
          (Array ae_type, Replicate (ne_dec, ae_dec, ae_type, pos))
        else reportTypeWrong "first argument \"replicate\"" (Base Int) ne_type pos

    | Filter (f, arr_exp, _, pos) ->
        let (arr_type, arr_exp_dec) = checkExp const_tabs vtab arr_exp
        let elem_type =
            match arr_type with
              | Array t -> t
              | _ -> reportTypeWrongKind "third argument of filter" "array" arr_type pos
        let (f', f_res_type, f_arg_type) =
            match checkFunArg const_tabs vtab pos f with
              | (f', Base Bool, [a1]) -> (f', Base Bool, a1)
              | (_, res, [a1]) -> reportTypeWrongKind "return type of function in filter" "bool" res pos
              | (_, res, args) ->
                reportArityWrong "first argument of map" 1 (args,res) pos
        if elem_type = f_arg_type then
          (arr_type, Filter (f', arr_exp_dec, elem_type, pos))
        else reportTypesDifferent "function-argument and array-element types in filter"
                               f_arg_type elem_type pos

    | Scan (f, e_exp, arr_exp, _, pos) ->
        let (e_type, e_dec) = checkExp const_tabs vtab e_exp
        let (arr_type, arr_dec) = checkExp const_tabs vtab arr_exp
        let elem_type =
          match arr_type with
            | Array t -> t
            | _ -> reportTypeWrongKind "third argument of scan" "array" arr_type pos
        let (f', f_argres_type) =
          match (checkFunArg const_tabs vtab pos f) with
            | (f', res, [a1; a2]) ->
              if a1 <> a2 then
                reportTypesDifferent "argument types of operation in scan"
                                      a1 a2 pos
              else if res <> a1 then
                reportTypesDifferent "argument and return type of operation in scan"
                                      a1 res pos
              else (f', res)
            | (_, res, args) ->
                reportArityWrong "operation in scan" 2 (args,res) pos
        if elem_type <> f_argres_type then
          reportTypesDifferent "operation and array-element types in scan"
                                f_argres_type elem_type pos
        else if e_type <> f_argres_type then
          reportTypesDifferent "operation and start-element types in scan"
                                f_argres_type e_type pos
        else (arr_type, Scan (f', e_dec, arr_dec, elem_type, pos))

and checkFunArg  (const_tabs : ConstantTables)
                 (vtab : VarTable)
                 (pos  : Position)
                 (ff   : UntypedFunArg)
               : (TypedFunArg * AbsType * AbsType list) =
  let ftab = const_tabs.ftab
  match ff with
  | FunName (fname, var_tps_opt) ->
    let (tp_vars, ret_type, arg_types, _) =
        match SymTab.lookup fname ftab with
          | Some tup -> tup
          | None     -> reportUnknownId "parameter function" fname pos
    let tvtab = makeTypeVarTable fname pos var_tps_opt tp_vars    
    let arg_types' = List.map (substituteTypeVars tvtab) arg_types
    let ret_type' = substituteTypeVars tvtab ret_type
    (FunName (fname, var_tps_opt), ret_type', arg_types')
  | Lambda (rettype, parms, body, funpos) ->
    let lambda = FunDec ("<lambda>", [], rettype, parms, body, funpos)
    let (FunDec (_, _, _, _, body', _)) =
        checkFunWithVtable const_tabs vtab pos lambda
    let parms_tps = List.map (fun (Param (_, ty)) -> untypeToAbsType ty funpos) parms
    let parms' = List.map2 (fun (Param (pat, _)) tp' -> Param (pat, tp')) parms parms_tps
    let rettype' = untypeToAbsType rettype funpos
    ( Lambda (rettype', parms', body', pos)
    , rettype'
    , parms_tps)


(* Check a function declaration, but using a given vtable rather
than an empty one. *)
and checkFunWithVtable  (const_tabs : ConstantTables)
                        (vtab : VarTable)
                        (pos  : Position)
                        (fdec : UntypedFunDec)
                      : TypedFunDec =
    let (FunDec (fname, tp_vars, rettype, parms, body, funpos)) = fdec
    //if tp_vars <> [] then failwith "FunDec with Type variables not yet implemented."
    (* Expand vtable by adding the parameters to vtab. *)
    let rec addParam ptable pat ty =
      match (pat, ty) with
      | (Wildcard, _) -> ptable
      | (Variable pname, ty) ->
        match SymTab.lookup pname ptable with
        | Some _ -> reportOther ("Multiple parameters named " + pname)
                                funpos
        | None   -> SymTab.bind pname ty ptable
      | (TuplePat pats, Tuple tys) when (List.length pats) = (List.length tys) ->
        List.fold2 addParam ptable pats tys
      | (TuplePat pats, _) ->
        reportTypePatternWrong "parameter-pattern" ty pat pos
    let (pats, tys) = List.map (fun (Param (pat, ty)) -> (pat, ty)) parms |> List.unzip 
    let tys' = (List.map (fun t -> untypeToAbsType t pos) tys)
    let parms' = List.map Param (List.zip pats tys')
    let paramtable = List.fold2 addParam (SymTab.empty()) pats tys'
    let vtab' = SymTab.combine paramtable vtab
    let (body_type, body') = checkExp const_tabs vtab' body
    let rettype' = untypeToAbsType rettype funpos
    if body_type = rettype'
    then (FunDec (fname, tp_vars, rettype', parms', body', pos))
    else reportTypeWrong "function body" rettype' body_type funpos


(* Convert a funDec into the (fname, ([arg types], result type),
   pos) entries that the function table, ftab, consists of, and
   update the function table with that entry. *)
let updateFunctionTable  (ftab   : FunTable)
                         (fundec : UntypedFunDec)
                       : FunTable =
    let (FunDec (fname, tp_vars, ret_type, args, _, pos)) = fundec
    //if tp_vars <> [] then failwith "FunDec with Type variables not yet implemented."
    let arg_types = List.map (fun (Param (_, ty)) -> untypeToAbsType ty pos) args
    match SymTab.lookup fname ftab with
    | Some (_, _, _, old_pos) -> reportOther ("Duplicate function " + fname) pos
    | None -> SymTab.bind fname (tp_vars, untypeToAbsType ret_type pos, arg_types, pos) ftab

(* Functions are guaranteed by syntax to have a known declared type.  This
   type is checked against the type of the function body, taking into
   account declared argument types and types of other functions called.
 *)
let checkFun  (const_tabs : ConstantTables)
              (fundec : UntypedFunDec)
            : TypedFunDec =
    let ftab = const_tabs.ftab
    let (FunDec (fname, tp_vars, rettype, parms, _, funpos)) = fundec
    // Check that there are no repeat type variables
    let typeVarsString tp_vars = String.concat ", " (Set.map (sprintf "'%s") tp_vars)
    let tp_vars_set = List.fold (fun tp_var_set tp_var ->
                                  if Set.contains tp_var tp_var_set then
                                    reportError (sprintf "Function %s contains the type variable '%s multiple times within <<...>>." fname tp_var) funpos
                                  else Set.add tp_var tp_var_set) Set.empty tp_vars
    // Check that all type variables are used in the type of the function
    let rec collectTypeVars = function
      | Base btp -> Set.empty
      | Array abstp -> collectTypeVars abstp
      | Tuple abstps -> List.fold (fun s abstp -> Set.union s (collectTypeVars abstp)) Set.empty abstps
      | TypeVar s -> Set.singleton s
      | TypeId (_, tp_args) -> List.fold (fun s abstp -> Set.union s (collectTypeVars abstp)) Set.empty tp_args
      | Sum cons_abstp_opt_lst -> 
        List.map snd cons_abstp_opt_lst 
        |> List.map (Option.map collectTypeVars)
        |> List.map (Option.defaultValue Set.empty)
        |> Set.unionMany
  
    let fun_types_tp_vars_set = collectTypeVars (Tuple ((untypeToAbsType rettype funpos)::(List.map (fun (Param (_, abstp)) -> untypeToAbsType abstp funpos) parms)))
    
    let unused_tp_vars = Set.difference tp_vars_set fun_types_tp_vars_set
    let undefined_tp_vars = Set.difference fun_types_tp_vars_set tp_vars_set

    if unused_tp_vars <> Set.empty then 
      // reportError (sprintf "In function %s the following type variables are unused: %s" fname (typeVarsString unused_tp_vars)) funpos
      printWarningPos (sprintf "In function %s the following type variables are unused: %s" fname (typeVarsString unused_tp_vars)) funpos
    if undefined_tp_vars <> Set.empty then  
      reportError (sprintf "In function %s the following type variables are used but never declared: %s" fname (typeVarsString undefined_tp_vars)) funpos

    // Check that the function is internally consistent.
    checkFunWithVtable const_tabs (SymTab.empty()) funpos fundec

let checkProg (prog : Prog<Untype>) : Prog<AbsType> =
    let (untype_tdecs, funDecs) = prog
    let ftab = List.fold updateFunctionTable initFunctionTable funDecs
    let ttab = buildTtab untype_tdecs
    let ctab = buildCtab untype_tdecs
    let const_tabs = {ttab = ttab; ctab = ctab; ftab = ftab}  
    let decorated_funDecs = List.map (checkFun const_tabs) funDecs
    let tdecs = SymTab.toList ttab
    match SymTab.lookup "main" ftab with
    | None         -> reportOther "No main function defined" (0,0)
    | Some ([], _, [], _) -> (tdecs, decorated_funDecs)  (* all fine! *)
    | Some (tp_vars, _, [], mainpos) -> reportError "main function should not take any type variables." mainpos
    | Some (_, ret_type, args, mainpos) ->
      reportArityWrong "declaration of main" 0 (args,ret_type) mainpos
