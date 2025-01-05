module ExpandingTypesCheck

open AbSyn

exception ExpandingTypeError of string

type Name = string

type Node = Name * TypeParam

type Edge = {
  Destination: Node
  IsNested: bool
}

type NodeMap = Map<Name, List<Node>>

type Graph = Map<Node, Set<Edge>>

let rec transitiveClosure (graph : Graph) : Graph =
    let graph' =
        Map.fold (fun g from_node edges ->
            let new_edges =
                Set.fold (fun new_edges {Destination = neighbor ; IsNested = neighbor_nested} ->
                    let neighbor_edges = Option.defaultValue Set.empty (Map.tryFind neighbor g)
                    Set.fold (fun new_edges {Destination = neighbor_neighbor ; IsNested = neighbor_neighbor_nested} ->
                        Set.add {Destination = neighbor_neighbor ; IsNested = neighbor_nested || neighbor_neighbor_nested} new_edges
                    ) new_edges neighbor_edges
                ) Set.empty edges
            Map.add from_node (Set.union edges new_edges) g
        ) graph graph
    if graph' = graph then graph' // Has the graph converged?
    else transitiveClosure graph'

let extractTpVarsSet tp =
    let rec extractTpVarsSet' set = function
        | Base _ -> set
        | Array tp -> extractTpVarsSet' set tp
        | TypeId (_, tps)
        | Tuple tps -> List.fold extractTpVarsSet' set tps
        | TypeVar s -> Set.add s set
    extractTpVarsSet' (Set.empty) tp

let isTypeVar = function
    | TypeVar _ -> true
    | _ -> false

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
    List.fold2 (fun g node tp -> 
        let tp_vars = extractTpVarsSet tp 
        Set.fold (fun g tp_var -> 
            match List.tryFind (fun (_, param) -> tp_var = param) src_nodes with
            | Some src_node ->
                let src_edges = Option.defaultValue Set.empty (Map.tryFind src_node g)
                Map.add src_node (Set.add { Destination = node; IsNested = (not (isTypeVar tp)) } src_edges) g
            | None -> g
        ) g tp_vars
    ) graph nodes (Option.defaultValue [] tp_args_opt)

let rec collectEdgesExp (node_map : NodeMap) (graph : Graph) (src_nodes : Node list) (e : TypedExp) : Graph =
  let ETCE e graph = collectEdgesExp node_map graph src_nodes e
  let ETCEs es graph = List.fold (fun g e -> ETCE e g) graph es
  let ETCFunArg fun_arg graph = collectEdgesFunArg node_map graph src_nodes fun_arg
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

and collectEdgesFunArg (node_map : NodeMap) (graph : Graph) (src_nodes : Node list) (farg : TypedFunArg) : Graph =
  match farg with
  | FunName (fname, tp_args_opt) -> addEdgeToGraph src_nodes node_map fname tp_args_opt graph
  | Lambda (_, _, body, _) -> collectEdgesExp node_map graph src_nodes body

let collectEdgesTypeInTypeDec (node_map : NodeMap) (graph : Graph) (src_nodes : Node list) (tp_in_tp_dec : TypeInTypeDec<AbsType>) : Graph =
    let rec collectSumTypes graph = function
        | Base _ -> graph
        | Array tp -> collectSumTypes graph tp
        | TypeId (tp_id, tps) ->
            let graph' = addEdgeToGraph src_nodes node_map tp_id (Some tps) graph
            List.fold collectSumTypes graph' tps
        | Tuple tps -> List.fold collectSumTypes graph tps
        | TypeVar _ -> graph

    match tp_in_tp_dec with
    | Alias _ -> graph
    | Sum cons_tp_opt_list ->
        List.fold (fun graph (_, tp_opt) ->     
            match tp_opt with
            | Some tp -> collectSumTypes graph tp
            | None -> graph
        ) graph cons_tp_opt_list

let expandingTypesCheck decl_lst decl_pat_fun edge_collector tp_or_fun : unit =
    let (src_nodes_lst : Node list list, bodys, decleration_names) =  
        decl_lst |> List.map decl_pat_fun |> List.unzip3
    let node_map : NodeMap = List.zip decleration_names src_nodes_lst |> Map.ofList
    let all_src_nodes = List.concat src_nodes_lst |> Set.ofList
    let graph_trans_closure : Graph =
        List.fold2 (edge_collector node_map) Map.empty src_nodes_lst bodys
        |> transitiveClosure
    try
        Map.iter (fun from_node edges ->
            Set.iter (fun edge ->
                if edge.IsNested && edge.Destination = from_node
                then raise (ExpandingTypeError (fst from_node))
            ) edges
        ) graph_trans_closure
    with | ExpandingTypeError(name) -> raise (ExpandingTypeError(sprintf "Expanding types detected for the %s %s." tp_or_fun name))
    
let expandingTypesCheckFunDecs (fdecs : (FunDec<AbsType> list)) : unit =
    let fun_decl_pat_fun =
        (fun (FunDec (fname, tp_params, _, _, body, _)) -> 
            (List.map (fun tp_param -> (fname, tp_param)) tp_params, body, fname))
    expandingTypesCheck fdecs fun_decl_pat_fun collectEdgesExp "function"

let expandingTypesCheckTypeDecs (tdecs : (TypeDec<AbsType> list)) : unit =
    let type_decl_pat_fun = 
        (fun (tp_name, (tp_params, tp_in_tpdec)) -> 
            (List.map (fun tp_param -> (tp_name, tp_param)) tp_params, tp_in_tpdec, tp_name))
    expandingTypesCheck tdecs type_decl_pat_fun collectEdgesTypeInTypeDec "type"