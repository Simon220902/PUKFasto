module DetectExpandingTypes

open ExperimentAbSyn
exception ExpandingTypeError of string
exception MonomorphizationError

type Node = FunName * TypeVar

type Edge = {
  Destination: Node
  IsNested: bool
}

type Graph = Map<Node, Set<Edge>>

let rec extractTpVars = function
        | V i -> [i]
        | C (_, tp_args) -> List.collect extractTpVars tp_args

let isTypeVar = function
    | V _ -> true
    | _ -> false

let collectGraph (prog : Prog) : Graph = 
  List.fold (fun g (fname, arity, fcalls) ->
      List.fold (fun g ((call_fname, tp_args) : FunCall) ->
        List.fold2 (fun g i tp_arg ->
          let tp_params = extractTpVars tp_arg |> Set.ofList
          Set.fold (fun g tp_param ->
            let from_node : Node = (fname, tp_param)
            let edges = Option.defaultValue Set.empty (Map.tryFind (fname, tp_param) g)
            let edge = {Destination = (call_fname, i) ; IsNested = (not (isTypeVar tp_arg))}
            Map.add (fname, tp_param) (Set.add edge edges) g
          ) g tp_params
        ) g (List.init tp_args.Length id) tp_args
      ) g fcalls
  ) Map.empty prog

let rec transitiveClosure (g : Graph) : Graph =
  let g' =
    Map.fold (fun g from_node edges ->
      let new_edges =
        Set.fold (fun new_edges {Destination = neighbor ; IsNested = neighbor_nested} ->
          let neighbor_edges = Option.defaultValue Set.empty (Map.tryFind neighbor g)
          Set.fold (fun new_edges {Destination = neighbor_neighbor ; IsNested = neighbor_neighbor_nested} ->
            Set.add {Destination = neighbor_neighbor ; IsNested = neighbor_nested || neighbor_neighbor_nested} new_edges
          ) new_edges neighbor_edges
        ) Set.empty edges
      Map.add from_node (Set.union edges new_edges) g
    ) g g
  if g' = g then g' // Has the graph converged?
  else transitiveClosure g'
  
let expandingTypesCheck prog : unit =
    let graph_trans_closure = collectGraph prog |> transitiveClosure
    Map.iter (fun from_node edges ->
      Set.iter (fun edge ->
        if edge.IsNested && edge.Destination = from_node
        then raise (ExpandingTypeError (fst from_node))
      ) edges
    ) graph_trans_closure