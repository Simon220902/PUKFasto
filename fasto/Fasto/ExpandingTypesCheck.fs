module ExpandingTypesCheck

open AbSyn

exception ExpandingTypeError of string

type Name = string

type Node = Name * TypeParam

type Edge = {
  Source: Node
  Destination: Node
  TypeArg: AbsType
}

type Graph = {
  Nodes: Set<Node>
  Edges: Set<Edge>
}

type Path = List<Edge>

type NodeMap = Map<Name, List<Node>>

let rec DFSvisit  (graph : Graph) 
                  (visited : Set<Node>)
                  (cur_path : Path) 
                  (cycles : Set<Path>) 
                  (node : Node) 
                  : Set<Path> =
  if Set.contains node visited then
    let path_rev = List.rev cur_path
    let start_index = List.findIndex (fun edge -> edge.Source = node) path_rev
    let new_cycle = path_rev.[start_index..]
    Set.add new_cycle cycles
  else // for each node' adjacent to node call DFSvisit
    let visited' = Set.add node visited
    let edges = Set.filter (fun edge -> edge.Source = node) graph.Edges
    Set.fold (fun cycles edge ->
      let cur_path' = edge::cur_path
      let node' = edge.Destination
      DFSvisit graph visited' cur_path' cycles node'
    ) cycles edges   

let rec collectAllCyclesDFS (graph : Graph) : Set<Path> =
    Set.fold (fun cycles node ->
      DFSvisit graph (Set.empty) [] cycles node
    ) (Set.empty) graph.Nodes

let rec substituteTypeVars (tvmap : (TypeParam * AbsType)) call_tp =
    match call_tp with
    | Base btp -> Base btp
    | Array tp' -> Array (substituteTypeVars tvmap tp')
    | Tuple tps' -> Tuple (List.map (substituteTypeVars tvmap) tps')
    | TypeVar s -> if fst tvmap = s then snd tvmap else TypeVar s
    | TypeId (tp_id, cons_tp_args) -> TypeId (tp_id, (List.map (substituteTypeVars tvmap) cons_tp_args))

let rec propagateTpArgs (path : Path) : (Node * AbsType) =
    match path with
    | [] -> failwith "cycle can't be empty"
    | e1::e2::t ->
        let tvmap = (snd e1.Destination, e1.TypeArg)
        propagateTpArgs ({e2 with TypeArg = substituteTypeVars tvmap (e2.TypeArg)}::t)
    | [e] -> (e.Destination, e.TypeArg)

let getCycles (prog_graph : Graph) : (Node * AbsType list) list = // f<k> : {f<tp_args1>, f<tp_args2>, ..., f<tp_argsk>}
    collectAllCyclesDFS prog_graph
    |> Set.map (fun cycle -> propagateTpArgs cycle)
    |> Set.fold (fun m (node, cycle) ->
            let previous_cycles = Map.tryFind node m |> Option.defaultValue []
            Map.add node (cycle::previous_cycles) m
        ) Map.empty
    |> Map.toList

let rec transitiveClosure tpvar_set =
    let tpvar_set' =
        Set.fold (fun t_set (from_tp_var, to_tp_var) ->
            Set.fold (fun t_set (from_tp_var', to_tp_var') ->
                if from_tp_var' = to_tp_var then
                    Set.add (from_tp_var, to_tp_var') t_set
                else t_set
            ) t_set t_set
        ) tpvar_set tpvar_set
    if tpvar_set <> tpvar_set' then transitiveClosure tpvar_set'
    else tpvar_set'

let extractTpVarsSet tp =
    let rec extractTpVarsSet' set = function
        | Base _ -> set
        | Array tp -> extractTpVarsSet' set tp
        | TypeId (_, tps)
        | Tuple tps -> List.fold extractTpVarsSet' set tps
        | TypeVar s -> Set.add s set
    extractTpVarsSet' (Set.empty) tp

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

let findTypeVarTransitions (tp_param : TypeVar) (original_cycles : AbsType list) : Set<TypeVar*TypeVar> = 
    List.fold (fun t_set tp ->
        let from_tp_vars = extractTpVarsSet tp
        Set.fold (fun t_set from -> Set.add (from, tp_param) t_set) t_set from_tp_vars
    ) (Set.empty) original_cycles
    |> transitiveClosure

let detectExpandingTypesInDecleration (((name, tp_param) , original_cycles) : Node * AbsType list) : unit =
    let rec collectSufficientConditions name (cycles : AbsType list) conditions : Set<TypeVar*TypeVar> =
        match cycles with
        | [] -> conditions
        | cycle::cycles' ->
            if isInitiallyNotExpanding cycle then 
                collectSufficientConditions name cycles' conditions
            else
                let new_conditions = Set.map (fun t -> (tp_param, t)) (extractTpVarsSet cycle)
                let conditions' = Set.union conditions new_conditions
                collectSufficientConditions name cycles' conditions'
    let conditions = collectSufficientConditions name original_cycles Set.empty
    let tpvar_transitions = findTypeVarTransitions tp_param original_cycles
    if (Set.intersect conditions tpvar_transitions) <> Set.empty then raise (ExpandingTypeError name)
    else ()

let addEdgeToGraph (src_nodes : Node list) 
                   (node_map : NodeMap) 
                   (name : Name) 
                   (tp_args_opt : Option<List<AbsType>>) 
                   (graph : Graph)
                   : Graph =
  match name with
  | "chr" | "ord" -> graph
  | _ -> 
    let nodes = Map.tryFind name node_map |> Option.defaultValue []
    let edges = 
        List.map2 (fun node tp -> 
            let tp_vars = extractTpVarsSet tp |> Set.toList
            List.collect (fun tp_var -> 
                match List.tryFind (fun (_, param) -> tp_var = param) src_nodes with
                | Some src_node ->
                    [{   Source      = src_node; 
                        Destination = node;
                        TypeArg    = tp; }]
                | None -> []
            ) tp_vars
        ) nodes (Option.defaultValue [] tp_args_opt)
        |> List.concat
    List.fold (fun graph' edge -> 
        { graph' with Edges = Set.add edge (graph'.Edges) }) graph edges

let rec collectGraphExp (src_nodes : Node list) (node_map : NodeMap) (e : TypedExp) (graph : Graph) : Graph =
  let ETCE = collectGraphExp src_nodes node_map
  let ETCEs = (fun e graph -> List.fold (fun graph e -> ETCE e graph) graph e)
  let ETCFunArg = collectGraphFunArg src_nodes node_map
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
                                                 |> addEdgeToGraph src_nodes node_map fname tp_args_opt

and collectGraphFunArg (src_nodes : Node list) (node_map : NodeMap) (farg : TypedFunArg) (graph : Graph) : Graph =
  match farg with
  | FunName (fname, tp_args_opt) -> addEdgeToGraph src_nodes node_map fname tp_args_opt graph
  | Lambda (_, _, body, _) -> collectGraphExp src_nodes node_map body graph

let collectGraphTypeInTypeDec (src_nodes : Node list) (node_map : NodeMap) (tp_in_tp_dec : TypeInTypeDec<AbsType>) (graph : Graph) : Graph =
    let rec collectSumTypes graph = function
        | Base _ -> graph
        | Array tp -> collectSumTypes graph tp
        | TypeId (tp_id, tps) ->
            let graph' = addEdgeToGraph src_nodes node_map tp_id (Some tps) graph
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
    let (src_nodes_lst : Node list list, bodys) =  
        decl_lst |> List.map decl_pat_fun |> List.unzip 
    let node_map : NodeMap = 
        List.fold (fun m src_nodes -> 
            match List.tryHead src_nodes with
            | Some node -> Map.add (fst node) src_nodes m
            | None -> m
        ) (Map.empty) src_nodes_lst
    let all_src_nodes = List.concat src_nodes_lst
    let graph : Graph =
        List.fold2 (fun graph' src_nodes body -> 
            graph_collector src_nodes node_map body graph'
        ) { Nodes = Set.ofList all_src_nodes; Edges = Set.empty } src_nodes_lst bodys
    let cycles = getCycles graph
    try List.iter detectExpandingTypesInDecleration cycles
    with | ExpandingTypeError(name) -> failwithf "Expanding types detected for the %s %s." tp_or_fun name

let expandingTypesCheckProg (prog : TypedProg) : unit =
    let (type_decs, fun_decs) = prog

    let fun_decl_pat_fun = 
        (fun (FunDec (fname, tp_params, _, _, body, _)) -> 
            (List.map (fun tp_param -> (fname, tp_param)) tp_params, body))
    expandingTypesCheck fun_decs fun_decl_pat_fun collectGraphExp "function"

    let type_decl_pat_fun = 
        (fun (tp_name, (tp_params, tp_in_tpdec)) -> 
            (List.map (fun tp_param -> (tp_name, tp_param)) tp_params, tp_in_tpdec))
    expandingTypesCheck type_decs type_decl_pat_fun collectGraphTypeInTypeDec "type"