module ExpandingTypesCheckOld

open AbSyn

exception ExpandingTypeError of string

type TypeCons = string
type FunName = string
type Arity = int
type ETCTypeVar = int
type ETCType = GType<int>
type FunCall = FunName * (Type list)

type Edge<'T , 'Z> when 'T: comparison and 'Z: comparison = {
  Source: 'T
  Destination: 'T
  TypeArgs: GType<'Z> list
}

type Graph<'T, 'Z> when 'T: comparison and 'Z: comparison = {
  Nodes: Set<'T>
  Edges: Set<Edge<'T, 'Z>>
}

type ATNode = FunName * List<TypeParam>

type ATEdge = Edge<ATNode, string>

type ATGraph = Graph<ATNode, string>

type ATPath = List<ATEdge>

type ATNodeMap = Map<FunName, ATNode>

type ETCNode = FunName 
type ETCEdge = Edge<ETCNode, int>

type ETCGraph = Graph<ETCNode, int>

type ETCPath = List<ETCEdge>

// These functions collect all cycles:
let rec DFSvisit  (graph : ETCGraph) 
                  (visited : Set<ETCNode>) 
                  (cur_path : ETCPath) 
                  (cycles : Set<ETCPath>) 
                  (node : ETCNode) 
                  : Set<ETCPath> =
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

let rec collectAllCyclesDFS (graph : ETCGraph) : Set<ETCPath> =
    Set.fold (fun cycles node ->
        DFSvisit graph (Set.empty) [] cycles node
    ) (Set.empty) graph.Nodes


let rec substituteTypeVars (tp_args : ETCType list) call_tp =
    match call_tp with
    | Base btp -> Base btp
    | Array tp' -> Array (substituteTypeVars tp_args tp')
    | Tuple tps' -> Tuple (List.map (substituteTypeVars tp_args) tps')
    | TypeVar i -> tp_args.[i]
    | TypeId (tp_id, cons_tp_args) -> TypeId (tp_id, (List.map (substituteTypeVars tp_args) cons_tp_args))

let rec propagateTpArgs (path : ETCPath) : (FunName * (ETCType list)) =
    match path with
    | [] -> failwith "cycle can't be empty"
    | e1::e2::t ->
        propagateTpArgs ({e2 with TypeArgs = List.map (substituteTypeVars e1.TypeArgs) e2.TypeArgs}::t)
    | [e] -> (e.Destination, e.TypeArgs)

let getCycles (prog_graph : ETCGraph) : (FunName*((ETCType list)list)) list = // f<k> : {f<tp_args1>, f<tp_args2>, ..., f<tp_argsk>}
    collectAllCyclesDFS prog_graph
    |> Set.map (fun cycle -> propagateTpArgs cycle)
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

let rec extractTpVars = function
    | Base _ -> []
    | Array tp -> extractTpVars tp
    | TypeId (_, tps)
    | Tuple tps -> List.collect extractTpVars tps
    | TypeVar i -> [i]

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

let findTypeVarGraph f_original_cycles : Set<ETCTypeVar*ETCTypeVar> = 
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
    let rec collectSufficientConditions fname fcycles conditions : Set<ETCTypeVar*ETCTypeVar> =
        let isCycleNonExpanding tp_args : bool = 
            List.fold (&&) true (List.map isInitiallyNotExpanding tp_args)
        match fcycles with
        | [] -> conditions
        | fcycle::fcycles' ->
            if isCycleNonExpanding fcycle then 
                collectSufficientConditions fname fcycles' conditions
            else
                let new_conditions =
                    List.mapi (fun i e -> (i,e)) fcycle
                    |> List.filter (fun (i, e) -> not (isTypeVar e))
                    |> List.map (fun (i, e) -> (i, extractTpVars e))
                    |> List.collect (fun (f, ts) -> List.map (fun t -> (f, t)) ts)
                    |> Set.ofList
                let conditions' = Set.union conditions new_conditions
                collectSufficientConditions fname fcycles' conditions'
    let conditions = collectSufficientConditions fname f_original_cycles Set.empty
    let tpvar_graph = findTypeVarGraph f_original_cycles
    if (Set.intersect conditions tpvar_graph) <> Set.empty then raise (ExpandingTypeError (sprintf "%s" fname))
    else ()

let addEdgeToGraph (src_node : ATNode) 
                   (node_map : ATNodeMap) 
                   (fname : FunName) 
                   (tp_args_opt : Option<List<AbsType>>) 
                   (graph : ATGraph)
                   : ATGraph =
  match fname with
  | "chr" | "ord" -> graph
  | _ -> 
    let edge = { Source      = src_node; 
                 Destination = Map.find fname node_map;
                 TypeArgs    = Option.defaultValue [] tp_args_opt }
    { graph with Edges = Set.add edge (graph.Edges) }

let rec expandingTypesCheckExp (src_node : ATNode) (node_map : ATNodeMap) (e : TypedExp) (graph : ATGraph) : ATGraph =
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

and expandingTypesCheckFunArg (src_node : ATNode) (node_map : ATNodeMap) (farg : TypedFunArg) (graph : ATGraph) : ATGraph =
  match farg with
  | FunName (fname, tp_args_opt) -> addEdgeToGraph src_node node_map fname tp_args_opt graph
  | Lambda (rettype, parms, body, p) -> expandingTypesCheckExp src_node node_map body graph

let rec absTypeToETCType (tvtab : Map<TypeParam, int>) (abstp : AbsType) : ETCType =
  match abstp with
  | Base btp -> Base btp
  | Tuple abstps -> Tuple (List.map (absTypeToETCType tvtab) abstps)
  | Array abstp -> Array (absTypeToETCType tvtab abstp)
  | TypeVar s -> 
    match SymTab.lookup s tvtab with
    | Some i -> TypeVar i
    | None -> failwith (sprintf "TYPEVAR '%s NOT PRESENT IN tvtab." s)
  | TypeId (tp_id, abstp_args) -> TypeId (tp_id, List.map (absTypeToETCType tvtab) abstp_args)

let makeTvTab tp_parms =
   SymTab.fromList (List.zip tp_parms (List.mapi (fun i _ -> i) tp_parms))

let convertEdge (at_edge : ATEdge) : ETCEdge = 
    let tvtab = makeTvTab (snd at_edge.Source)
    {
        Source = fst at_edge.Source;
        Destination = fst at_edge.Destination;
        TypeArgs = List.map (absTypeToETCType tvtab) at_edge.TypeArgs;
    }

let convertGraph (abstype_prog_graph : ATGraph) : ETCGraph = 
    {
        Nodes = Set.map fst abstype_prog_graph.Nodes;
        Edges = Set.map convertEdge abstype_prog_graph.Edges;
    }

let collectGraphTypeInTypeDec (src_node : ATNode) (node_map : ATNodeMap) (tp_in_tp_dec : TypeInTypeDec<AbsType>) (graph : ATGraph) : ATGraph =
    let rec collectSumTypes graph = function
        | Base _ -> graph
        | Array tp -> collectSumTypes graph tp
        | TypeId (tp_id, tps) ->
            let graph' =
                 addEdgeToGraph src_node node_map tp_id (Some tps) graph
            List.fold collectSumTypes graph tps
        | Tuple tps -> List.fold collectSumTypes graph tps
        | TypeVar _ -> graph

    match tp_in_tp_dec with
    | Alias _ -> failwith "No Alias' after TypeCheck."
    | Sum cons_tp_opt_list ->
        List.fold (fun graph (cons, tp_opt) ->     
            match tp_opt with
            | Some tp -> collectSumTypes graph tp
            | None -> graph
        ) graph cons_tp_opt_list

let expandingTypesCheckProg prog : unit =
    //Check functions for expanding types
    let (abstype_src_nodes, abstype_bodys) = 
        snd prog 
        |> List.map (fun (FunDec (fname, tp_parms, _, _, body, _)) -> ((fname, tp_parms), body))
        |> List.unzip

    let node_map = Map.ofList (List.zip (List.map fst abstype_src_nodes) abstype_src_nodes)

    let abstype_prog_graph =
        List.fold2 (fun graph' src_node body -> 
            expandingTypesCheckExp src_node node_map body graph'
        ) { Nodes = Set.ofList abstype_src_nodes; Edges = Set.empty } abstype_src_nodes abstype_bodys

    let prog_graph = convertGraph abstype_prog_graph
    let all_cycles : (FunName * (ETCType list list)) list = getCycles prog_graph 
    try
        List.iter detectExpandingTypesInF all_cycles
    with
        | ExpandingTypeError(funname) -> failwithf "Expanding types detected for the function %s." funname

    //Check type declerations for expanding types
    let (abstype_src_nodes, tp_in_tpdecs) = 
        fst prog 
        |> List.map (fun (tp_name, (tp_params, tp_in_tpdec)) -> ((tp_name, tp_params), tp_in_tpdec))
        |> List.unzip

    let node_map = Map.ofList (List.zip (List.map fst abstype_src_nodes) abstype_src_nodes)

    let abstype_prog_graph = 
        List.fold2 (fun graph' src_node tp_in_tpdec -> 
            collectGraphTypeInTypeDec src_node node_map tp_in_tpdec graph'
        ) { Nodes = Set.ofList abstype_src_nodes; Edges = Set.empty } abstype_src_nodes tp_in_tpdecs
    let prog_graph = convertGraph abstype_prog_graph
    let all_cycles : (FunName * (ETCType list list)) list = getCycles prog_graph 
    try
        List.iter detectExpandingTypesInF all_cycles
    with
        | ExpandingTypeError(typename) -> failwithf "Expanding types detected for the type %s." typename