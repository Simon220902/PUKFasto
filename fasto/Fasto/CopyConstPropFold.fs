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
  | VarProp   of string

type VarTable = SymTab.SymTab<Propagatee>


let rec copyConstPropFoldExp (vtable : VarTable)
                             (e      : TypedExp) =
    match e with
        (* Copy propagation is handled entirely in the following three
        cases for variables, array indexing, and let-bindings. *)
        | Var (name, pos) ->
            (* TODO project task 3:
                Should probably look in the symbol table to see if
                a binding corresponding to the current variable `name`
                exists and if so, it should replace the current expression
                with the variable or constant to be propagated.
            *)
            match SymTab.lookup name vtable with
              | None -> Var (name, pos)
              | Some (ConstProp value) -> Constant (value, pos)
              | Some (VarProp name') -> Var (name', pos)
        
        | Index (a_e, i_e, t, pos) ->
            let a_e' = copyConstPropFoldExp vtable a_e
            let i_e' = copyConstPropFoldExp vtable i_e
            match (a_e',i_e') with
              | (Constant (ArrayVal (vals, tp), ap), Constant (IntVal i, ip)) -> Constant (vals.[i], pos)
              | _ -> Index (a_e', i_e', t, pos)

        | TupleEntry (e, e_tp, i, pos) ->
            let e' = copyConstPropFoldExp vtable e
            match e' with
              | Constant (TupleVal vals, p) -> Constant (vals.[i], p)
              | _ -> TupleEntry (e', e_tp, i, pos)
        | Let (Variable name, ed, tp, body, pos) ->
            let ed' = copyConstPropFoldExp vtable ed
            match ed' with
                | Var (name', _) ->
                    (* TODO project task 3:
                        Hint: I have discovered a variable-copy statement `let x = a`.
                              I should probably record it in the `vtable` by
                              associating `x` with a variable-propagatee binding,
                              and optimize the `body` of the let.
                    *)
                    let vtable' = SymTab.bind name (VarProp name') vtable
                    Let (Variable name, ed', tp, copyConstPropFoldExp vtable' body, pos)
                | Constant (v, _) ->
                    (* TODO project task 3:
                        Hint: I have discovered a constant-copy statement `let x = 5`.
                              I should probably record it in the `vtable` by
                              associating `x` with a constant-propagatee binding,
                              and optimize the `body` of the let.
                    *)
                    let vtable' = SymTab.bind name (ConstProp v) vtable
                    Let (Variable name, ed', tp, copyConstPropFoldExp vtable' body, pos)
                | Let (Variable name1, ed1, tp1, body1, pos1) ->
                    (* TODO project task 3:
                        Hint: this has the structure
                                `let y = (let x = e1 in e2) in e3`
                        Problem is, in this form, `e2` may simplify
                        to a variable or constant, but I will miss
                        identifying the resulting variable/constant-copy
                        statement on `y`.
                        A potential solution is to optimize directly the
                        restructured, semantically-equivalent expression:
                                `let x = e1 in let y = e2 in e3`
                    *)
                    let new_body = Let (Variable name, body1, tp, body, pos1)
                    let new_let = (Let (Variable name1, ed1, tp1, new_body, pos))
                    let renamed_let = AlphaRenaming.rename (SymTab.empty ()) new_let
                    copyConstPropFoldExp vtable renamed_let

                | _ -> (* Fallthrough - for everything else, do nothing *)
                    let body' = copyConstPropFoldExp vtable body
                    Let (Variable name, ed', tp, body', pos)

        | Let (_, _, _, _, _) -> failwith "Non-variable patterns not yet implemented."

        | Times (e1, e2, pos) ->
            (* TODO project task 3: implement as many safe algebraic
               simplifications as you can think of. You may inspire
               yourself from the case of `Plus`. For example:
                     1 * x = ?
                     x * 0 = ?
            *)
            let e1' = copyConstPropFoldExp vtable e1
            let e2' = copyConstPropFoldExp vtable e2

            match (e1', e2') with
                // As we have no way of knowing whether an expression contains IO these are all we can do?
                // Ie. We can only do x*0 when it is directly a variable (or a constant ofc)
                // because otherwise it might contain IO.
                | (Constant (IntVal a, p1), Constant (IntVal b, p2)) -> Constant (IntVal (a*b), p1)
                | (Constant (IntVal 1, _), _) -> e2'
                | (_, Constant (IntVal 1, _)) -> e1'
                | (Constant (IntVal 0, p), Var (_, _)) -> Constant (IntVal 0, p)
                | (Var (_, _), Constant (IntVal 0, p)) -> Constant (IntVal 0, p)
                | (_, _) -> Times(e1', e2', pos)

        | And (e1, e2, pos) ->
            (* TODO project task 3: see above. You may inspire yourself from
               `Or` below, but that only scratches the surface of what's possible *)
            let e1' = copyConstPropFoldExp vtable e1
            let e2' = copyConstPropFoldExp vtable e2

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
            ArrayLit (List.map (copyConstPropFoldExp vtable) es, t, pos)
        | TupleLit (_, _, _) -> failwith "Tuple literals not yet implemented."
        | Plus (e1, e2, pos) ->
            let e1' = copyConstPropFoldExp vtable e1
            let e2' = copyConstPropFoldExp vtable e2
            match (e1', e2') with
                | (Constant (IntVal x, _), Constant (IntVal y, _)) ->
                    Constant (IntVal (x + y), pos)
                | (Constant (IntVal 0, _), _) -> e2'
                | (_, Constant (IntVal 0, _)) -> e1'
                | _ -> Plus (e1', e2', pos)
        | Minus (e1, e2, pos) ->
            let e1' = copyConstPropFoldExp vtable e1
            let e2' = copyConstPropFoldExp vtable e2
            match (e1', e2') with
                | (Constant (IntVal x, _), Constant (IntVal y, _)) ->
                    Constant (IntVal (x - y), pos)
                | (_, Constant (IntVal 0, _)) -> e1'
                | _ -> Minus (e1', e2', pos)
        | Equal (e1, e2, tp, pos) ->
            let e1' = copyConstPropFoldExp vtable e1
            let e2' = copyConstPropFoldExp vtable e2
            match (e1', e2') with
                | (Constant (IntVal v1, _), Constant (IntVal v2, _)) ->
                    Constant (BoolVal (v1 = v2), pos)
                | _ ->
                    if false (* e1' = e2' *)  (* <- this would be unsafe! (why?) *)
                    then Constant (BoolVal true, pos)
                    else Equal (e1', e2', tp, pos)
        | Less (e1, e2, pos) ->
            let e1' = copyConstPropFoldExp vtable e1
            let e2' = copyConstPropFoldExp vtable e2
            match (e1', e2') with
                | (Constant (IntVal v1, _), Constant (IntVal v2, _)) ->
                    Constant (BoolVal (v1 < v2), pos)
                | _ ->
                    if false (* e1' = e2' *)  (* <- as above *)
                    then Constant (BoolVal false, pos)
                    else Less (e1', e2', pos)
        | If (e1, e2, e3, pos) ->
            let e1' = copyConstPropFoldExp vtable e1
            match e1' with
                | Constant (BoolVal b, _) ->
                    if b
                    then copyConstPropFoldExp vtable e2
                    else copyConstPropFoldExp vtable e3
                | _ ->
                    If (e1',
                        copyConstPropFoldExp vtable e2,
                        copyConstPropFoldExp vtable e3,
                        pos)
        | Apply (fname, es_tps, pos) ->
            let (es, tps) = List.unzip es_tps
            Apply (fname, (List.zip (List.map (copyConstPropFoldExp vtable) es) tps), pos)
        | Iota (en, pos) ->
            Iota (copyConstPropFoldExp vtable en, pos)
        | Length (ea, t, pos) ->
            Length (copyConstPropFoldExp vtable ea, t, pos)
        | Replicate (en, ev, t, pos) ->
            Replicate (copyConstPropFoldExp vtable en,
                       copyConstPropFoldExp vtable ev,
                       t, pos)
        | Map (farg, el, t1, t2, pos) ->
            Map (copyConstPropFoldFunArg vtable farg,
                 copyConstPropFoldExp vtable el,
                 t1, t2, pos)
        | Filter (farg, el, t1, pos) ->
            Filter (copyConstPropFoldFunArg vtable farg,
                    copyConstPropFoldExp vtable el,
                    t1, pos)
        | Reduce (farg, e0, el, t, pos) ->
            Reduce (copyConstPropFoldFunArg vtable farg,
                    copyConstPropFoldExp vtable e0,
                    copyConstPropFoldExp vtable el,
                    t, pos)
        | Scan (farg, e0, el, t, pos) ->
            Scan (copyConstPropFoldFunArg vtable farg,
                  copyConstPropFoldExp vtable e0,
                  copyConstPropFoldExp vtable el,
                  t, pos)
        | Divide (e1, e2, pos) ->
            let e1' = copyConstPropFoldExp vtable e1
            let e2' = copyConstPropFoldExp vtable e2
            match (e1', e2') with
            | (Constant (IntVal x, _), Constant (IntVal y, _)) when y <> 0 ->
                Constant (IntVal (x / y), pos)
            | _ -> Divide (e1', e2', pos)
        | Or (e1, e2, pos) ->
            let e1' = copyConstPropFoldExp vtable e1
            let e2' = copyConstPropFoldExp vtable e2
            match (e1', e2') with
                | (Constant (BoolVal a, _), Constant (BoolVal b, _)) ->
                    Constant (BoolVal (a || b), pos)
                | _ -> Or (e1', e2', pos)
        | Not (e0, pos) ->
            let e0' = copyConstPropFoldExp vtable e0
            match e0' with
                | Constant (BoolVal a, _) -> Constant (BoolVal (not a), pos)
                | _ -> Not (e0', pos)
        | Negate (e0, pos) ->
            let e0' = copyConstPropFoldExp vtable e0
            match e0' with
                | Constant (IntVal x, _) -> Constant (IntVal (-x), pos)
                | _ -> Negate (e0', pos)
        | Read (t, pos) -> Read (t, pos)
        | Write (es_tps, pos) ->
          let (es, tps) = List.unzip es_tps
          let es' = List.map (copyConstPropFoldExp vtable) es
          Write (List.zip es' tps, pos)

and copyConstPropFoldFunArg (vtable : VarTable)
                            (farg   : TypedFunArg) =
    match farg with
        | FunName fname -> FunName fname
        | Lambda (rettype, paramls, body, pos) ->
            (* Remove any bindings with the same names as the parameters. *)
            let param_names = List.collect (fun (Param (pat, _)) -> extractNamesFromPattern pat) paramls
            let vtable'    = SymTab.removeMany param_names vtable
            Lambda (rettype, paramls, copyConstPropFoldExp vtable' body, pos)

let copyConstPropFoldFunDec = function
    | FunDec (fname, rettype, paramls, body, loc) ->
        let param_names = List.collect (fun (Param (pat, _)) -> extractNamesFromPattern pat) paramls
        let parameter_renametab : AlphaRenaming.RenameTab = SymTab.fromList (List.zip param_names param_names)
        let renamed_body = AlphaRenaming.rename parameter_renametab body
        let body' = copyConstPropFoldExp (SymTab.empty ()) renamed_body
        FunDec (fname, rettype, paramls, body', loc)

let optimiseProgram (prog : TypedProg) = 
    List.map copyConstPropFoldFunDec prog
