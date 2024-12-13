module ExpandingTypesCheck_old2

open AbSyn

exception ExpandingTypeError of string

type Name = string

type Node = Name * List<TypeParam>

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

type NodeMap = Map<Name, Node>

let rec DFSvisit  (graph : Graph) 
                  (visited : Map<Node,int>) 
                  (cur_path : Path) 
                  (cycles : Set<Path>) 
                  (cur_node : Node) 
                  (start_node : Node)
                  : Set<Path> =
    let path_rev = List.rev cur_path
    if Map.exists (fun node cnt -> node = start_node && cnt > 1) visited then
        Set.add path_rev cycles
    elif Map.exists (fun node cnt -> node = cur_node && cnt > 2) visited then
        let start_index = List.findIndex (fun edge -> edge.Source = cur_node) path_rev
        let new_cycle = path_rev.[start_index..]
        Set.add new_cycle cycles
    else // for each node' adjacent to node call DFSvisit
        let visited' = 
            match Map.tryFind cur_node visited with
            | Some cnt -> Map.add cur_node (cnt+1) visited
            | None     -> Map.add cur_node 1 visited
        let edges = Set.filter (fun edge -> edge.Source = cur_node) graph.Edges
        Set.fold (fun cycles' edge ->
            let cur_path' = edge::cur_path
            let node' = edge.Destination
            DFSvisit graph visited' cur_path' cycles' node' start_node
        ) cycles edges   

let rec collectAllCyclesDFS (graph : Graph) : Set<Path> =
    Set.fold (fun cycles node ->
        DFSvisit graph (Map.empty) [] cycles node node
    ) (Set.empty) graph.Nodes


let rec substituteTypeVars (tvmap : Map<TypeParam, AbsType>) call_tp =
    match call_tp with
    | Base btp -> Base btp
    | Array tp' -> Array (substituteTypeVars tvmap tp')
    | Tuple tps' -> Tuple (List.map (substituteTypeVars tvmap) tps')
    | TypeVar s -> Map.find s tvmap
    | TypeId (tp_id, cons_tp_args) -> TypeId (tp_id, (List.map (substituteTypeVars tvmap) cons_tp_args))

let rec propagateTpArgs (path : Path) : (Node * (AbsType list)) =
    match path with
    | [] -> failwith "cycle can't be empty"
    | e1::e2::t ->
        let tvmap = List.zip (snd e1.Destination) (e1.TypeArgs) |> Map.ofList
        propagateTpArgs ({e2 with TypeArgs = List.map (substituteTypeVars tvmap) e2.TypeArgs}::t)
    | [e] -> (e.Destination, e.TypeArgs)

let getCycles (prog_graph : Graph) : (Node*((AbsType list)list)) list = // f<k> : {f<tp_args1>, f<tp_args2>, ..., f<tp_argsk>}
    collectAllCyclesDFS prog_graph
    |> Set.map (fun cycle -> propagateTpArgs cycle)
    |> Set.fold (fun m (name, cycle) ->
            let previous_cycles = Map.tryFind name m |> Option.defaultValue []
            Map.add name (cycle::previous_cycles) m
        ) Map.empty
    |> Map.toList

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

let rec extractTpVars = function
    | Base _ -> []
    | Array tp -> extractTpVars tp
    | TypeId (_, tps)
    | Tuple tps -> List.collect extractTpVars tps
    | TypeVar s -> [s]

let rec simple = function
    | Base _ -> true
    | Array tp -> simple tp
    | TypeId (_, tps)
    | Tuple tps -> List.fold (fun acc tp -> acc || simple tp) false tps
    | TypeVar _ -> false

let isTypeVar = function
    | TypeVar _ -> true
    | _ -> false

let isInitiallyNotExpanding tp =
    (isTypeVar tp) || (simple tp)

let findTypeVarTransitions tp_params original_cycles : Set<TypeVar*TypeVar> = 
    List.fold (fun m cycle ->
        List.map2 (fun to_tp_var tp ->
            let from_tp_vars = extractTpVars tp
            List.map (fun from -> (from, to_tp_var)) from_tp_vars
        ) tp_params cycle
        |> List.concat
        |> List.fold (fun m (f, t) ->
                match Map.tryFind f m with
                | Some tos -> Map.add f (Set.add t tos) m
                | None -> Map.add f (Set.singleton t) m
            ) m
    ) Map.empty original_cycles
    |> transitiveClosure
    |> Map.fold (fun s f ts ->
            Set.fold (fun s t -> Set.add (f, t) s) s ts
        ) Set.empty


let detectExpandingTypesInDecleration ((name, tp_params), original_cycles) : unit =
    let rec collectSufficientConditions name cycles conditions : Set<TypeVar*TypeVar> =
        let isCycleNonExpanding tp_args : bool = 
            List.fold (&&) true (List.map isInitiallyNotExpanding tp_args)
        match cycles with
        | [] -> conditions
        | cycle::cycles' ->
            if isCycleNonExpanding cycle then 
                collectSufficientConditions name cycles' conditions
            else
                let new_conditions =
                    List.map2 (fun s e -> (s,e)) tp_params cycle
                    |> List.filter (fun (s, e) -> not (isTypeVar e))
                    |> List.map (fun (s, e) -> (s, extractTpVars e))
                    |> List.collect (fun (f, ts) -> List.map (fun t -> (f, t)) ts)
                    |> Set.ofList
                let conditions' = Set.union conditions new_conditions
                collectSufficientConditions name cycles' conditions'
    let conditions = collectSufficientConditions name original_cycles Set.empty
    let tpvar_transitions = findTypeVarTransitions tp_params original_cycles
    if (Set.intersect conditions tpvar_transitions) <> Set.empty then raise (ExpandingTypeError (sprintf "%s" name))
    else ()

let addEdgeToGraph (src_node : Node) 
                   (node_map : NodeMap) 
                   (name : Name) 
                   (tp_args_opt : Option<List<AbsType>>) 
                   (graph : Graph)
                   : Graph =
  match name with
  | "chr" | "ord" -> graph
  | _ -> 
    let edge = { Source      = src_node; 
                 Destination = Map.find name node_map;
                 TypeArgs    = Option.defaultValue [] tp_args_opt }
    { graph with Edges = Set.add edge (graph.Edges) }

let rec collectGraphExp (src_node : Node) (node_map : NodeMap) (e : TypedExp) (graph : Graph) : Graph =
  let ETCE = collectGraphExp src_node node_map
  let ETCEs = (fun e graph -> List.fold (fun graph e -> ETCE e graph) graph e)
  let ETCFunArg = collectGraphFunArg src_node node_map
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

and collectGraphFunArg (src_node : Node) (node_map : NodeMap) (farg : TypedFunArg) (graph : Graph) : Graph =
  match farg with
  | FunName (fname, tp_args_opt) -> addEdgeToGraph src_node node_map fname tp_args_opt graph
  | Lambda (_, _, body, _) -> collectGraphExp src_node node_map body graph

let collectGraphTypeInTypeDec (src_node : Node) (node_map : NodeMap) (tp_in_tp_dec : TypeInTypeDec<AbsType>) (graph : Graph) : Graph =
    let rec collectSumTypes graph = function
        | Base _ -> graph
        | Array tp -> collectSumTypes graph tp
        | TypeId (tp_id, tps) ->
            let graph' = addEdgeToGraph src_node node_map tp_id (Some tps) graph
            List.fold collectSumTypes graph' tps
        | Tuple tps -> List.fold collectSumTypes graph tps
        | TypeVar _ -> graph

    match tp_in_tp_dec with
    | Alias _ -> failwith "No Alias' after TypeCheck."
    | Sum cons_tp_opt_list ->
        List.fold (fun graph (_, tp_opt) ->     
            match tp_opt with
            | Some tp -> collectSumTypes graph tp
            | None -> graph
        ) graph cons_tp_opt_list


let expandingTypesCheck decl_lst decl_pat_fun graph_collector tp_or_fun : unit =
    let (src_nodes, bodys) =  decl_lst |> List.map decl_pat_fun |> List.unzip
    let node_map = Map.ofList (List.zip (List.map fst src_nodes) src_nodes)
    let graph : Graph =
        List.fold2 (fun graph' src_node body -> 
            graph_collector src_node node_map body graph'
        ) { Nodes = Set.ofList src_nodes; Edges = Set.empty } src_nodes bodys
    let cycles = getCycles graph
    try List.iter detectExpandingTypesInDecleration cycles
    with | ExpandingTypeError(name) -> failwithf "Expanding types detected for the %s %s." tp_or_fun name

let expandingTypesCheckProg (prog : TypedProg) : unit =
    let (type_decs, fun_decs) = prog

    let fun_decl_pat_fun = (fun (FunDec (fname, tp_parms, _, _, body, _)) -> ((fname, tp_parms), body))
    expandingTypesCheck fun_decs fun_decl_pat_fun collectGraphExp "function"

    let type_decl_pat_fun = (fun (tp_name, (tp_params, tp_in_tpdec)) -> ((tp_name, tp_params), tp_in_tpdec))
    expandingTypesCheck type_decs type_decl_pat_fun collectGraphTypeInTypeDec "type"