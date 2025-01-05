module TypeDecCheck

open AbSyn
open ExpandingTypesCheck

exception MyError of string

let validateTypeDecs (tdecs : TypeDec<AbsType> list) : unit =
  let rec extractTypeVarsFromType abstp : Set<'V> =
    match abstp with
      | Base _ -> Set.empty
      | Array abstp' -> extractTypeVarsFromType abstp'
      | Tuple abstps
      | TypeId (_, abstps) -> List.fold (Set.union) Set.empty (List.map extractTypeVarsFromType abstps)
      | TypeVar n -> Set.singleton n
  
  let checkValidUseOfTypeParmsAbsType tp_name used_tp_vars_set tp_parm_set =
    if not (Set.isSubset used_tp_vars_set tp_parm_set) then
      raise (MyError ((sprintf "Type declaration for %s uses Type Variables that are not given as parameters: %s" tp_name (String.concat ", " (List.map (fun n -> "'"+n) (Set.toList (used_tp_vars_set - tp_parm_set)))))))
    if not (Set.isSubset tp_parm_set used_tp_vars_set) then
      printWarning (sprintf "Type declaration for %s has unused Type Parameters: %s" tp_name (String.concat ", " (List.map (fun n -> "'"+n) (Set.toList (tp_parm_set - used_tp_vars_set)))))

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
      | (name, (tp_pars, Sum cons_abstp_opt_lst)) -> ((name, (tp_pars, cons_abstp_opt_lst))::sum_types, aliases)
      | (name, (tp_pars, Alias abstp)) -> (sum_types, (name, (tp_pars, abstp))::aliases)
    ) tdecs ([], [])
  // Check that sum type declarations make sense.
  let sum_type_ttab =
    List.fold (fun ttab (tp_name, (tp_pars, cons_abstp_opt_lst)) ->
      let (cons_lst, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
      let used_tp_vars_set = List.filter Option.isSome abstp_opt_lst
                            |> List.map Option.get
                            |> List.map extractTypeVarsFromType
                            |> Set.unionMany
      let tp_parm_set = Set.ofList tp_pars
      checkValidUseOfTypeParmsAbsType tp_name used_tp_vars_set tp_parm_set
      SymTab.bind tp_name (tp_pars, Sum cons_abstp_opt_lst) ttab
    ) (SymTab.empty ()) sum_type_tdecs
  // Check that no Constructor is used twice
  let cons_tpid_ls = 
    List.map (fun (tpid, (_, cons_abstp_opt_lst)) ->
      List.map (fun (cons, _) -> (cons, tpid)) cons_abstp_opt_lst
    ) sum_type_tdecs
    |> List.concat
  List.iter (fun (cons, num) ->
    if num > 1 then raise (MyError(sprintf "Constructor %s was used multiple times" cons))
    else ()
  ) (List.countBy fst cons_tpid_ls)
  // Go through Aliases in order and check that they make sense and only refer to things already defined.
  let rec checkTypeIdsInType (ttab :TypeTable<'T>) tp_name abstp =
    match abstp with
    | TypeId (tp_id, tp_args) ->
      match SymTab.lookup tp_id ttab with
      | Some (tp_pars, _) ->
        if tp_args.Length <> tp_pars.Length then raise (MyError((sprintf "Type %s expects %i type arguments but got %i in Type Declaration for %s." tp_id tp_pars.Length tp_args.Length tp_name)))
        else List.iter (checkTypeIdsInType ttab tp_name) tp_args
      | None -> raise (MyError((sprintf "Type %s is not defined in Type Declaration for %s." tp_id tp_name)))
    | Base _ | TypeVar _ -> ()
    | Array atp -> checkTypeIdsInType ttab tp_name atp
    | Tuple tps -> List.iter (checkTypeIdsInType ttab tp_name) tps
  // Check type aliases (no recursive aliases)...
  let full_ttab =
    List.fold (fun ttab (tp_name, (tp_pars, abstp)) ->
      let used_tp_vars_set = extractTypeVarsFromType abstp
      let tp_parm_set = Set.ofList tp_pars
      checkValidUseOfTypeParmsAbsType tp_name used_tp_vars_set tp_parm_set
      checkTypeIdsInType ttab tp_name abstp
      SymTab.bind tp_name (tp_pars, Alias abstp) ttab
    ) sum_type_ttab aliases_tdecs
  // Check that all types use TypeIds correctly.
  // This is only done for the sum types since it is already done for the type aliases in the generation of full_ttab
  List.iter (fun (tp_name, (_, cons_abstp_opt_lst)) ->
    List.iter (fun (_, abstp_opt) -> 
      Option.iter (checkTypeIdsInType full_ttab tp_name) abstp_opt
    ) cons_abstp_opt_lst
  ) sum_type_tdecs 

let checkTypeDecs (untyped_tdecs : TypeDec<Untype> list) : unit =
  let tdecs = tdecsUntypedToAbsType untyped_tdecs
  try
    validateTypeDecs tdecs |> ignore
    expandingTypesCheckTypeDecs tdecs |> ignore
    ()
  with | ExpandingTypeError(msg) -> raise (MyError(msg))
