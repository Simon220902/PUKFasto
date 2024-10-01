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


let rec rename (renametab : RenameTab)  (e : TypedExp) : TypedExp =
  let rename_simple (e : TypedExp) : TypedExp = rename renametab e
  match e with
    | Constant _ | StringLit _ | Read _ -> e
    | ArrayLit ([], _, _) -> e
    | ArrayLit ((e::rst), t, pos) ->  match (rename_simple (ArrayLit (rst, t, pos))) with
                                      | ArrayLit (newRst, t, pos) -> ArrayLit (((rename_simple e)::newRst), t, pos)
                                      | _ -> failwith "AlphaRenaming: ArrayLit: unexpected result from rename_simple"
    | TupleLit (_, _, _) -> failwith "Tuple literals not yet implemented."
    | Var (name, p) ->
      match (SymTab.lookup name renametab) with
        | Some name' -> Var (name', p)
        | None -> Var (name, p)
    | Not    (e, p) -> Not ((rename_simple e), p)
    | Negate (e, p) -> Negate ((rename_simple e), p)
    | Iota   (e, p) -> Iota ((rename_simple e), p)
    | Length (e, t, p) -> Length ((rename_simple e), t, p)
    | Write  (e, t, p) -> Write ((rename_simple e), t, p)
    | Plus   (e1, e2, p) -> Plus ((rename_simple e1), (rename_simple e2), p)
    | Minus  (e1, e2, p) -> Minus ((rename_simple e1), (rename_simple e2), p)
    | Equal  (e1, e2, p) -> Equal ((rename_simple e1), (rename_simple e2), p)
    | Less   (e1, e2, p) -> Less ((rename_simple e1), (rename_simple e2), p)
    | Times  (e1, e2, p) -> Times ((rename_simple e1), (rename_simple e2), p)
    | Divide (e1, e2, p) -> Divide ((rename_simple e1), (rename_simple e2), p)
    | And    (e1, e2, p) -> And ((rename_simple e1), (rename_simple e2), p)
    | Or     (e1, e2, p) -> Or ((rename_simple e1), (rename_simple e2), p)
    | If (cond, e1, e2, p) -> If ((rename_simple cond), (rename_simple e1), (rename_simple e2), p)
    | Apply (func, elist_tps, p) ->
      let (elist, tps) = List.unzip elist_tps
      Apply (func, (List.zip (List.map rename_simple elist) tps), p)
    | Index (name, e, t, p) ->
      let (name', renametab') = match (SymTab.lookup name renametab) with
                                  | Some name' -> (name', renametab)
                                  | None -> (name, (SymTab.bind name name renametab))
      Index (name', (rename_simple e), t, p)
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
    | Let (Variable name, e, tp, body, p) ->
      let e' = rename renametab e
      let (new_name, renametab') = match SymTab.lookup name renametab with
                                    | Some _ ->
                                      let new_name = newName name renametab
                                      let renametab' = (SymTab.bind name new_name renametab) |> // We add name->new_name
                                                       (if name = new_name then id
                                        // and new_name->new_name (if name and new_name are different) to the renametab
                                                        else (SymTab.bind new_name new_name))
                                      (new_name, renametab') 
                                    | None -> (name, (SymTab.bind name name renametab))
      let body' = rename renametab' body
      Let (Variable new_name, e', tp, body', p)
    | Let (_, _, _, _, _) -> failwith "Non-variable patterns not yet implemented."

and renameFunArg (renametab : RenameTab) (fun_arg : FunArg<Type>) : FunArg<Type> =
  match fun_arg with
    | FunName s -> FunName s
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