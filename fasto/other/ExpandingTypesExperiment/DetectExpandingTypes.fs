module DetectExpandingTypes

open ExperimentAbSyn
exception ExpandingTypeError of string
exception MonomorphizationError

type Node = FunName * TypeVar

type Edge = {
  Source: Node
  Destination: Node
  IsNested: bool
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
                  : Set<Path> * Set<Node> =
  if List.exists (fun edge -> edge.Source = node) cur_path then
    let path_rev = List.rev cur_path
    let start_index = List.findIndex (fun edge -> edge.Source = node) path_rev
    let new_cycle = path_rev.[start_index..]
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
        if Set.contains node visited then (cycles, visited)
        else DFSvisit graph visited [] cycles node
    ) (Set.empty, Set.empty) graph.Nodes
  cycles

let rec extractTpVars = function
        | V i -> [i]
        | C (_, tp_args) -> List.collect extractTpVars tp_args

let isTypeVar = function
    | V _ -> true
    | _ -> false
    
let collectGraph (prog : Prog) : Graph = 
    let nodes = 
        List.collect (fun (fname, arity, _) -> 
            List.init arity (fun i -> (fname, i))
        ) prog |> Set.ofList
    let edges =
        List.collect (fun (fname, arity, fcalls) ->
            List.collect (fun (call_fname, tp_args) ->
                List.mapi (fun i tp_arg ->
                    let tp_params = extractTpVars tp_arg |> Set.ofList |> Set.toList
                    List.map (fun tp_param ->
                        {Source = (fname,tp_param) ; Destination = (call_fname, i); IsNested = (not (isTypeVar tp_arg))}
                    ) tp_params
                ) tp_args
                |> List.concat
            ) fcalls
        ) prog |> Set.ofList
    {Nodes = nodes; Edges = edges}

let expandingTypesCheck prog : unit =    
    let graph = collectGraph prog
    let all_cycles : Set<Path> = collectAllCyclesDFS graph 
    Set.iter (fun path ->
        List.iter (fun edge ->
            if edge.IsNested
            then raise (ExpandingTypeError (fst edge.Source))
        ) path
    ) all_cycles
