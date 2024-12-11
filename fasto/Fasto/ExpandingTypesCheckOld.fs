module ExpandingTypesChecOld

open AbSyn

type Node = FunName * List<TypeParam>

type Edge = {
  Source: Node
  Destination: Node
  TypeArgs: AbsType list
}

type Graph = {
  Nodes: Set<Node>
  Edges: Set<Edge>
}

type Path = List<Edge>

type NodeMap = Map<string, Node>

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
      if Set.contains node visited then (cycles, visited)
      else DFSvisit graph visited [] cycles node
    ) (Set.empty, Set.empty) graph.Nodes
  cycles

let rec substituteTypeVars tvtab abstp =
  match abstp with
  | Base btp -> Base btp
  | Array abstp -> Array (substituteTypeVars tvtab abstp)
  | Tuple asbtps -> Tuple (List.map (substituteTypeVars tvtab) asbtps)
  | TypeVar s ->
    match SymTab.lookup s tvtab with
    | Some abstp -> abstp
    | None -> 
      failwith "Type variable not bound to type. Should have been caught by above if-statement."
  | TypeId (tp_id, tp_args) ->
    let tp_args' = (List.map (substituteTypeVars tvtab) tp_args)
    TypeId (tp_id, tp_args')

let rec propagateTpArgs path =
  match path with
  | [] -> failwith "Cycle can't be empty"
  | edge1::edge2::tail ->
    let { Destination = (_, tp_pars1); TypeArgs = tp_args1 } = edge1
    let { Destination = (_, tp_pars2); TypeArgs = tp_args2 } = edge2
    let tvtab = SymTab.fromList (List.zip tp_pars1 tp_args1)
    let tp_args2' = List.map (substituteTypeVars tvtab) tp_args2
    propagateTpArgs ({ edge2 with TypeArgs = tp_args2' }::tail)
  | [edge] -> edge.TypeArgs

let rec simple = function
  | Base _ -> true
  | Array tp -> simple tp
  | TypeId (_, tps)
  | Tuple tps -> List.fold (fun acc tp -> acc || simple tp) false tps
  | TypeVar _ -> false

let isTypeVar = function
  | TypeVar _ -> true
  | _ -> false

let typesExpand tps =
  List.exists (fun tp -> not (isTypeVar tp) && not (simple tp)) tps


// let rec typeExpand fail_on_type_var = function
//   | Base _ -> false
//   | TypeVar _ -> fail_on_type_var
//   | Array tp -> typeExpand true tp
//   | Tuple tps -> 
//     List.fold (fun acc tp -> acc || typeExpand true tp) false tps
//   | TypeId (tp_id, tp_args) ->
//     List.fold (fun acc tp -> acc || typeExpand true tp) false tp_args

// let typesExpand tps =
//   List.fold (fun acc tp -> acc || typeExpand false tp) false tps

let detectExpandingTypeRecursion (graph: Graph) : unit =
  collectAllCyclesDFS graph |> 
  Set.iter (fun cycle ->
    if typesExpand (propagateTpArgs (List.rev cycle)) then
      let fname = (List.head cycle).Source |> fst
      failwith (sprintf "Expanding types via recursive calls detected for function %s" fname))

let addEdgeToGraph (src_node : Node) 
                   (node_map : NodeMap) 
                   (fname : FunName) 
                   (tp_args_opt : Option<List<AbsType>>) 
                   (graph : Graph)
                   : Graph =
  match fname with
  | "chr" | "ord" -> graph
  | _ -> 
    let edge = { Source      = src_node; 
                 Destination = Map.find fname node_map;
                 TypeArgs    = Option.defaultValue [] tp_args_opt }
    { graph with Edges = Set.add edge (graph.Edges) }

let rec expandingTypesCheckExp (src_node : Node) (node_map : NodeMap) (e : TypedExp) (graph : Graph) : Graph =
  let ETCE = expandingTypesCheckExp src_node node_map
  let ETCEs = (fun e graph -> List.fold (fun graph e -> ETCE e graph) graph e)
  let ETCFunArg = expandingTypesCheckFunArg src_node node_map
  match e with
  | Let (_, e1, _, e2, _)
  | Replicate (e1, e2, _, _) | Or (e1, e2, _)
  | Index (e1, e2, _, _)  | Minus (e1, e2, _)
  | Less   (e1, e2, _)    | Times (e1, e2, _)
  | Divide (e1, e2, _)    | Plus  (e1, e2, _)
  | And    (e1, e2, _) | Equal (e1, e2, _, _) -> ETCE e1 graph |> ETCE e2
  | Constant _ | StringLit _ | Var _ | Read _ -> graph
  | ArrayLit (es, _, _) | TupleLit (es, _, _) -> ETCEs es graph
  | SumLit (_, _, exp_opt, _)                 -> Option.map (fun e -> ETCE e graph) exp_opt
                                                 |> Option.defaultValue graph
  | Write  (es_tps, _)                        -> ETCEs (List.map fst es_tps) graph
  | If (cond, e1, e2, _)                      -> ETCE cond graph |> ETCE e1 |> ETCE e2
  | Case (match_exp, _, cases, _)               -> ETCE match_exp graph
                                                 |> ETCEs (List.map (fun (_, _, x) -> x) cases)
  | Filter (farg, e', _, _) 
  | Map (farg, e', _, _, _)                   -> ETCE e' graph |> ETCFunArg farg
  | Reduce (farg, e1, e2, _, _) 
  | Scan   (farg, e1, e2, _, _)               -> ETCE e1 graph |> ETCE e2 |> ETCFunArg farg
  | TupleEntry (e', _, _, _)
  | Length (e', _, _) | Not    (e', _) 
  | Negate (e', _)    | Iota   (e', _)        -> ETCE e' graph
  | Apply (fname, tp_args_opt, es_tps, p)     -> ETCEs (List.map fst es_tps) graph
                                                 |> addEdgeToGraph src_node node_map fname tp_args_opt

and expandingTypesCheckFunArg (src_node : Node) (node_map : NodeMap) (farg : TypedFunArg) (graph : Graph) : Graph =
  match farg with
  | FunName (fname, tp_args_opt) -> addEdgeToGraph src_node node_map fname tp_args_opt graph
  | Lambda (rettype, parms, body, p) -> expandingTypesCheckExp src_node node_map body graph

let expandingTypesCheckProg (prog : TypedProg) : unit =
  let (src_nodes, bodys) = 
    snd prog 
    |> List.map (fun (FunDec (fname, tp_parms, _, _, body, _)) -> ((fname, tp_parms), body))
    |> List.unzip
  let node_map = Map.ofList (List.zip (List.map fst src_nodes) src_nodes)
  List.fold2 (fun graph' src_node body -> 
    expandingTypesCheckExp src_node node_map body graph'
  ) { Nodes = Set.ofList src_nodes; Edges = Set.empty } src_nodes bodys
  |> detectExpandingTypeRecursion

