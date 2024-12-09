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


type Node = FunName * Arity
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
    | [e] -> (fst e.Destination, e.TypeArgs)

let getCycles (prog : Prog) : (FunName*((Type list)list)) list = // f<k> : {f<tp_args1>, f<tp_args2>, ..., f<tp_argsk>}
    let progGraph =
        let nodes = List.map (fun (fname, arity, _) -> (fname, arity)) prog |> Set.ofList
        let edges =
            List.collect (fun (fname, arity, fcalls) ->
                List.map (fun (call_fname, tp_args) ->
                    let (_, call_arity, _) = List.find (fun (fn', _, _) -> fn'=call_fname) prog
                    {Source = (fname, arity); Destination = (call_fname, call_arity); TypeArgs = tp_args}
                ) fcalls
            ) prog |> Set.ofList
        {Nodes = nodes; Edges = edges}
    
    collectAllCyclesDFS progGraph
    |>
    Set.map (fun cycle ->
            List.rev cycle
            |> propagateTpArgs
        )
    |> Set.fold (fun m (fname, cycle) ->
            match Map.tryFind fname m with
            | Some l ->  Map.add fname (cycle::l) m
            | None -> Map.add fname [cycle] m
        ) Map.empty
    |> Map.toList




let expandingTypesCheck prog : Prog =
    let rec simple = function
        | C (_, tp_args) -> List.fold (fun b tp -> (simple tp) && b) true tp_args
        | V _ -> false
    let rec isTypeVar = function
        | V _ -> true
        | _ -> false
    let rec complex tp_var = function
        | C (_, tp_args) -> List.fold (fun b tp -> (complex tp_var tp) || b) false tp_args
        | V tp_var' when tp_var' = tp_var -> true
        | V _ -> false
    let isTypeNotExpanding tp = (isTypeVar tp) || (simple tp)
    let isTypeExpanding tp_var tp = complex tp_var tp
    let cycles : (FunName*((Type list)list)) list = getCycles prog // f<k> : {f<tp_args1>, f<tp_args2>, ..., f<tp_argsk>}

    let goThroughCycles all_cycles : unit =
        let rec goThroughFCycles (fname, f_original_cycles) fcycles : unit =
            let goThroughOneCycle tp_args : ExpandingTypeState =
                if List.fold (&&) true (List.map isTypeNotExpanding tp_args) then NotExpanding
                elif List.fold (||) false (List.mapi isTypeExpanding tp_args) then Expanding
                else Unknown
            match fcycles with
            | [] -> ()
            | fcycle::fcycles' ->
                printfn "CHECKING FCYCLE: %A" fcycle
                match goThroughOneCycle fcycle with
                | Expanding -> failwith (sprintf "Function %s is expanding." fname)
                | NotExpanding -> goThroughFCycles (fname, f_original_cycles) fcycles'
                | Unknown ->
                    let new_fcycles = List.map (List.map (substituteTypeVars fcycle)) f_original_cycles |> Set.ofList |> Set.toList |> List.filter (fun fcycle -> List.contains fcycle fcycles')
                    goThroughFCycles (fname, f_original_cycles) (fcycles'@new_fcycles)
        List.iter (fun (fname, fcycles) -> goThroughFCycles (fname, fcycles) fcycles) all_cycles
    goThroughCycles cycles |> ignore
    prog

let expandingTypesCheck2 prog : Prog =
    let rec simple = function
        | C (_, tp_args) -> List.fold (fun b tp -> (simple tp) && b) true tp_args
        | V _ -> false
    let rec isTypeVar = function
        | V _ -> true
        | _ -> false
    let rec complex tp_var = function
        | C (_, tp_args) -> List.fold (fun b tp -> (complex tp_var tp) || b) false tp_args
        | V tp_var' when tp_var' = tp_var -> true
        | V to_tp_var -> false // (tp_var, to_tp_var)
    let rec unknownSufficientCondition tp_var = function
        | C (_, tp_args) -> List.collect (unknownSufficientCondition tp_var) tp_args
        | V tp_var' when tp_var' = tp_var -> failwith "This should have been caught in complex"
        | V to_tp_var -> [to_tp_var] // (tp_var, to_tp_var)
    let isTypeNotExpanding tp = (isTypeVar tp) || (simple tp)
    let isTypeExpanding tp_var tp = complex tp_var tp
    let cycles : (FunName*((Type list)list)) list = getCycles prog // f<k> : {f<tp_args1>, f<tp_args2>, ..., f<tp_argsk>}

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

    let goThroughCycles all_cycles : bool =
        let goThroughFCycles (fname, f_original_cycles) : bool =
            let rec goThroughFCycles (fname, f_original_cycles) fcycles neccessary_conds : Map<TypeVar, Set<TypeVar>> =
                let goThroughOneCycle tp_args : ExpandingTypeState =
                    if List.fold (&&) true (List.map isTypeNotExpanding tp_args) then NotExpanding
                    elif List.fold (||) false (List.mapi isTypeExpanding tp_args) then Expanding
                    else Unknown
                match fcycles with
                | [] -> neccessary_conds
                | fcycle::fcycles' ->
                    printfn "CHECKING FCYCLE: %A" fcycle
                    match goThroughOneCycle fcycle with
                    | Expanding -> failwith (sprintf "Function %s is expanding." fname)
                    | NotExpanding -> goThroughFCycles (fname, f_original_cycles) fcycles' neccessary_conds
                    | Unknown ->
                        let neccessary_conds' = List.mapi (fun i tp -> (i, Set.ofList (unknownSufficientCondition i tp))) fcycle |> Map.ofList
                        goThroughFCycles (fname, f_original_cycles) fcycles' neccessary_conds'
                        // let new_fcycles = List.map (List.map (substituteTypeVars fcycle)) f_original_cycles |> Set.ofList |> Set.toList |> List.filter (fun fcycle -> List.contains fcycle fcycles')
                        // goThroughFCycles (fname, f_original_cycles) (fcycles'@new_fcycles)
            let n_conds = goThroughFCycles (fname, f_original_cycles) f_original_cycles Map.empty
            let tpvar_graph = findTypeVarGraph f_original_cycles
            printfn "TPVARGRAPH TRANSITIVE CLOSURE: \n %A" tpvar_graph
            Map.fold (fun b from tos ->
                (match Map.tryFind from tpvar_graph with
                | Some tos_tpvar_graph -> Set.intersect tos tos_tpvar_graph = Set.empty
                | None -> true)
                && b
            ) true n_conds

        List.map goThroughFCycles all_cycles
        |> List.fold (&&) true
    if goThroughCycles cycles then prog
    else failwith "ERROR"  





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
    let monofuncalls = expandingTypesCheck2 prog |> monomorphization ("main", [])
    printfn "Mono Fun calls:\n%s" (String.concat "\n" (List.map ppFunCall (Set.toList monofuncalls)))


// Filinski example:
// let prog = [("main", 0, [("f", [C ("int", []); C ("int", [])])])
//            ;("f", 2, [("f", [C ("int", []); C ("arr", [V 0])])])]
// monoProg prog

// Altered filinski example:
let prog = [("main", 0, [("f", [C ("int", []); C ("int", [])])])
           ;("f", 2, [("f", [V 1; C ("arr", [V 0])])])]
monoProg prog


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