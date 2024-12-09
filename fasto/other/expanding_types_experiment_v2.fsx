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

type TypeVarGraph = Map<TypeVar, Set<TypeVar>>

let rec transitiveClosure (tpvar_graph : TypeVarGraph) : TypeVarGraph =
    let tpvar_graph' =
        Map.fold (fun m from_tp_var to_tp_vars ->
            let new_to_tp_vars =
                Set.fold (fun s to_tp_var ->
                    match Map.tryFind to_tp_var m with
                    | Some tp_vars -> (Set.union s tp_vars)
                    | None -> s
                ) Set.empty to_tp_vars
            let collected_set = (Set.union new_to_tp_vars to_tp_vars)
            Map.add from_tp_var collected_set m
        ) tpvar_graph tpvar_graph
    if tpvar_graph <> tpvar_graph' then transitiveClosure tpvar_graph'
    else tpvar_graph'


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

let expandingTypesCheck prog : unit =
    let rec simple  = function
        | C (_, tp_args) -> List.fold (fun b tp -> (simple tp) && b) true tp_args
        | V _ -> false

    let rec isTypeVar = function
        | V _ -> true
        | _ -> false

    let rec unknownSufficientCondition tp_var = function
        | C (_, tp_args) -> List.collect (unknownSufficientCondition tp_var) tp_args
        | V to_tp_var -> [to_tp_var]

    let isTypeNotExpanding tp = (isTypeVar tp) || (simple tp)

    let rec extractTpVars tp =
        match tp with
        | V i -> [i]
        | C (_, tp_args) -> List.collect extractTpVars tp_args

    let findTypeVarGraph f_original_cycles : TypeVarGraph = 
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

    let detectExpandingTypesInF (fname, f_original_cycles) : unit =
        let rec collectExpandingTypeMap fname fcycles conditions : Map<TypeVar, Set<TypeVar>> =
            let isCycleNonExpanding tp_args : bool = 
                List.fold (&&) true (List.map isTypeNotExpanding tp_args)
            match fcycles with
            | [] -> conditions
            | fcycle::fcycles' ->
                if isCycleNonExpanding fcycle then 
                    collectExpandingTypeMap fname fcycles' conditions
                else
                    let new_conditions =
                        List.mapi unknownSufficientCondition fcycle
                        |> List.map Set.ofList
                        |> List.mapi (fun i set -> (i, set))
                    let conditions' = 
                        List.fold (fun conditons' (tp_var, set) ->
                            let prev_set = Map.tryFind tp_var conditons' |> Option.defaultValue Set.empty
                            Map.add tp_var (Set.union set prev_set) conditons'
                        ) conditions new_conditions
                    collectExpandingTypeMap fname fcycles' conditions'
        let conditions = collectExpandingTypeMap fname f_original_cycles Map.empty
        let tpvar_graph = findTypeVarGraph f_original_cycles
        Map.iter (fun from tos ->
            match Map.tryFind from tpvar_graph with
            | Some tos_tpvar_graph when not (Set.isEmpty (Set.intersect tos tos_tpvar_graph)) -> 
                    failwithf "Function %s has expanding types!!!" fname
            | _ -> ()
        ) conditions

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
    printfn "Mono Fun calls:\n%s" (String.concat "\n" (List.map ppFunCall (Set.toList monofuncalls)))


// Filinski example:
let prog = [("main", 0, [("f", [C ("int", []); C ("int", [])])])
           ;("f", 2, [("f", [C ("int", []); C ("arr", [V 0])])])]
monoProg prog

// // Altered filinski example:
// let prog = [("main", 0, [("f", [C ("int", []); C ("int", [])])])
//            ;("f", 2, [("f", [V 1; C ("arr", [V 0])])])]
// monoProg prog


// Let pathological program
// type option<<'a>> = Some of 'a | None
// fun int expandingType<<'a>> ('a a) =
//     let _ = expandingType <<('a, 'a)>> ((a, a)) in 1
// fun int main() =
//     expandingType<<int>> (10)
// let pathologicalProg = [("expTp", 1, [("expTp", [C ("tuple", [V 0; V 0])])])
//                        ;("main", 0, [("expTp", [C ("int", [])])])]
// monoProg pathologicalProg
// fun int f<<'a,'b>>() = f<<int,['a]>>()