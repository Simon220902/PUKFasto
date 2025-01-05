(* A type-checker for Fasto. *)

// WE NEED TO USE compareTypes in places where we are just using =!!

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
type FunTable = SymTab.SymTab<(FunName list * AbsType * AbsType list * Position)>
type VarTable = SymTab.SymTab<AbsType>
type TypeVarTable = SymTab.SymTab<AbsType>
type ConstantTables = { ttab: TypeTable<AbsType>; ctab: ConsTable; ftab: FunTable}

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
               (ppPat 0 pat) + ", but got value of type " + (ppAbsType tExp)) pos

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

let rec substituteTypeVars (ttab : TypeTable<AbsType>) tvtab abstp =
  match abstp with
  | Base btp -> Base btp
  | Array abstp -> Array (substituteTypeVars ttab tvtab abstp)
  | Tuple asbtps -> Tuple (List.map (substituteTypeVars ttab tvtab) asbtps)
  | TypeVar s ->
    match SymTab.lookup s tvtab with
    | Some abstp -> abstp
    | None -> 
      failwith "Type variable not bound to type. Should have been caught by type checker."
  | TypeId (tp_id, tp_args) -> TypeId (tp_id, List.map (substituteTypeVars ttab tvtab) tp_args)
  
let rec removeTypeAlias (ttab : TypeTable<AbsType>) abstp =
  match abstp with
  | Base _ | TypeVar _ -> abstp
  | Array abstp' -> Array (removeTypeAlias ttab abstp')
  | Tuple asbtps -> Tuple (List.map (removeTypeAlias ttab) asbtps)
  | TypeId (tp_id, tp_args) ->
    let tp_args' = List.map (removeTypeAlias ttab) tp_args
    match SymTab.lookup tp_id ttab with
    | Some (tp_pars, Alias abstp') when tp_pars.Length = tp_args'.Length ->
      let tvtab = SymTab.fromList (List.zip tp_pars tp_args')
      removeTypeAlias ttab (substituteTypeVars ttab tvtab abstp')
    | Some (tp_pars, Alias abstp') -> 
      raise (MyError (sprintf "Type %s expects %i type arguments but got %i" 
        tp_id tp_pars.Length tp_args'.Length, (0,0)))
    | Some (tp_pars, Sum _) -> TypeId (tp_id, tp_args')
    | None -> raise (MyError (sprintf "Type %s was used but is not declared" tp_id, (0,0)))

let makeTypeVarTable ttab fname pos var_tps_opt tp_vars : TypeVarTable =
  match var_tps_opt with
  | Some var_tps ->
    if (List.length tp_vars) <> (List.length var_tps) then
     reportError (sprintf "Function %s expects %i type arguments but %i were given." 
      fname (List.length tp_vars) (List.length var_tps)) pos
    // We know the two lists are of the same length because of the if-statement above
    else SymTab.fromList (List.zip tp_vars (List.map (removeTypeAlias ttab) var_tps))
  | None -> 
    if tp_vars <> [] then
    // This needs to be changed if we implement type inference.
      reportError (sprintf "Function %s expects %i type arguments but none were given."
        fname (List.length tp_vars)) pos 
    else SymTab.empty()

let compareTypes ttab (tp1 : AbsType) (tp2 : AbsType) =
  tp1 = tp2

let bindPatToType pos where_str pat tp vtab =
  let rec bindPatToTypeHelper pat' tp' vtab =
    match (pat', tp') with
    | (TuplePat pats, Tuple tps) when pats.Length = tps.Length ->
      List.fold2 (fun vtab' pat' tp' -> bindPatToTypeHelper pat' tp' vtab') vtab pats tps
    | (Wildcard, _) -> vtab
    | (Variable name, tp') -> SymTab.bind name tp' vtab
    | _ -> reportTypePatternWrong (sprintf "%s-pattern" where_str) tp pat pos
  bindPatToTypeHelper pat tp vtab

(* Type-check the two operands to a binary operator - they must both be
   of type 't'. Returns the decorated operands on success. *)
let rec checkBinOp  (const_tabs : ConstantTables)
                    (vtab : VarTable)
                    (pos : Position, t  : AbsType, e1 : UntypedExp, e2 : UntypedExp)
                  : (TypedExp * TypedExp) =
    let ttab = const_tabs.ttab
    let (t1, e1') = checkExp const_tabs vtab e1
    let (t2, e2') = checkExp const_tabs vtab e2
    let t' = removeTypeAlias ttab t
    if not (compareTypes ttab t1 t') then
      reportTypeWrong "1st argument of binary operator" t' t1 pos
    if not (compareTypes ttab t2 t') then
      reportTypeWrong "2nd argument of binary operator" t' t2 pos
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
                              if not (compareTypes ttab ti type_exp) then
                                reportTypesDifferent "components of array literal"
                                                    type_exp ti pos
                              ei')
                  exps
        (Array type_exp, ArrayLit (exp_dec :: exps_dec, type_exp, pos))
    | TupleLit (exps, _, pos) ->
        let (tps, exps) = (List.map (checkExp const_tabs vtab) exps) |> List.unzip
        (Tuple tps, TupleLit (exps, Tuple tps, pos))
    | SumLit (cons, untp_args_opt, exp_opt, pos) -> //    of ConsName * (AbsType list) option * Exp<'T> option * Position
        let abstp_args_opt = Option.map (List.map (fun untp -> untypeToAbsType untp)) untp_args_opt
        // - That the constructor exists.
        let cons_tp_id =
          match SymTab.lookup cons ctab with
          | None -> 
            raise (MyError (sprintf "Constructor %s does not belong to a defined type" cons, pos))
          | Some tp_id -> tp_id
        let (tp_pars, cons_abstp_opt_lst) =
          match SymTab.lookup cons_tp_id ttab with
          | Some (tp_pars, Sum cons_abstp_opt_lst) -> (tp_pars, cons_abstp_opt_lst)
          | _ ->  failwith "TypeId in ConsTable was not in TypeTable or not SumType."
        // - Its type arguments fit with what the constructor expects.
        let tvtab =
          let abstp_args = Option.defaultValue [] abstp_args_opt |> List.map (removeTypeAlias ttab)
          if tp_pars.Length = abstp_args.Length then SymTab.fromList (List.zip tp_pars abstp_args)
          else 
            raise (MyError (sprintf "Type %s expects %i type arguments but was given %i" 
              cons_tp_id (tp_pars.Length) (abstp_args.Length), pos))
        // Find the cons and the possible payload type:
        let exp_expected_abstp_opt =
          match List.tryFind (fun (cons', _) -> cons' = cons) cons_abstp_opt_lst with
          | None -> failwith "Type in ConsTable did not contain itself."
          | Some (_, exp_expected_tp_opt) -> exp_expected_tp_opt
        // - Its expression has the correct type.
        let tp = 
          TypeId (cons_tp_id, Option.defaultValue [] abstp_args_opt)
          |> removeTypeAlias ttab
        match (exp_expected_abstp_opt, exp_opt) with
        | (Some exp_expected_abstp, Some exp) ->
          let exp_expected_tp = substituteTypeVars ttab tvtab exp_expected_abstp |> removeTypeAlias ttab
          let (exp_tp, exp') = checkExp const_tabs vtab exp
          if compareTypes ttab exp_expected_tp exp_tp then (tp, SumLit (cons, abstp_args_opt, Some exp', pos))
          else reportTypeWrong (sprintf "payload to constructor %s" cons) exp_expected_tp exp_tp pos
        | (None, None) -> (tp, SumLit (cons, abstp_args_opt, None, pos))
        | (Some exp_expected_tp, None) -> 
          raise (MyError (sprintf "Constructor %s expected a value of type %s but none was given" 
            cons (ppAbsType exp_expected_tp), pos))
        | (None, Some _) -> 
          raise (MyError (sprintf "Constructor %s does not expect a value but was given one" cons, pos))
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
        if compareTypes ttab t (Base Bool) then (Base Bool, Not (e', pos))
        else reportTypeWrong "argument to not" (Base Bool) t pos
    | Negate (e, pos) ->
        let (t, e') = checkExp const_tabs vtab e
        if compareTypes ttab t (Base Int) then (Base Int, Negate (e', pos))
        else reportTypeWrong "argument to negate" (Base Int) t pos
    (* The types for e1, e2 must be the same. The result is always a Bool. *)
    | Equal (e1, e2, _, pos) ->
        let  (t1, e1') = checkExp const_tabs vtab e1
        let  (t2, e2') = checkExp const_tabs vtab e2
        if compareTypes ttab t1 t2 then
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
          | (true, TypeId _) -> reportTypeWrongKind "arguments of < " "SUM TYPES NOT IMPLEMENTED YET" t1 pos
          | _ -> (Base Bool, Less (e1', e2', pos))
    | If (pred, e1, e2, pos) ->
        let (pred_t, pred') = checkExp const_tabs vtab pred
        let (t1, e1') = checkExp const_tabs vtab e1
        let (t2, e2') = checkExp const_tabs vtab e2
        let target_type = if compareTypes ttab t1 t2 then t1
                          else reportTypesDifferent "branches of conditional"
                                                    t1 t2 pos
        match pred_t with
          | Base Bool -> (target_type, If (pred', e1', e2', pos))
          | _ -> reportTypeWrong "predicate in conditional" (Base Bool) pred_t pos
    | Case (match_exp, _, cases, pos) ->
        // Checking that the cases are correct themselves:
        let (cons_lst, pat_opt_lst, case_exp_lst) = List.unzip3 cases
        // - Check that all cases map to the same TypeId.
        let tp_id =
          List.map (fun cons ->
            match SymTab.lookup cons ctab with
            | Some tp_id -> tp_id
            | None -> raise (MyError(sprintf "Constructor %s is not defined" cons, pos))
          ) cons_lst
          |> Set.ofList 
          |> function 
             | s when (Set.count s) = 1 -> Set.minElement s 
             | _ -> raise (MyError ("Types of constructors in case-of do not match", pos))
        // - Check that the constructors that binds values, actually need values and vice versa.
        let (tp_pars, cons_abstp_opt_lst) =
          match SymTab.lookup tp_id ttab with
          | Some (tp_pars, Sum cons_abstp_opt_lst) -> (tp_pars, cons_abstp_opt_lst)
          | Some _ -> failwith (sprintf "TypeId %s for is not a Sum type in Type Table" tp_id)
          | None -> failwith (sprintf "TypeId %s for is not in Type Table" tp_id)
        
        let (const_lst_from_tp, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
        if cases.Length < cons_abstp_opt_lst.Length then
          let missing_cases = Set.difference (Set.ofList cons_lst) (Set.ofList const_lst_from_tp) |> Set.toList
          raise (MyError (sprintf "Missing cases: %s for the sum type %s" (String.concat "," missing_cases) tp_id, pos))
        elif cases.Length > cons_abstp_opt_lst.Length then
          let undefinded_cases = Set.difference (Set.ofList const_lst_from_tp) (Set.ofList cons_lst) |> Set.toList
          raise (MyError (sprintf "The cases: %s are not defined for the sum type %s" (String.concat "," undefinded_cases) tp_id, pos))
        else
          List.iter2 (fun (case_cons, vopt) (cons, abstp_opt) ->
            if case_cons = cons then
              match (vopt, abstp_opt) with
              | (Some _, Some _) // The pattern and type are checked to fit further down when creating the corresponding vtabs.
              | (None, None) -> ()
              | (Some _, None) -> 
                raise (MyError ("Constructor %s takes no value but has pattern", pos))
              | (None, Some _) -> 
                raise (MyError ("Constructor %s takes a value but has no pattern", pos))
            else 
              raise (MyError (sprintf "Costructors have to come in the order they are defined, expected %s but was %s" 
                cons case_cons, pos))
          ) (List.zip cons_lst pat_opt_lst) cons_abstp_opt_lst

        // Check the match_exp
        let (match_tp, match_exp_typed) = checkExp const_tabs vtab match_exp

        // Check that it has the correct type and update types of constructor values.
        let cons_abstp_opt_lst = 
          match match_tp with
          | TypeId (tp_id', abstp_args) when tp_id' = tp_id ->
            let tvtab = SymTab.fromList (List.zip tp_pars abstp_args)
            List.map (fun (cons, abstp_opt) ->
              (cons, Option.map (fun abstp -> substituteTypeVars ttab tvtab abstp |> removeTypeAlias ttab) abstp_opt)
            ) cons_abstp_opt_lst
          | _ -> 
            reportTypeWrongKind "case-of expression" (sprintf "constructors are of %s" tp_id) 
              match_tp pos
        // For all constructors bind the possible type and check their expression evaluate to the same type.
        let (tp_cases, typed_exp_cases) =
          List.map3 (fun cons pat_opt case_exp ->
            let (_, cons_val_tp_opt) = List.find (fun (cons', _) -> cons = cons') cons_abstp_opt_lst
            let vtab' =
              match (pat_opt, cons_val_tp_opt) with
              | (Some pat, Some cons_val_tp) -> bindPatToType pos "case" pat (removeTypeAlias ttab cons_val_tp) vtab
              | (None, None) -> vtab
              | _ -> 
                failwith "Incongruency between constructor possible varname and constructor possible type should have been caught above."
            checkExp const_tabs vtab' case_exp
          ) cons_lst pat_opt_lst case_exp_lst
          |> List.unzip
        let tp_case =
          List.fold2 (fun prior_tp cur_tp cons ->
                        if compareTypes ttab prior_tp cur_tp then cur_tp
                        else reportTypeWrong (sprintf "case for constructor %s" cons) prior_tp cur_tp pos
                     ) tp_cases[0] tp_cases cons_lst
        let cases_typed = List.zip3 cons_lst pat_opt_lst typed_exp_cases
        (tp_case, Case (match_exp_typed, match_tp, cases_typed, pos))
    (* Look up f in function table, get a list of expected types for each
       function argument and an expected type for the return value. Check
       each actual argument.  Ensure that each actual argument type has the
       expected type. *)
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
        let tvtab = makeTypeVarTable ttab f pos var_tps_opt tp_vars
        let (tps_args, args_dec) =
          List.mapi2 (fun i ti ai ->
            let (ti', ai') = checkExp const_tabs vtab ai
            let renamed_ti = substituteTypeVars ttab tvtab ti |> removeTypeAlias ttab 
            if not (compareTypes ttab ti' renamed_ti) then
              reportTypeWrong ("function argument #"+string (i+1)) renamed_ti ti' pos
            else (ti', ai')
          ) expected_arg_types args
          |> List.unzip
        let substitued_result_type =
          substituteTypeVars ttab tvtab result_type
          |> removeTypeAlias ttab 
        let tp_args_opt' = Option.map (List.map (removeTypeAlias ttab)) var_tps_opt
        (substitued_result_type, Apply (f, tp_args_opt', (List.zip args_dec tps_args), pos))
    | Let (pat, exp, _, exp_body, pos) ->
      // Check that none of the variables in the pattern have the same name
      let names_num = extractNamesFromPattern pat |> List.countBy id
      List.iter (fun (name, n) ->
        if n > 1 then
          raise (MyError( "Variable name " + name + " is used multiple times in same let binding.", pos ))
        else ()
      ) names_num
      let (t1, exp_dec) = checkExp const_tabs vtab exp
      let new_vtab = bindPatToType pos "let" pat t1 vtab
      let (t2, exp_body_dec) = (checkExp const_tabs new_vtab exp_body)
      (t2, Let (pat, exp_dec, t1, exp_body_dec, pos))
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
        if not (compareTypes ttab i_type (Base Int)) then
          reportTypeWrong "indexing expression" (Base Int) i_type pos
        let elem_type =
          match a_type with
          | Array t -> t
          | other -> 
            let message = "indexed array expression (" + (ppExp ppUntype 0 a_exp) + ")"
            reportTypeWrongKind message "array" other pos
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
        if not (compareTypes ttab e_type (Base Int)) then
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
            | (_, res, args) -> reportArityWrong "first argument of map" 1 (args,res) pos
        if not (compareTypes ttab elem_type f_arg_type) then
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
              if not (compareTypes ttab a1 a2) then
                reportTypesDifferent "argument types of operation in reduce" a1 a2 pos
              if not (compareTypes ttab res a2) then
                reportTypesDifferent "argument and return type of operation in reduce" a1 res pos
              (f', res)
            | (_, res, args) ->
              reportArityWrong "operation in reduce" 2 (args,res) pos
        if not (compareTypes ttab elem_type f_argres_type) then
          reportTypesDifferent "operation and array-element types in reduce" 
            f_argres_type elem_type pos
        if not (compareTypes ttab e_type f_argres_type) then
          reportTypesDifferent "operation and start-element types in scan" 
            f_argres_type e_type pos
        (f_argres_type, Reduce (f', e_dec, arr_dec, elem_type, pos))

    | Replicate (ne, ae, _, pos) ->
        let (ne_type, ne_dec) = checkExp const_tabs vtab ne
        let (ae_type, ae_dec) = checkExp const_tabs vtab ae
        if compareTypes ttab ne_type (Base Int) then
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
            | (_, res, args) -> reportArityWrong "first argument of map" 1 (args,res) pos
        if compareTypes ttab elem_type f_arg_type then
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
            if not (compareTypes ttab a1 a2) then
              reportTypesDifferent "argument types of operation in scan" a1 a2 pos
            else if not (compareTypes ttab res a1) then
              reportTypesDifferent "argument and return type of operation in scan" a1 res pos
            else (f', res)
          | (_, res, args) -> reportArityWrong "operation in scan" 2 (args,res) pos
        if not (compareTypes ttab elem_type f_argres_type) then
          reportTypesDifferent "operation and array-element types in scan" f_argres_type elem_type pos
        else if not (compareTypes ttab e_type f_argres_type) then
          reportTypesDifferent "operation and start-element types in scan" f_argres_type e_type pos
        else (arr_type, Scan (f', e_dec, arr_dec, elem_type, pos))

and checkFunArg  (const_tabs : ConstantTables)
                 (vtab : VarTable)
                 (pos  : Position)
                 (ff   : UntypedFunArg)
               : (TypedFunArg * AbsType * AbsType list) =
  let (ftab, ttab) = (const_tabs.ftab, const_tabs.ttab)
  match ff with
  | FunName (fname, var_tps_opt) ->
    let (tp_vars, ret_type, arg_types, _) =
        match SymTab.lookup fname ftab with
        | Some tup -> tup
        | None     -> reportUnknownId "parameter function" fname pos
    let tp_args_opt' = Option.map (List.map (removeTypeAlias ttab)) var_tps_opt
    let tvtab = makeTypeVarTable ttab fname pos tp_args_opt' tp_vars
    let arg_types' = List.map (substituteTypeVars ttab tvtab) arg_types |> List.map (removeTypeAlias ttab)
    let ret_type' = substituteTypeVars ttab tvtab ret_type |> removeTypeAlias ttab
    (FunName (fname, tp_args_opt'), ret_type', arg_types')
  | Lambda (rettype, parms, body, funpos) ->
    let lambda = FunDec ("<lambda>", [], rettype, parms, body, funpos)
    let (FunDec (_, _, _, _, body', _)) =
        checkFunWithVtable const_tabs vtab pos lambda
    let parms_tps = List.map (fun (Param (_, ty)) -> untypeToAbsType ty |> removeTypeAlias ttab) parms
    let parms' = List.map2 (fun (Param (pat, _)) tp' -> Param (pat, removeTypeAlias ttab tp')) parms parms_tps
    let rettype' = untypeToAbsType rettype |> removeTypeAlias ttab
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
    let ttab = const_tabs.ttab
    let (FunDec (fname, tp_vars, rettype, parms, body, funpos)) = fdec
    (* Expand vtable by adding the parameters to vtab. *)
    let rec addParam ptable pat ty =
      match (pat, ty) with
      | (Wildcard, _) -> ptable
      | (Variable pname, ty) ->
        match SymTab.lookup pname ptable with
        | Some _ -> reportOther ("Multiple parameters named " + pname) funpos
        | None   -> SymTab.bind pname ty ptable
      | (TuplePat pats, Tuple tys) when (List.length pats) = (List.length tys) ->
        List.fold2 addParam ptable pats tys
      | (TuplePat pats, _) -> reportTypePatternWrong "parameter-pattern" ty pat pos
    let (pats, tys) = List.map (fun (Param (pat, ty)) -> (pat, ty)) parms |> List.unzip 
    let tys' = List.map (fun t -> untypeToAbsType t |> removeTypeAlias ttab) tys
    let parms' = List.map Param (List.zip pats tys')
    let paramtable = List.fold2 addParam (SymTab.empty()) pats tys'
    let vtab' = SymTab.combine paramtable vtab
    let (body_type, body') = checkExp const_tabs vtab' body
    let rettype' = untypeToAbsType rettype |> removeTypeAlias ttab
    if compareTypes const_tabs.ttab body_type rettype'
    then (FunDec (fname, tp_vars, rettype', parms', body', pos))
    else reportTypeWrong "function body" rettype' body_type funpos


(* Convert a funDec into the (fname, ([arg types], result type),
   pos) entries that the function table, ftab, consists of, and
   update the function table with that entry. *)
let updateFunctionTable  (ttab   : TypeTable<AbsType>)
                         (ftab   : FunTable)
                         (fundec : UntypedFunDec)
                       : FunTable =
    let (FunDec (fname, tp_vars, ret_type, args, _, pos)) = fundec
    let arg_types = List.map (fun (Param (_, ty)) -> untypeToAbsType ty |> removeTypeAlias ttab) args
    match SymTab.lookup fname ftab with
    | Some _ -> reportOther ("Duplicate function " + fname) pos
    | None   -> SymTab.bind fname (tp_vars, untypeToAbsType ret_type |> removeTypeAlias ttab, arg_types, pos) ftab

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
    let tp_vars_set = 
      List.fold (fun tp_var_set tp_var ->
        if Set.contains tp_var tp_var_set then
          let error =
            sprintf "Function %s contains the type variable '%s multiple times within <<...>>."   
              fname tp_var
          reportError error funpos
        else Set.add tp_var tp_var_set
      ) Set.empty tp_vars
    // Check that all type variables are used in the type of the function
    let rec collectTypeVars = function
      | Base btp    -> Set.empty
      | Array abstp -> collectTypeVars abstp
      | TypeVar s   -> Set.singleton s
      | TypeId (_, abstps) | Tuple abstps -> 
        List.fold (fun s abstp -> Set.union s (collectTypeVars abstp)) Set.empty abstps
  
    let fun_types_tp_vars_set = 
      let rettype' = untypeToAbsType rettype
      let parms_tps = List.map (fun (Param (_, abstp)) -> untypeToAbsType abstp) parms
      collectTypeVars (Tuple (rettype'::parms_tps))
    
    let unused_tp_vars = Set.difference tp_vars_set fun_types_tp_vars_set
    let undefined_tp_vars = Set.difference fun_types_tp_vars_set tp_vars_set

    if unused_tp_vars <> Set.empty then 
      printWarningPos (sprintf "In function %s the following type variables are not used in the function's type: %s" 
        fname (typeVarsString unused_tp_vars)) funpos
    if undefined_tp_vars <> Set.empty then  
      reportError (sprintf "In function %s the following type variables are used in the function's type but never declared: %s" 
        fname (typeVarsString undefined_tp_vars)) funpos

    // Check that the function is internally consistent.
    checkFunWithVtable const_tabs (SymTab.empty()) funpos fundec

let checkProg (prog : UntypedProg) : TypedProg =
    let (untyped_tdecs, fdecs) = prog
    let tdecs = tdecsUntypedToAbsType untyped_tdecs
    let ttab = buildTtab tdecs 
    let ftab = List.fold (updateFunctionTable ttab) initFunctionTable fdecs
    let const_tabs = {ttab = ttab; ctab = buildCtab tdecs; ftab = ftab}
    let tdecs_without_aliases =
      List.fold (fun tdecs' (tp_name, (tp_pars, tp_in_tpdec)) ->
        match tp_in_tpdec with
        | Alias _ -> tdecs'
        | Sum _ -> (tp_name, (tp_pars, tp_in_tpdec)) :: tdecs'
      ) [] tdecs //TypeName*((TypeParam list)*TypeInTypeDec<'T>)
    let decorated_fdecs = List.map (checkFun const_tabs) fdecs
    match SymTab.lookup "main" ftab with
    | None -> reportOther "No main function defined" (0,0)
    | Some ([], _, [], _) -> (tdecs_without_aliases, decorated_fdecs)  (* all fine! *)
    | Some (tp_vars, _, [], mainpos) -> 
      reportError "main function should not take any type variables." mainpos
    | Some (_, ret_type, args, mainpos) -> 
      reportArityWrong "declaration of main" 0 (args,ret_type) mainpos