module ExpandingTypesExperimentMain

open System
open ExperimentAbSyn
open ExperimentProgGenerator
exception ExpandingTypeError of string
exception MonomorphizationError

type Node = FunName * TypeVar

type Edge = {
  Source: Node
  Destination: Node
  NestedTypeArg: bool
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

let rec simple = function
    | C (_, tp_args) -> List.fold (fun b tp -> (simple tp) && b) true tp_args
    | V _ -> false

let isTypeVar = function
    | V _ -> true
    | _ -> false

let rec extractTpVars = function
        | V i -> [i]
        | C (_, tp_args) -> List.collect extractTpVars tp_args

let rec substituteTypeVars (tp_args : Type list) call_tp =
    match call_tp with
    | V i -> tp_args.[i]
    | C (cons_id, cons_tp_args) -> C (cons_id, (List.map (substituteTypeVars tp_args) cons_tp_args))
    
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
                    let is_type_arg_tp_var = isTypeVar tp_arg
                    List.map (fun tp_param ->
                        {Source = (fname,tp_param) ; Destination = (call_fname, i); NestedTypeArg =(not is_type_arg_tp_var)}
                    ) tp_params
                ) tp_args
                |> List.concat
            ) fcalls
        ) prog |> Set.ofList
    {Nodes = nodes; Edges = edges}

let expandingTypesCheck prog : unit =    
    let detectExpandingTypesInF path : unit =
        List.iter (fun edge ->
            if edge.NestedTypeArg
            then raise (ExpandingTypeError (fst edge.Source))
        ) path

    let graph = collectGraph prog
    let all_cycles : Set<Path> = collectAllCyclesDFS graph 
    Set.iter detectExpandingTypesInF all_cycles

// PROPERTY BASED TESTING BELOW

let monomorphization start_funcall prog limit : Set<FunCall> =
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
            if (Set.count monofs) > limit then raise MonomorphizationError
            else monomorphizeFunCall (calls', monofs) fcall |> monomorphizeCalls
    monomorphizeCalls ([start_funcall], Set.empty)

let funDecsAccessibleFromMain prog =
    let rec helper seen (fname, _, calls) : Set<FunName> =
        List.fold (fun seen (fname, _) ->
            if not (Set.contains fname seen) then
                let seen' = Set.add fname seen
                let fundec = List.find (fun (fname', _,_) -> fname' = fname) prog
                helper seen' fundec
            else seen
        ) (Set.add fname seen) calls

    let main_fun_dec = 
        match List.tryFind (fun (fname, _, _) -> fname = "main") prog with
        | Some fun_dec -> fun_dec
        | None -> failwith "main not in prog."
    
    let fnames = helper (Set.empty) main_fun_dec
    Set.map (fun fname -> List.find (fun (fname', _, _) -> fname' = fname) prog) fnames
    |> Set.toList

let propertyBasedTestProg (prog : Prog) (limit : int) : int =
    let prog' = funDecsAccessibleFromMain prog
    try
        expandingTypesCheck prog' |> ignore
        monomorphization ("main", []) prog' 100000 |> Set.count
    with
        | ExpandingTypeError msg -> 
            try
                monomorphization ("main", []) prog' limit |> ignore
                failwithf "Expanding types detected for function %s but monomorphization was finite." msg 
            with
            | MonomorphizationError -> -1
            | Failure(msg) -> raise (Failure(msg))
        | MonomorphizationError -> 
             failwithf "No expanding types detected but monomorphization was infinite."
        | Failure(msg) -> raise (Failure(msg))

let rec runPropertyBasedTestingN    (n : int) 
                                    (limit : int) 
                                    (numFunctions: int) 
                                    (max_arity : int) 
                                    (max_fcalls : int) : unit =
    printfn "Running property based testing on %i random programs. Assuming unmonomorphizable after %i monomorphized functions." n limit
    printfn "Random programs have at most %i function declarations and functions have at most an arity of %i and at most %i function calls per function." numFunctions max_arity max_fcalls
    let mutable cnt_fails = 0
    let rng = Random()
    let typeConsPool = [("Int", 0); ("List", 1); ("Option", 1)] // Example type constructors
    let mutable count_number_funs = 0
    let mutable count_number_valid_progs = 0
    let mutable max_number_funs = 0 
    let mutable max_prog = generateProg numFunctions max_arity max_fcalls typeConsPool rng  
    for i in [n .. -1 .. 1] do
        printf "\rTests to go: %d " i
        let randomProg = generateProg numFunctions max_arity max_fcalls typeConsPool rng   
        try
            let number_funs' = 
                propertyBasedTestProg randomProg limit
            if number_funs' > 0 then
                count_number_valid_progs <- count_number_valid_progs + 1
                count_number_funs <- count_number_funs + number_funs'
                if number_funs' > max_number_funs then
                    max_prog <- randomProg
                    max_number_funs <- number_funs'
        with
        | Failure(msg) ->
            printfn "TESTING FAILED: %s" msg
            printfn "PROG NOT AVAILABLE FROM MAIN:\n%A" randomProg
            printfn "PROG AVAILABLE FROM MAIN:\n%A" (funDecsAccessibleFromMain randomProg)
            cnt_fails <- cnt_fails + 1
    printfn "\rTests to go: 0 "
    printfn "Number of failed tests: %i" cnt_fails
    printfn "\nThe average number of functions after monomorphization was %i" (count_number_funs/count_number_valid_progs)
    printfn "\nThe program with most functions after monomorphization was following with %i functions:\n%A\n" max_number_funs max_prog

[<EntryPoint>]
let main argv =
    runPropertyBasedTestingN 1000000 80 4 4 4
    printfn "---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------"
    runPropertyBasedTestingN 10000 200 4 8 4
    0