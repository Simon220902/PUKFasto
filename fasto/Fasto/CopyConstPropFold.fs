module CopyConstPropFold


(*
    (* An optimisation takes a program and returns a new program. *)
    val optimiseProgram : Fasto.KnownTypes.Prog -> Fasto.KnownTypes.Prog
*)

open AbSyn

(* A propagatee is something that we can propagate - either a variable
   name or a constant value. *)
type Propagatee =
    ConstProp of Value
  | VarProp   of VarName * ((int*Type) list) // VarProp has a list of possible tuple entries (an entry consists of an index and the type of the tuple being indexed into)
  | TupleProp of Propagatee list * Type // A tuple of any of the above propagatable types
  | SumProp   of ConsName * (Propagatee option) * ((Type list) option)

type VarTable = SymTab.SymTab<Propagatee>
type ConstantTables = { ctab : ConsTable ; ttab : TypeTable<AbsType>}

// COPIED FROM TypeChecker:
let rec substituteTypeVars tvtab abstp =
  match abstp with
  | Base btp -> Base btp
  | Array abstp -> Array (substituteTypeVars tvtab abstp)
  | Tuple asbtps -> Tuple (List.map (substituteTypeVars tvtab) asbtps)
  | TypeVar s ->
    match SymTab.lookup s tvtab with
    | Some abstp -> abstp
    | None -> failwith "Type variable not bound to type. Should have been caught by type checker."
  | TypeId (tp_id, tp_args) ->
    TypeId (tp_id, List.map (substituteTypeVars tvtab) tp_args)

let rec isPropagatable bool e : bool = 
    match e with
    | TupleLit (es, tp, pos) -> List.fold isPropagatable bool es
    | SumLit (_, _, Some e', _) -> isPropagatable bool e'
    | Var _ | Constant _ | SumLit _ -> bool
    | _ -> false

let rec copyConstPropFoldExp (const_tabs : ConstantTables)
                             (vtable : VarTable)
                             (e      : MonomorphizedExp) =
    let copyConstPropFoldExp' = copyConstPropFoldExp const_tabs
    match e with
    (* Copy propagation is handled entirely in the following three
    cases for variables, array indexing, and let-bindings. *)
    | Var (name, pos) ->
        let rec propToExp prop =
            match prop with
            | ConstProp value -> Constant (value, pos)
            | VarProp (name', tuple_entries) ->
              match tuple_entries with
              | [] -> Var (name', pos)
              | _ -> List.fold (fun exp (i, t_tp) -> TupleEntry(exp, t_tp, i, pos)) (Var (name', pos)) tuple_entries
            | TupleProp (props, tp) -> TupleLit((List.map propToExp props), tp, pos)
            | SumProp (cons, prop_opt, tp_args_opt) -> SumLit (cons, tp_args_opt, Option.map propToExp prop_opt, pos)
        match SymTab.lookup name vtable with
        | None -> Var (name, pos)
        | Some prop -> propToExp prop
    
    | Index (a_e, i_e, t, pos) ->
        let a_e' = copyConstPropFoldExp' vtable a_e
        let i_e' = copyConstPropFoldExp' vtable i_e
        match (a_e',i_e') with
        | (Constant (ArrayVal (vals, tp), ap), Constant (IntVal i, ip)) -> Constant (vals.[i], pos)
        | _ -> Index (a_e', i_e', t, pos)

    | TupleEntry (e, e_tp, i, pos) ->
        let e' = copyConstPropFoldExp' vtable e
        match e' with
        | TupleLit (es, tp, pos) when isPropagatable true e' -> es.[i]
        | _ -> TupleEntry (e', e_tp, i, pos)

    | Let (pat, ed, tp, body, pos) ->
        let rec propPat vtable tp pat ed' : VarTable =
            let rec propExp exp : (Propagatee option) =
                match exp with
                | Var (n, pos) ->
                    Some (VarProp (n, []))
                | Constant (v, pos) ->
                    Some (ConstProp v)
                | TupleEntry (exp, tp, i, pos) ->
                    match propExp exp with
                      | Some (VarProp (n, entries)) ->  Some (VarProp (n, (entries@[(i, tp)])))
                      | _ -> None
                | TupleLit (es, tp, pos) ->
                    let props_opt = List.map propExp es
                                    |> List.fold (Option.map2 (fun props prop -> props@[prop])) (Some [])
                    Option.map (fun props -> TupleProp (props, tp)) props_opt
                | SumLit (cons, tp_args_opt, e_opt, pos) ->  
                    match e_opt with
                    | Some e ->
                        match propExp e with
                        | Some prop -> Some (SumProp (cons, Some prop, tp_args_opt))
                        | None -> None
                    | None ->  Some (SumProp (cons, None, tp_args_opt))
                | _ -> None
            
            let getTpsFromTuple tp =
                match tp with
                | Tuple tps -> tps
                | _ -> failwith (sprintf "Type was expected to be tuple type but was %s" (ppType tp))
            
            match (pat, ed') with
            | (Variable name, ed') -> 
                match propExp ed' with
                | Some prop -> SymTab.bind name prop vtable
                | None -> vtable
            | (TuplePat (pats), Var _)
            | (TuplePat (pats), TupleLit _)
            | (TuplePat (pats), Constant (TupleVal _, _)) ->
                let tps = getTpsFromTuple tp
                let entries =
                    match ed' with
                    | Var (name', pos) -> List.mapi (fun i _ -> TupleEntry (Var (name', pos), tp, i, pos)) pats
                    | TupleLit (es, _, _) -> es
                    | Constant (TupleVal vals, pos) -> List.map (fun v -> Constant (v, pos)) vals
                    | _ -> failwith (sprintf "Exp was expected to be Var, TupleLit or Constant of TupleVal but was %s" (ppExp ppType 0 ed'))
                List.fold (fun vtable (tp, pat, ed') -> propPat vtable tp pat ed') vtable (List.zip3 tps pats entries)
            | (_, _) -> vtable

        let ed' = copyConstPropFoldExp' vtable ed
        match ed' with
        | Let (pat1, ed1, tp1, body1, pos1) ->
            let new_body = Let (pat, body1, tp, body, pos1)
            let new_let = (Let (pat1, ed1, tp1, new_body, pos))
            let renamed_let = AlphaRenaming.rename (SymTab.empty ()) new_let
            copyConstPropFoldExp' vtable renamed_let
        | _ ->
            let vtable' = propPat vtable tp pat ed'
            Let (pat, ed', tp, copyConstPropFoldExp' vtable' body, pos)


    | Times (e1, e2, pos) ->
        let e1' = copyConstPropFoldExp' vtable e1
        let e2' = copyConstPropFoldExp' vtable e2

        match (e1', e2') with
        | (Constant (IntVal a, p1), Constant (IntVal b, p2)) -> Constant (IntVal (a*b), p1)
        | (Constant (IntVal 1, _), _) -> e2'
        | (_, Constant (IntVal 1, _)) -> e1'
        | (Constant (IntVal 0, p), Var (_, _)) -> Constant (IntVal 0, p)
        | (Var (_, _), Constant (IntVal 0, p)) -> Constant (IntVal 0, p)
        | (_, _) -> Times(e1', e2', pos)

    | And (e1, e2, pos) ->
        let e1' = copyConstPropFoldExp' vtable e1
        let e2' = copyConstPropFoldExp' vtable e2

        match (e1', e2') with
        | (Constant (BoolVal true, p1), Constant (BoolVal true, p2)) -> Constant (BoolVal true, p1)
        | (Constant (BoolVal false, p), Constant _)
        | (Constant (BoolVal false, p), Var _)
        | (Constant _, Constant (BoolVal false, p))
        | (Var _, Constant (BoolVal false, p)) -> Constant (BoolVal false, p)
        | (_, Constant (BoolVal true, p)) -> e1'
        | (Constant (BoolVal true, p), _) -> e2'
        | _ -> And (e1', e2', pos)

    | Constant (x,pos) -> Constant (x,pos)
    | StringLit (x,pos) -> StringLit (x,pos)
    | ArrayLit (es, t, pos) ->
        ArrayLit (List.map (copyConstPropFoldExp' vtable) es, t, pos)
    | TupleLit (es, t, pos) ->
        TupleLit (List.map (copyConstPropFoldExp' vtable) es, t, pos)
    | SumLit (cons, tp_args_opt, e_opt, pos) ->
        // Just do this instead:
        let e_opt' = Option.map (copyConstPropFoldExp' vtable) e_opt
        SumLit (cons, tp_args_opt, e_opt', pos)
        // let tpid =
        //     match SymTab.lookup cons const_tabs.ctab with
        //     | Some tpid -> tpid
        //     | None -> failwithf "Constructor %s was not in type decs" cons
        // let tp =  TypeId (tpid, (Option.defaultValue [] tp_args_opt))
        // let e_opt' = Option.map (copyConstPropFoldExp' vtable) e_opt
        // match  e_opt' with
        // | Some (Constant (v, p)) ->
        //     Constant (SumVal (cons, Some v, tp), pos)
        // | None -> Constant (SumVal (cons, None, tp), pos)
        // | _ -> SumLit (cons, tp_args_opt, e_opt', pos)
    | Plus (e1, e2, pos) ->
        let e1' = copyConstPropFoldExp' vtable e1
        let e2' = copyConstPropFoldExp' vtable e2
        match (e1', e2') with
        | (Constant (IntVal x, _), Constant (IntVal y, _)) ->
            Constant (IntVal (x + y), pos)
        | (Constant (IntVal 0, _), _) -> e2'
        | (_, Constant (IntVal 0, _)) -> e1'
        | _ -> Plus (e1', e2', pos)
    | Minus (e1, e2, pos) ->
        let e1' = copyConstPropFoldExp' vtable e1
        let e2' = copyConstPropFoldExp' vtable e2
        match (e1', e2') with
        | (Constant (IntVal x, _), Constant (IntVal y, _)) ->
            Constant (IntVal (x - y), pos)
        | (_, Constant (IntVal 0, _)) -> e1'
        | _ -> Minus (e1', e2', pos)
    | Equal (e1, e2, tp, pos) ->
        let e1' = copyConstPropFoldExp' vtable e1
        let e2' = copyConstPropFoldExp' vtable e2
        match (e1', e2') with
        | (Constant (IntVal v1, _), Constant (IntVal v2, _)) ->
            Constant (BoolVal (v1 = v2), pos)
        | _ ->
            if false (* e1' = e2' *)  (* <- this would be unsafe! (why?) *)
            then Constant (BoolVal true, pos)
            else Equal (e1', e2', tp, pos)
    | Less (e1, e2, pos) ->
        let e1' = copyConstPropFoldExp' vtable e1
        let e2' = copyConstPropFoldExp' vtable e2
        match (e1', e2') with
        | (Constant (IntVal v1, _), Constant (IntVal v2, _)) ->
            Constant (BoolVal (v1 < v2), pos)
        | _ ->
            if false (* e1' = e2' *)  (* <- as above *)
            then Constant (BoolVal false, pos)
            else Less (e1', e2', pos)
    | If (e1, e2, e3, pos) ->
        let e1' = copyConstPropFoldExp' vtable e1
        match e1' with
        | Constant (BoolVal b, _) ->
            if b
            then copyConstPropFoldExp' vtable e2
            else copyConstPropFoldExp' vtable e3
        | _ ->
            If (e1',
                copyConstPropFoldExp' vtable e2,
                copyConstPropFoldExp' vtable e3,
                pos)
    | Case (e, t, cons_patopt_exp_lst, pos) ->
        let e' = copyConstPropFoldExp' vtable e
        match e' with
        | SumLit (cons, tp_args_opt, sat_data_e, pos) ->
            let (_, pat_opt, case_e) = List.find (fun (cons', _, _) -> cons' = cons) cons_patopt_exp_lst
            let sat_data_tp_opt =
                let tpid =
                    match SymTab.lookup cons const_tabs.ctab with
                    | Some tpid -> tpid
                    | None -> failwithf "Constructor %s was not in constructor table" cons
                
                match SymTab.lookup tpid const_tabs.ttab with
                | Some (tppars, Sum cons_tp_opt_lst) ->
                    let tvtab = SymTab.fromList (List.zip tppars (Option.defaultValue [] tp_args_opt))
                    let (_, sat_data_abstp_opt) = List.find (fun (cons', _) -> cons' = cons) cons_tp_opt_lst
                    Option.map (substituteTypeVars tvtab) sat_data_abstp_opt
                | _ -> failwithf "TypeId %s was not Sum type in type table" tpid
            let final_e = 
                match pat_opt with
                | Some pat -> Let (pat, Option.get sat_data_e, Option.get sat_data_tp_opt, case_e, pos)
                | None -> case_e
            copyConstPropFoldExp' vtable final_e
        | _ ->
            Case (copyConstPropFoldExp' vtable e, 
                t,
                List.map (fun (cons, patopt, e) -> (cons, patopt, copyConstPropFoldExp' vtable e)) cons_patopt_exp_lst,
                pos)
    | Apply (fname, None, es_tps, pos) ->
        let (es, tps) = List.unzip es_tps
        Apply (fname, None, (List.zip (List.map (copyConstPropFoldExp' vtable) es) tps), pos)
    | Apply _ -> failwith "After monomorphization we do not expect any Type Arguments to apply."
    | Iota (en, pos) ->
        Iota (copyConstPropFoldExp' vtable en, pos)
    | Length (ea, t, pos) ->
        Length (copyConstPropFoldExp' vtable ea, t, pos)
    | Replicate (en, ev, t, pos) ->
        Replicate (copyConstPropFoldExp' vtable en,
                    copyConstPropFoldExp' vtable ev,
                    t, pos)
    | Map (farg, el, t1, t2, pos) ->
        Map (copyConstPropFoldFunArg const_tabs vtable farg,
                copyConstPropFoldExp' vtable el,
                t1, t2, pos)
    | Filter (farg, el, t1, pos) ->
        Filter (copyConstPropFoldFunArg const_tabs vtable farg,
                copyConstPropFoldExp' vtable el,
                t1, pos)
    | Reduce (farg, e0, el, t, pos) ->
        Reduce (copyConstPropFoldFunArg const_tabs vtable farg,
                copyConstPropFoldExp' vtable e0,
                copyConstPropFoldExp' vtable el,
                t, pos)
    | Scan (farg, e0, el, t, pos) ->
        Scan (copyConstPropFoldFunArg const_tabs vtable farg,
                copyConstPropFoldExp' vtable e0,
                copyConstPropFoldExp' vtable el,
                t, pos)
    | Divide (e1, e2, pos) ->
        let e1' = copyConstPropFoldExp' vtable e1
        let e2' = copyConstPropFoldExp' vtable e2
        match (e1', e2') with
        | (Constant (IntVal x, _), Constant (IntVal y, _)) when y <> 0 ->
            Constant (IntVal (x / y), pos)
        | (_, Constant (IntVal y, _)) when y = 0 ->
            printWarningPos "Static Division by zero after Constant Propagation" pos
            Divide (e1', e2', pos)
        | _ -> Divide (e1', e2', pos)
    | Or (e1, e2, pos) ->
        let e1' = copyConstPropFoldExp' vtable e1
        let e2' = copyConstPropFoldExp' vtable e2
        match (e1', e2') with
        | (Constant (BoolVal a, _), Constant (BoolVal b, _)) ->
            Constant (BoolVal (a || b), pos)
        | _ -> Or (e1', e2', pos)
    | Not (e0, pos) ->
        let e0' = copyConstPropFoldExp' vtable e0
        match e0' with
        | Constant (BoolVal a, _) -> Constant (BoolVal (not a), pos)
        | _ -> Not (e0', pos)
    | Negate (e0, pos) ->
        let e0' = copyConstPropFoldExp' vtable e0
        match e0' with
        | Constant (IntVal x, _) -> Constant (IntVal (-x), pos)
        | _ -> Negate (e0', pos)
    | Read (t, pos) -> Read (t, pos)
    | Write (es_tps, pos) ->
        let (es, tps) = List.unzip es_tps
        let es' = List.map (copyConstPropFoldExp' vtable) es
        Write (List.zip es' tps, pos)

and copyConstPropFoldFunArg (const_tabs : ConstantTables)
                            (vtable : VarTable)
                            (farg   : MonomorphizedFunArg) =
    match farg with
    | FunName (fname, None) -> FunName (fname, None)
    | FunName _ -> failwith "After monomorphization we expect no type arguments when calling functions."
    | Lambda (rettype, paramls, body, pos) ->
        (* Remove any bindings with the same names as the parameters. *)
        let param_names = List.collect (fun (Param (pat, _)) -> extractNamesFromPattern pat) paramls
        let vtable'    = SymTab.removeMany param_names vtable
        Lambda (rettype, paramls, copyConstPropFoldExp const_tabs vtable' body, pos)

let copyConstPropFoldFunDec const_tabs = function
    | FunDec (fname, [], rettype, paramls, body, loc) ->
        let param_names = List.collect (fun (Param (pat, _)) -> extractNamesFromPattern pat) paramls
        let parameter_renametab : AlphaRenaming.RenameTab = SymTab.fromList (List.zip param_names param_names)
        let renamed_body = AlphaRenaming.rename parameter_renametab body
        let body' = copyConstPropFoldExp const_tabs (SymTab.empty ()) renamed_body
        FunDec (fname, [], rettype, paramls, body', loc)
    | FunDec _ -> failwith "FunDec for typevars not yet implemented."

let optimiseProgram (prog : MonomorphizedProg) = 
    let (tdecs, fdecs) = prog
    let ttab = buildTtab tdecs
    let ctab = buildCtab tdecs
    let const_tabs = { ctab = ctab ; ttab = ttab}
    (tdecs, List.map (copyConstPropFoldFunDec const_tabs) fdecs)
