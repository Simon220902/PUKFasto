module AlphaRenaming
(*
    This module does alpha renaming on an expression.
    This is "aggressive" i.e. if a name has already occured we give it a new one.
*)

open AbSyn

type RenameTab = SymTab.SymTab<string>

(* newName returns a new (unique) name if name already exists in vtable *)
let newName (name : string) (vtab : RenameTab) =
  let rec newNameHelper (name : string) (vtab : RenameTab) =
    match SymTab.lookup name vtab with
      | Some _ -> newNameHelper (name + "_") vtab // I use "_" instead of "'" as "'" is not accepted by the lexer
      | None -> name
  newNameHelper name vtab


let rec rename (renametab : RenameTab)  (e : MonomorphizedExp) : MonomorphizedExp =
  let rename_simple (e : MonomorphizedExp) : MonomorphizedExp = rename renametab e
  match e with
    | Constant _ | StringLit _ | Read _ -> e
    | ArrayLit (es, t, pos) -> ArrayLit ((List.map rename_simple es), t, pos)
    | TupleLit (es, t, pos) -> TupleLit ((List.map rename_simple es), t, pos)
    | SumLit (_, _, _, _) -> failwith "Sum types not yet implemented in AlphaRenaming."
    | Var (name, p) ->
      match (SymTab.lookup name renametab) with
        | Some name' -> Var (name', p)
        | None -> Var (name, p)
    | Not    (e, p) -> Not ((rename_simple e), p)
    | Negate (e, p) -> Negate ((rename_simple e), p)
    | Iota   (e, p) -> Iota ((rename_simple e), p)
    | Length (e, t, p) -> Length ((rename_simple e), t, p)
    | Write  (es_tps, p) ->
      let (es, tps) = List.unzip es_tps
      Write ((List.zip (List.map rename_simple es) tps), p)
    | Plus   (e1, e2, p) -> Plus ((rename_simple e1), (rename_simple e2), p)
    | Minus  (e1, e2, p) -> Minus ((rename_simple e1), (rename_simple e2), p)
    | Equal  (e1, e2, t, p) -> Equal ((rename_simple e1), (rename_simple e2), t, p)
    | Less   (e1, e2, p) -> Less ((rename_simple e1), (rename_simple e2), p)
    | Times  (e1, e2, p) -> Times ((rename_simple e1), (rename_simple e2), p)
    | Divide (e1, e2, p) -> Divide ((rename_simple e1), (rename_simple e2), p)
    | And    (e1, e2, p) -> And ((rename_simple e1), (rename_simple e2), p)
    | Or     (e1, e2, p) -> Or ((rename_simple e1), (rename_simple e2), p)
    | If (cond, e1, e2, p) -> If ((rename_simple cond), (rename_simple e1), (rename_simple e2), p)
    | Case _ -> failwith "Case of expressions not yet implemented"
    | Apply (func, None, es_tps, p) ->
      let (es, tps) = List.unzip es_tps
      Apply (func, None, (List.zip (List.map rename_simple es) tps), p)
    | Apply _ -> failwith "After monomorphization we do not expect any Type Arguments to apply."
    | Index (a_e, i_e, t, p) ->
      Index ((rename_simple a_e), (rename_simple i_e), t, p)
    | TupleEntry (e, t, i, p) -> TupleEntry ((rename_simple e), t, i, p)
    | Replicate (e1, e2, t, p) -> Replicate ((rename_simple e1), (rename_simple e2), t, p)
    | Map (fun_arg, e, t1, t2, p) ->
      let fun_arg' = renameFunArg renametab fun_arg
      Map (fun_arg', (rename_simple e), t1, t2, p)
    | Filter (fun_arg, e, t, p) ->
      let fun_arg' = renameFunArg renametab fun_arg
      Filter (fun_arg', (rename_simple e), t, p)
    | Reduce (fun_arg, e1, e2, t, p) ->
      let fun_arg' = renameFunArg renametab fun_arg
      Reduce (fun_arg', (rename_simple e1), (rename_simple e2), t, p)
    | Scan (fun_arg, e1, e2, t, p) ->
      let fun_arg' = renameFunArg renametab fun_arg
      Scan (fun_arg', (rename_simple e1), (rename_simple e2), t, p)
    | Let (pat, e, tp, body, p) ->
      let e' = rename renametab e

      let rec renamePat renametab pat : (RenameTab*Pat)=
        match pat with
          | Wildcard ->
            (renametab, pat)
          | Variable name ->
            match SymTab.lookup name renametab with
              | Some _ ->
                let new_name = newName name renametab
                let renametab' = (SymTab.bind name new_name renametab) |> // We add name->new_name
                                  (if name = new_name then id            // and new_name->new_name (if name and new_name are different) to the renametab
                                  else (SymTab.bind new_name new_name))
                (renametab', Variable new_name) 
              | None -> ((SymTab.bind name name renametab), Variable name)
          | TuplePat pats ->
            let (renametab', pats') = List.fold (fun (renametab, pats) pat ->
                                                  let (renametab', pat') = renamePat renametab pat
                                                  (renametab', pats@[pat'])) (renametab, []) pats
            (renametab', TuplePat pats')
      
      let (renametab', pat') = renamePat renametab pat
      let body' = rename renametab' body
      Let (pat', e', tp, body', p)

and renameFunArg (renametab : RenameTab) (fun_arg : MonomorphizedFunArg) : MonomorphizedFunArg =
  match fun_arg with
    | FunName (s, None) -> FunName (s, None)
    | FunName _ -> failwith "After monomorphization we expect no type arguments when calling functions."
    | Lambda (t, parms, e, p) ->
      let renameParameters parms renametab =
        let rec renamePattern renametab pat =
          match pat with
            | Wildcard -> (pat, renametab)
            | Variable name -> 
              match SymTab.lookup name renametab with
                | Some _ ->
                  let new_name = newName name renametab
                  let renametab' = SymTab.bind name new_name renametab
                  (Variable new_name, renametab')
                | None -> (Variable name, renametab)
            | TuplePat pats ->
              let renamePats (new_pats, renametab) pat =
                let (pat', renametab') = renamePattern renametab pat
                (new_pats@[pat'], renametab')

              let (pats', renametab') = List.fold renamePats ([], renametab) pats
              (TuplePat pats', renametab')
        
        List.fold (fun (new_params, renametab) (Param (pat, ty)) ->
                    let (pat', renametab') = renamePattern renametab pat
                    (new_params@[Param (pat', ty)], renametab')
                  ) ([], renametab) parms
      
      let (new_p_list, renametab') = renameParameters parms renametab
      
      let e' = rename renametab' e
      Lambda (t, new_p_list, e', p)