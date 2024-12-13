

type BaseType =
    Int
  | Char
  | Bool

type GType<'V> =
    Base of BaseType
  | Tuple of (GType<'V> list)
  | Array of GType<'V>
  | TypeVar of 'V
  | TypeId of string * GType<'V> list // Type Arguments (For sum-type)
  | Sum of (((string * (GType<'V> option)) list)) // The type parameterized GType option is an experiment.

type AbsType = GType<string>
type empty = Empty of empty
type Type = GType<empty>
type Untype = Unit | Type of AbsType

type TypeParam = string
type TypeDec<'T>  = string*((TypeParam list)*'T) // Possible add position to tpdec and make it a proper token.
// =============== THE ABOVE IS FROM ABSYN ===============

type Instantiability =
    | Never
    | Always
    | Dependent of Set<Set<TypeParam>>

type TypeTable = Map<string, (TypeParam list)*AbsType*Instantiability>
type TypeVarTable = Map<string, AbsType>

let checkTpDecsWellFormed (tpdecs : TypeDec<AbsType> list) : unit =
    let ttab = Map.ofList tpdecs //Type table without instantiability
    let rec getTpVarsInTp = function
        | Base _ -> Set.empty
        | Tuple tps' -> List.map getTpVarsInTp tps' |> Set.unionMany
        | Array tp' -> getTpVarsInTp tp'
        | TypeVar v -> Set.singleton v
        | TypeId (_, tp_args) -> List.map getTpVarsInTp tp_args |> Set.unionMany
        | Sum cons_tp_opt_lst ->
            List.map (fun (cons, tp_opt) ->
                        match tp_opt with
                        | Some tp' -> getTpVarsInTp tp'
                        | None -> Set.empty
                     ) cons_tp_opt_lst
            |> Set.unionMany

    let rec checkTpIdArguments tp_dec_name = function
        | Base _ -> ()
        | Tuple tps' -> List.iter (checkTpIdArguments tp_dec_name) tps'
        | Array tp' -> checkTpIdArguments tp_dec_name tp'
        | TypeVar v -> ()
        | TypeId (id, tp_args) ->
            match Map.tryFind id ttab with
            | Some (tp_pars, _) ->
                if tp_args.Length <> tp_pars.Length then failwith (sprintf "Type Declaration for type %s refers to type %s which expects %i type parameters but it is given %i." tp_dec_name id tp_pars.Length tp_args.Length)
                ()
            | None ->   // REFERENCE TO NONEXISTSENT TYPE
                failwith (sprintf "Type Declaration for type %s refers to type %s which is not defined." tp_dec_name id)
        | Sum cons_tp_opt_lst ->
            List.iter (fun (cons, tp_opt) ->
                        match tp_opt with
                        | Some tp' -> checkTpIdArguments tp_dec_name tp'
                        | None -> ()
                     ) cons_tp_opt_lst

    List.iter (fun (tpid, (tppars, tp)) ->
                // Dangerous errors
                // If tp dec uses another type with parameters incorrectly we give a warning
                checkTpIdArguments tpid tp
                // If tpvars contains vars not in tppars.
                let tpvars_set = getTpVarsInTp tp
                let tppars_set = Set.ofList tppars
                let tpvars_tppars_dif = tpvars_set - tppars_set
                if Set.count tpvars_tppars_dif > 0 then
                    failwith (sprintf "Type Declaration for type %s contains type variables: %s that are not in its Type Parameters." tpid (String.concat ", " (Set.map (fun s -> "'"+s) tpvars_tppars_dif)))
                // Warnings
                // If tppars contains parameters that are not in tpvars.
                let tppars_tpvars_dif = tppars_set - tpvars_set
                if Set.count tppars_tpvars_dif > 0 then
                    printfn "WARNING! %s" (sprintf "Type Declaration for type %s contains type parameters: %s that are not used in its definition." tpid (String.concat ", " (Set.map (fun s -> "'"+s) tppars_tpvars_dif)))
              ) tpdecs
    
let buildTtab (tdecs : TypeDec<AbsType> list) : TypeTable =
    let minimum_dependencies (d : Set<Set<TypeParam>>) : Set<Set<TypeParam>> =
        // Go through d
        // - For each set, find all set in d that the set is a proper subset (not equal) of and collect these in a set.
        // - Remove these.
        Set.fold (fun final_tp_par_set_set tp_par_set ->
                    let proper_subsets = Set.fold (fun proper_subsets tp_par_set' ->
                                                    if Set.isProperSubset tp_par_set tp_par_set' then
                                                        Set.add tp_par_set' proper_subsets
                                                    else proper_subsets
                                                  ) Set.empty final_tp_par_set_set
                    final_tp_par_set_set - proper_subsets
                 ) d d

    let conj (inst1 : Instantiability) (inst2 : Instantiability) : Instantiability =
        match (inst1, inst2) with
        | (Never, _)
        | (_, Never) -> Never
        // These dependencies needs to be translated before being conjucted?
        | (Dependent d1, Dependent d2) -> 
            Set.fold (fun d' dep_set1 -> 
                        Set.map (Set.union dep_set1) d2 // All sets of d1 and d2 need to be cross wise unioned.
                        |> Set.union d'
                        ) Set.empty d1
            |> minimum_dependencies
            |> Dependent
        | (Dependent d, Always)
        | (Always, Dependent d) -> Dependent d
        | (Always, Always) -> Always
    let disj (inst1 : Instantiability) (inst2 : Instantiability) : Instantiability =
        match (inst1, inst2) with
        | (Always, _)
        | (_, Always) -> Always
        | (Dependent d1, Dependent d2) -> Dependent (minimum_dependencies (Set.union d1 d2)) // These dependencies needs to be translated before being conjucted?
        | (Dependent d, Never)
        | (Never, Dependent d) -> Dependent d
        | (Never, Never) -> Never


    let rec instantiability' (ttab : TypeTable) (abstp : AbsType) : Instantiability =
        match abstp with // Probably need further checking that things that should not expect type parameters do not actually have type parameters.
        | Base btp -> Always
        | TypeVar s -> Dependent (Set.singleton (Set.singleton s))
        | Array abstp -> Always // CHECK NUM TYPE PARAMETERS MATCH AND ARE USED IN "BODY" OF TYPE ...
        | Tuple abstps ->
            // We need to translate the TypeVariables in the dependencies somehow.
            // If all element types are instantiable then it is instantiable.
            List.fold (fun i elem -> conj (instantiability' ttab elem) i) Always abstps
        | Sum (cons_tp_opt_lst) -> failwith "We don't expect the concrete syntax to allow there to be a sumtype within another sumtype it should be a TypeId"
        | TypeId (tpid, abstp_args) ->
            match Map.tryFind tpid ttab with
            | Some (tp_pars, _, inst) ->
                // Make map from tp_pars to instantiabilities.
                let tp_par_instantiability_map = Map.ofList (List.zip tp_pars (List.map (instantiability' ttab) abstp_args))
                match inst with
                | Dependent set_of_set_of_tp_pars -> // We assume that the above map is complete (i.e. no tp vars used that are not bound)
                    // instantiability -> - set of set of instantiabilities -> set of instantiabilities via conj -> instantiability via disj
                    let set_of_set_of_instantiabilities = Set.map ( Set.map (fun tp_par -> Map.find tp_par tp_par_instantiability_map) ) set_of_set_of_tp_pars
                    let set_of_instantiabilities = Set.map (Set.fold conj Always) set_of_set_of_instantiabilities
                    let final_instantiability = Set.fold disj Never set_of_instantiabilities
                    final_instantiability
                | _ -> inst
            | None -> Never

            
    let instantiability (ttab : TypeTable) (abstp : AbsType) : Instantiability = // Maybe move into instantiable.
        match abstp with // Probably need further checking that things that should not expect type parameters do not actually have type parameters.
        | Sum (cons_tp_opt_lst) ->
            List.fold (fun i (cons, tp_opt) ->
                        match tp_opt with
                        | None -> Always
                        | Some tp -> instantiability' ttab tp
                                     |> disj i 
                      ) Never cons_tp_opt_lst
        | _ -> instantiability' ttab abstp
    
    let checkTpPars _ _ = true // Implement properly
    
    let instantiable (ttab : TypeTable) (tdec : TypeDec<AbsType>) : TypeTable =
        let (tp_id, (tp_pars, abstp)) = tdec
        Map.add tp_id (tp_pars, abstp, (instantiability ttab abstp)) ttab
    
    checkTpDecsWellFormed tdecs
    
    let first_ttab = List.fold instantiable Map.empty tdecs
    List.foldBack (fun tdec ttab -> instantiable ttab tdec) tdecs first_ttab


// type a<<'a>> = 'a 
// type b<<'b>> = B of a<<'b>>
let expample_tpdec_lst = [
    ("a",(["a"], TypeVar "a"));
    ("b",(["b"], Sum [("B", Some (TypeId ("a", [TypeVar "b"])))]));
]
printfn "Example1:"
printfn " - a's instantiability is dependent on 'a"
printfn " - b is dependent on 'b"
printfn "type a<<'a>> = 'a"
printfn "type b<<'b>> = B of a<<'b>>"
printfn "Becomes the following type table: "
printfn "%A\n\n" (buildTtab expample_tpdec_lst)

// type a<<'a>> = 'a 
// type b<<'b>> = B of a<<int>> | C of 'b
let expample_tpdec_lst2 = [
    ("a",(["a"], TypeVar "a"));
    ("b",(["b"], Sum [("B", Some (TypeId ("a", [Base Int])))
                     ;("C", Some (TypeVar "b"))]));
]
printfn "Example2:"
printfn " - a's instantiability is dependent on 'a"
printfn " - b is always intantiable"
printfn "type a<<'a>> = 'a"
printfn "type b<<'b>> = B of a<<int>> | C of 'b"
printfn "Becomes the following type table: "
printfn "%A\n\n" (buildTtab expample_tpdec_lst2)


// type IL = option<<int*IL>>
let option_tpdec = ("option", (["a"], Sum ([("Some", Some (TypeVar "a")); ("None", None)])))
let example_IL_tpdec_lst = [
    option_tpdec;
    ("il", ([], TypeId ("option", [Tuple [Base Int ; TypeId ("il", [])]])))
]
printfn "Example IL:"
printfn " - IL is always intantiable"
printfn "type IL = option<<int*IL>>"
printfn "Becomes the following type table: "
printfn "%A\n\n" (buildTtab example_IL_tpdec_lst)

// type RT = int * [RT]
let example_RT_tpdec_lst = [
    ("rt", ([], Tuple [Base Int; Array (TypeId ("rt", []))]))
]
printfn "Example RT:"
printfn " - RT is always intantiable"
printfn "type RT = int * [RT]"
printfn "Becomes the following type table: "
printfn "%A\n\n" (buildTtab example_RT_tpdec_lst)


// type either<<'a, 'b>> = Left of 'a | Right of 'b
let example_EITHER_tpdec_lst = [
    ("either", (["a"; "b"], Sum ([("Left", Some (TypeVar "a")); ("Right", Some (TypeVar "b"))])))
]
printfn "Example either:"
printfn " - either depends on 'a or 'b"
printfn "type either<<'a, 'b>> = Left of 'a | Right of 'b"
printfn "Becomes the following type table: "
printfn "%A\n\n" (buildTtab example_EITHER_tpdec_lst)

// Pathological examples:
printfn "!!!!!! PATHOLOGICAL EXAMPLES !!!!!!"
// type A = A * A
let pathological_example1 = [
    ("a", ([], Tuple [TypeId ("a", []); TypeId ("a", [])]))
]
printfn "Pathological Example 1:"
printfn " - A is never intantiable"
printfn "type A = A * A"
printfn "Becomes the following type table: "
printfn "%A\n\n" (buildTtab pathological_example1)



// type A = B
// type B = A
let pathological_example2 = [
    ("a", ([], TypeId ("b", [])));
    ("b", ([], TypeId ("a", [])));
]
printfn "Pathological Example 2:"
printfn " - A is never intantiable"
printfn " - B is never intantiable"
printfn "type A = B"
printfn "type B = A"
printfn "Becomes the following type table: "
printfn "%A\n\n" (buildTtab pathological_example2)
