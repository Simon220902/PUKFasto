(*
Ok so what is the good thing to do?
I think we should check for valid type declarations before type checking.
- This includes the regular checking of types and then also checking for expanding types in Type declaration.

And then we should check for expanding types in function declarations after TypeCheck.
Also I think we should change what we give to other functions.

*)

module TypeDecCheck

open AbSyn
open ExpandingTypesCheck

exception MyError of string

let untypeToAbsType (untp : Untype) : AbsType =
  match untp with
  | Unit -> failwithf "Untype was expected to be Type of AbsType but was Unit. This should not be possible after parsing."
  | Type abstp -> abstp

let tdecsUntypedToAbsType (untype_tdecs : TypeDec<Untype> list) : TypeDec<AbsType> list = 
  List.map (fun (tpid, (tp_pars, tp_in_tp_dec)) ->
                            match tp_in_tp_dec with
                            | Alias untp -> (tpid, (tp_pars, Alias (untypeToAbsType untp)))
                            | Sum (cons_abstp_opt_lst) -> 
                              let tp_in_tp_dec = cons_abstp_opt_lst
                                                 |> List.map (fun (cn, atp_opt) -> (cn, Option.map (fun untp -> untypeToAbsType untp) atp_opt))
                                                 |> Sum
                              (tpid, (tp_pars, tp_in_tp_dec))
                        ) untype_tdecs

let buildTtab' checkValidUseOfTypeParms (tdecs : TypeDec<GType<'V>> list) : TypeTable<GType<'V>> =
  let extractTypeVars tpdec : Set<'V> =
    let rec extractTypeVarsHelper abstp : Set<'V> = 
      match abstp with
      | Base _ -> Set.empty
      | Array abstp' -> extractTypeVarsHelper abstp'
      | Tuple abstps
      | TypeId (_, abstps) -> List.fold (Set.union) Set.empty (List.map extractTypeVarsHelper abstps)
      | TypeVar n -> Set.singleton n
    match tpdec with
    | (_, (_, Alias abstp)) -> extractTypeVarsHelper abstp        
    | (_, (_, Sum cons_abstp_opt_lst)) ->
      let (_, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
      let abstps = List.filter (Option.isSome) abstp_opt_lst |> List.map (Option.get)
      List.fold (Set.union) Set.empty (List.map extractTypeVarsHelper abstps)
  
  // Check that no names of tdecs are the same.
  List.fold (fun s (tp_name, _) ->
    if not (Set.contains tp_name s) then Set.add tp_name s
    else raise (MyError (sprintf "Type %s has multiple declarations." tp_name))
  ) (Set.empty) tdecs
  |> ignore
  // Check sum-types first
  // Put the Sum-types into the type table. (These can refer to whatever they want (as long as it exists))
  // Go through each TypeDec. If it is a Alias then check that it only refers to types already in the ttable. Add it if so.
  let (sum_type_tdecs, aliases_tdecs) =
    List.foldBack (fun tdec (sum_types, aliases) ->
      match tdec with
      | (_, (_, Sum _)) -> (tdec::sum_types, aliases)
      | (_, (_, Alias _)) -> (sum_types, tdec::aliases)
    ) tdecs ([], [])
  
  // Check that sum type declarations make sense.
  let sum_type_ttab =
    List.fold (fun ttab sum_type_tdec ->
      match sum_type_tdec with
      | (tp_name, (tp_pars, Sum cons_abstp_opt_lst)) ->
        let used_tp_vars_set = extractTypeVars sum_type_tdec
        let tp_parm_set = Set.ofList tp_pars
        checkValidUseOfTypeParms tp_name used_tp_vars_set tp_parm_set
        SymTab.bind tp_name (tp_pars, Sum cons_abstp_opt_lst) ttab
      | (_, (_, Alias _)) -> failwith "Should have been filtered out above."
    ) (SymTab.empty ()) sum_type_tdecs
  // Go through Aliases in order and check that they make sense and only refer to things already defined.
  let rec checkTypeIdsInType (ttab :TypeTable<'T>) tp_name abstp =
    match abstp with
    | TypeId (tp_id, tp_args) ->
      match SymTab.lookup tp_id ttab with
      | Some (tp_pars, _) ->
        if tp_args.Length <> tp_pars.Length then raise (MyError((sprintf "Type %s expects %i type arguments but got %i in Type Declaration for %s." tp_id tp_pars.Length tp_args.Length tp_name)))
        else ()
      | None -> raise (MyError((sprintf "Type %s is not defined in Type Declaration for %s." tp_id tp_name)))
    | Base _ | TypeVar _ -> ()
    | Array atp -> checkTypeIdsInType ttab tp_name atp
    | Tuple tps -> List.iter (checkTypeIdsInType ttab tp_name) tps
  let full_ttab = // Check type aliases (no recursive aliases)...
    List.fold (fun ttab alias_tdec ->
      match alias_tdec with
      | (tp_name, (tp_pars, Alias abstp)) ->
        let used_tp_vars_set = extractTypeVars alias_tdec
        let tp_parm_set = Set.ofList tp_pars
        checkValidUseOfTypeParms tp_name used_tp_vars_set tp_parm_set
        checkTypeIdsInType ttab tp_name abstp
        SymTab.bind tp_name (tp_pars, Alias abstp) ttab
      | (_, (_, Sum _)) -> failwith "Should have been filtered out above."
    ) sum_type_ttab aliases_tdecs
  // Check that all types use TypeIds correctly.
  List.iter (fun (tp_name, (_, tp_in_tpdec)) ->
    match tp_in_tpdec with
    | Sum cons_abstp_opt_lst ->
      List.iter (fun (cons, abstp_opt) -> 
        match abstp_opt with 
        | Some abstp -> checkTypeIdsInType full_ttab tp_name abstp 
        | _ -> ()
      ) cons_abstp_opt_lst
    | Alias abstp -> failwith "Should have been filtered out above."
  ) sum_type_tdecs
  full_ttab


let checkValidUseOfTypeParmsAbsType tp_name used_tp_vars_set tp_parm_set =
  if not (Set.isSubset used_tp_vars_set tp_parm_set) then
    raise (MyError ((sprintf "Type declaration for %s uses Type Variables that are not given as parameters: %s" tp_name (String.concat ", " (List.map (fun n -> "'"+n) (Set.toList (used_tp_vars_set - tp_parm_set)))))))
  if not (Set.isSubset tp_parm_set used_tp_vars_set) then
    printWarning (sprintf "Type declaration for %s has unused Type Parameters: %s" tp_name (String.concat ", " (List.map (fun n -> "'"+n) (Set.toList (tp_parm_set - used_tp_vars_set)))))

// let checkValidUseOfTypeParmsType tp_name used_tp_vars_set tp_parm_set = ()

let buildTtab (tdecs : TypeDec<AbsType> list) : TypeTable<AbsType> =
  buildTtab' checkValidUseOfTypeParmsAbsType tdecs
// let buildTtabType (tdecs : TypeDec<Type> list) : TypeTable<Type> =
//   buildTtab' checkValidUseOfTypeParmsType tdecs

let buildCtab (tdecs : TypeDec<GType<'V>> list) : ConsTable =
  let cons_tpid_ls = 
    List.map (fun (tpid, (tp_pars, tp_in_tpdec)) ->
      match tp_in_tpdec with
      | Sum (cons_tps_opt_lst) ->
        List.map (fun (cons, _) -> (cons, tpid)) cons_tps_opt_lst
      | _ -> []
    ) tdecs
                      |> List.concat
  List.iter (fun (cons, num) ->
    if num > 1 then raise (MyError(sprintf "Constructor %s was used multiple times" cons))
    else ()
  ) (List.countBy fst cons_tpid_ls)
  |> ignore
  SymTab.fromList cons_tpid_ls

let checkTypeDecs (untyped_tdecs : TypeDec<Untype> list) : TypeTable<AbsType> * ConsTable =
  let tdecs = TypeDecCheck.tdecsUntypedToAbsType untyped_tdecs
  try
    let ttab = buildTtab tdecs
    let ctab = buildCtab tdecs
    expandingTypesCheckTypeDecs tdecs |> ignore
    (ttab, ctab)
  with | ExpandingTypeError(name) -> raise (MyError("Expanding types detected in the type declaration for %s.", name))
