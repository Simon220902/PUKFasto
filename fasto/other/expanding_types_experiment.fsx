type TypeCons = string
type FunName = string
type Arity = int
type TypeVar = int
type Type = V of TypeVar // Type variable
          | C of TypeCons * (Type list) // Type constructor
type FunCall = FunName * (Type list)
type FunDec = FunName * Arity * (FunCall list)
type Prog = FunDec list
type ExpandingTypeState = Expanding | NotExpanding | Unknown


type Node = FunName
type Edge = {
  Source: Node
  Destination: Node
  TypeArgs: Type list
}
type Graph = {
  Nodes: Set<Node>
  Edges: Set<Edge>
}

type Path = List<Edge>


// These functions collect all cycles:
let rec DFSvisit  (graph : Graph) 
                  (visited : Set<Node>) 
                  (cur_path : Path) 
                  (cycles : Set<Path>) 
                  (node : Node) 
                  : Set<Path>*Set<Node> =
  if Set.contains node visited then
    let start_index = List.findIndex (fun edge -> edge.Destination = node) cur_path
    let new_cycle = cur_path.[start_index..]
    (Set.add new_cycle cycles, visited)
  else // for each node' adjacent to node call DFSvisit
    let visited' = Set.add node visited
    let edges = Set.filter (fun edge -> edge.Source = node) graph.Edges
    Set.fold (fun (cycles, visited') edge ->
      let cur_path' = edge::cur_path
      let node' = edge.Destination
      DFSvisit graph visited' cur_path' cycles node'
    ) (cycles, visited') edges   

let rec collectAllCyclesDFS (graph : Graph) : Set<Path> =
  let (cycles, _) =
    Set.fold (fun (cycles, visited) node ->
      DFSvisit graph visited [] cycles node
    ) (Set.empty, Set.empty) graph.Nodes
  cycles

let rec substituteTypeVars (tp_args : Type list) call_tp =
    match call_tp with
    | V i -> tp_args.[i]
    | C (cons_id, cons_tp_args) -> C (cons_id, (List.map (substituteTypeVars tp_args) cons_tp_args))

let rec propagateTpArgs (path : Path) : (FunName * (Type list)) =
    match path with
    | [] -> failwith "cycle can't be empty"
    | e1::e2::t ->
        propagateTpArgs ({e2 with TypeArgs = List.map (substituteTypeVars e1.TypeArgs) e2.TypeArgs}::t)
    | [e] -> (e.Destination, e.TypeArgs)

let getCycles (prog : Prog) : (FunName*((Type list)list)) list = // f<k> : {f<tp_args1>, f<tp_args2>, ..., f<tp_argsk>}
    let progGraph =
        let nodes = List.map (fun (fname, _, _) -> fname) prog |> Set.ofList
        let edges =
            List.collect (fun (fname, _, fcalls) ->
                List.map (fun (call_fname, tp_args) ->
                    {Source = fname; Destination = call_fname; TypeArgs = tp_args}
                ) fcalls
            ) prog |> Set.ofList
        {Nodes = nodes; Edges = edges}
    
    collectAllCyclesDFS progGraph
    |> Set.map (fun cycle -> List.rev cycle |> propagateTpArgs)
    |> Set.fold (fun m (fname, cycle) ->
            let previos_cycles = Map.tryFind fname m |> Option.defaultValue []
            Map.add fname (cycle::previos_cycles) m
        ) Map.empty
    |> Map.toList

// Expanding types check
let rec transitiveClosure tpvar_graph_map =
    let tpvar_graph_map' =
        Map.fold (fun m from_tp_var to_tp_vars ->
            let new_to_tp_vars =
                Set.fold (fun s to_tp_var ->
                    match Map.tryFind to_tp_var m with
                    | Some tp_vars -> (Set.union s tp_vars)
                    | None -> s
                ) Set.empty to_tp_vars
            let collected_set = (Set.union new_to_tp_vars to_tp_vars)
            Map.add from_tp_var collected_set m
        ) tpvar_graph_map tpvar_graph_map
    if tpvar_graph_map <> tpvar_graph_map' then transitiveClosure tpvar_graph_map'
    else tpvar_graph_map'

let expandingTypesCheck prog : unit =
    let rec extractTpVars = function
        | V i -> [i]
        | C (_, tp_args) -> List.collect extractTpVars tp_args

    let isInitiallyNotExpanding tp =
        let rec simple = function
            | C (_, tp_args) -> List.fold (fun b tp -> (simple tp) && b) true tp_args
            | V _ -> false
        let isTypeVar = function
            | V _ -> true
            | _ -> false
        (isTypeVar tp) || (simple tp)

    let findTypeVarGraph f_original_cycles : Set<TypeVar*TypeVar> = 
        List.fold (fun m cycle ->
            List.mapi (fun to_tp_var tp ->
                let from_tp_vars = extractTpVars tp
                List.map (fun from -> (from, to_tp_var)) from_tp_vars
            ) cycle
            |> List.concat
            |> List.fold (fun m (f, t) ->
                    match Map.tryFind f m with
                    | Some tos -> Map.add f (Set.add t tos) m
                    | None -> Map.add f (Set.singleton t) m
                ) m
        ) Map.empty f_original_cycles
        |> transitiveClosure
        |> Map.fold (fun s f ts ->
                Set.fold (fun s t -> Set.add (f, t) s) s ts
            ) Set.empty

    let detectExpandingTypesInF (fname, f_original_cycles) : unit =
        let rec collectSufficientConditions fname fcycles conditions : Set<TypeVar*TypeVar> =
            let isCycleNonExpanding tp_args : bool = 
                List.fold (&&) true (List.map isInitiallyNotExpanding tp_args)
            match fcycles with
            | [] -> conditions
            | fcycle::fcycles' ->
                if isCycleNonExpanding fcycle then 
                    collectSufficientConditions fname fcycles' conditions
                else
                    let new_conditions =
                        List.map extractTpVars fcycle
                        |> List.mapi (fun f ts -> (f, ts))
                        |> List.collect (fun (f, ts) -> List.map (fun t -> (f, t)) ts)
                        |> Set.ofList
                    let conditions' = Set.union conditions new_conditions
                    collectSufficientConditions fname fcycles' conditions'
        let conditions = collectSufficientConditions fname f_original_cycles Set.empty
        let tpvar_graph = findTypeVarGraph f_original_cycles
        if (Set.intersect conditions tpvar_graph) <> Set.empty then failwithf "Function %s has expanding types." fname
        else ()
        

    let all_cycles : (FunName * (Type list list)) list = getCycles prog 
    List.iter detectExpandingTypesInF all_cycles

let monomorphization start_funcall prog : Set<FunCall> =
    let monomorphizeFunCall (calls, monofs) ((fname, tp_args) : FunCall) =
        let monofs' = Set.add (fname, tp_args) monofs
        let (_, _, fun_calls) = List.find (fun (fname', _, _) -> fname' = fname) prog
        List.fold (fun (calls, monofs) (call_fname, call_tp_args) ->
            let call_tp_args' = List.map (substituteTypeVars tp_args) call_tp_args
            if Set.contains (call_fname, call_tp_args') monofs then (calls, monofs)
            else
                if List.contains (call_fname, call_tp_args') calls then (calls, monofs)
                else ((call_fname, call_tp_args')::calls, monofs)
        ) (calls, monofs') fun_calls
    let rec monomorphizeCalls (calls, monofs) =
        match calls with
        | [] -> monofs
        | fcall :: calls' ->
            monomorphizeFunCall (calls', monofs) fcall |> monomorphizeCalls
    monomorphizeCalls ([start_funcall], Set.empty)


let ppFunCall (fname, tp_args) =
    let rec ppType = function
        | V i -> sprintf "TpVar(%i)" i
        | C (cons, tp_args') ->
            if List.length tp_args' > 0 then sprintf "%s<<%s>>" cons (String.concat ", " (List.map (ppType) tp_args'))
            else cons
    sprintf "%s<<%s>>" fname (String.concat ", " (List.map (ppType) tp_args))

let monoProg prog =
    expandingTypesCheck prog
    let monofuncalls = monomorphization ("main", []) prog
    // printfn "Mono Fun calls:\n%s" (String.concat "\n" (List.map ppFunCall (Set.toList monofuncalls)))
    monofuncalls


// Filinski example:
// main<<0>> = {f<<int, int>>}
// f<<2>>    = {f<<int, [V0]>>}
let filinski_prog = [("main", 0, [("f", [C ("int", []); C ("int", [])])])
                    ;("f", 2, [("f", [C ("int", []); C ("arr", [V 0])])])]

// // Altered filinski example: (Which should fail)
// main<<0>> = {f<<int, int>>}
// f<<2>>    = {f<<V1, [V0]>>}
let altered_filinski_prog = [("main", 0, [("f", [C ("int", []); C ("int", [])])])
                            ;("f", 2, [("f", [V 1; C ("arr", [V 0])])])]

// Let pathological program
// main<<0>>  = {expTp<<int>>}
// expTp<<1>> = {expTp<<(V0, V0)>>}
let pathological_prog = [("expTp", 1, [("expTp", [C ("tuple", [V 0; V 0])])])
                        ;("main", 0, [("expTp", [C ("int", [])])])]

let runTestPrograms =
    try
        printfn "Running Monomorphization on example 1:"
        monoProg filinski_prog |> ignore
        printfn "Pass: Example 1 was not flagged as having expanding types."
    with
        | Failure(msg) -> printfn "Fail: Example 1 does not have expanding types. Function flagged it as having it."
    try
        printfn "Running Monomorphization on example 2:"
        monoProg altered_filinski_prog |> ignore
        printfn "Fail: Expanding types in test Example 2 wasn't caught."
    with
        | Failure(msg) -> printfn "Pass: Expanding types in Example 2 was caught."
    try
        printfn "Running Monomorphization on example 3:"
        monoProg pathological_prog |> ignore
        printfn "Fail: Expanding types in test Example 3 wasn't caught."
    with
        | Failure(msg) -> printfn "Pass: Expanding types in Example 3 was caught."
