open System

exception ExpandingTypeError of string
exception MonomorphizationError

type TypeCons = string
type FunName = string
type Arity = int
type TypeVar = int
type Type = V of TypeVar // Type variable
          | C of TypeCons * (Type list) // Type constructor
type FunCall = FunName * (Type list)
type FunDec = FunName * Arity * (FunCall list)
type Prog = FunDec list

let rec ppType = function
    | V i -> sprintf "TpVar(%i)" i
    | C (cons, tp_args') ->
        if List.length tp_args' > 0 then sprintf "%s<<%s>>" cons (String.concat ", " (List.map (ppType) tp_args'))
        else cons
let ppFunCall (fname, tp_args) =
    sprintf "%s<<%s>>" fname (String.concat ", " (List.map (ppType) tp_args))

let ppFunDec (fname, arity, calls) =
    sprintf "%s<<%i>> = %s" fname arity (String.concat " | " (List.map ppFunCall calls))
let ppProg prog =
    String.concat "\n\n" (List.map ppFunDec prog)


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


// These functions collect all cycles:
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
  let cycles =
    Set.fold (fun cycles node ->
      DFSvisit graph (Set.empty) [] cycles node
    ) (Set.empty) graph.Nodes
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
    
    let allCycles = collectAllCyclesDFS progGraph
    // printfn "All cycles:%A" allCycles
    // printfn ""
    allCycles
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

let expandingTypesCheck prog : unit =
    let rec extractTpVars = function
        | V i -> [i]
        | C (_, tp_args) -> List.collect extractTpVars tp_args

    let rec simple = function
        | C (_, tp_args) -> List.fold (fun b tp -> (simple tp) && b) true tp_args
        | V _ -> false
    let isTypeVar = function
        | V _ -> true
        | _ -> false

    let isInitiallyNotExpanding tp =
        (isTypeVar tp) || (simple tp)

    let findTypeVarGraph f_original_cycles : Set<TypeVar*TypeVar> = 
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
        let rec collectSufficientConditions fname fcycles conditions : Set<TypeVar*TypeVar> =
            let isCycleNonExpanding tp_args : bool = 
                List.fold (&&) true (List.map isInitiallyNotExpanding tp_args)
            match fcycles with
            | [] -> conditions
            | fcycle::fcycles' ->
                if isCycleNonExpanding fcycle then 
                    collectSufficientConditions fname fcycles' conditions
                else
                    let new_conditions =
                        // let lst0 = List.mapi (fun i e -> (i,e)) fcycle
                        // let lst1 = List.map (fun (i, e) -> (i, extractTpVars e)) (List.filter (fun (i, e) -> not (isTypeVar e)) lst0)
                        // //|> List.mapi (fun f ts -> (f, ts))'
                        // lst1
                        // |> List.collect (fun (f, ts) -> List.map (fun t -> (f, t)) ts)
                        // |> Set.ofList
                        List.mapi (fun i e -> (i,e)) fcycle
                        |> List.filter (fun (i, e) -> not (isTypeVar e))
                        |> List.map (fun (i, e) -> (i, extractTpVars e))
                        |> List.collect (fun (f, ts) -> List.map (fun t -> (f, t)) ts)
                        |> Set.ofList
                    let conditions' = Set.union conditions new_conditions
                    collectSufficientConditions fname fcycles' conditions'
        // printfn "%A" (List.map (List.map (fun tp -> ppType tp)) f_original_cycles)
        let conditions = collectSufficientConditions fname f_original_cycles Set.empty
        // printfn "Conditions for %s: %A" fname conditions
        // printfn ""
        let tpvar_graph = findTypeVarGraph f_original_cycles
        // printfn "tpvar_graph for %s: %A" fname tpvar_graph
        // printfn ""
        if (Set.intersect conditions tpvar_graph) <> Set.empty then raise (ExpandingTypeError fname)
        else ()
        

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
            if (Set.count monofs) > 1000 then raise MonomorphizationError
            else monomorphizeFunCall (calls', monofs) fcall |> monomorphizeCalls
    monomorphizeCalls ([start_funcall], Set.empty)

// let monoProg prog =
//     expandingTypesCheck prog
//     let monofuncalls = monomorphization ("main", []) prog
//     // printfn "Mono Fun calls:\n%s" (String.concat "\n" (List.map ppFunCall (Set.toList monofuncalls)))
//     monofuncalls


// Filinski example:
// main<<0>> = {f<<int, int>>}
// f<<2>>    = {f<<int, [V0]>>}
let filinski_prog = [("main", 0, [("f", [C ("int", []); C ("int", [])])])
                    ;("f", 2, [("f", [C ("int", []); C ("arr", [V 0])])])]

// // Altered filinski example: (Which should fail)
// main<<0>> = {f<<int, int>>}
// f<<2>>    = {f<<V1, [V0]>>}
let altered_filinski_prog = [("main", 0, [("f", [C ("int", []); C ("int", [])])])
                            ;("f", 2, [("f", [V 1; C ("arr", [V 0])])])]

// Let pathological program
// main<<0>>  = {expTp<<int>>}
// expTp<<1>> = {expTp<<(V0, V0)>>}
let pathological_prog = [("expTp", 1, [("expTp", [C ("tuple", [V 0; V 0])])])
                        ;("main", 0, [("expTp", [C ("int", [])])])]

// let runTestPrograms =
//     try
//         printfn "Running Monomorphization on example 1:"
//         monoProg filinski_prog |> ignore
//         printfn "Pass: Example 1 was not flagged as having expanding types."
//     with
//         | Failure(msg) -> printfn "Fail: Example 1 does not have expanding types. Function flagged it as having it."
//     try
//         printfn "Running Monomorphization on example 2:"
//         monoProg altered_filinski_prog |> ignore
//         printfn "Fail: Expanding types in test Example 2 wasn't caught."
//     with
//         | Failure(msg) -> printfn "Pass: Expanding types in Example 2 was caught."
//     try
//         printfn "Running Monomorphization on example 3:"
//         monoProg pathological_prog |> ignore
//         printfn "Fail: Expanding types in test Example 3 wasn't caught."
//     with
//         | Failure(msg) -> printfn "Pass: Expanding types in Example 3 was caught."

// Filinski example 2:
// main<0> = f<int>
// f<1> = g<[V0]>
// g<1> = g<[int]>
// This example is good because here no matter what type parameters are used in g it doesn't really matter.
let my_prog =
    [("main", 0, [("f", [C ("int", [])])]);
     ("f", 1, [("g", [C ("array", [V 0])])]);
     ("g", 1, [("g", [C ("array", [C ("int", [])])])])]
// printfn "MONO:\n%A" (monomorphization ("main", []) my_prog)

// ====== PROPERTY BASED TESTING SECTION ======
// The functions for generating random programs were generated by ChatGPT. 
// // Helper function to generate a random type
let rec generateType (maxDepth: int) (arity: int) (typeConsPool: (TypeCons*Arity) list) (rng: Random) : Type =
    if maxDepth = 0 || rng.Next(2) = 0 then
        // Generate a type variable (V)
        V (rng.Next(arity))
    else
        // Generate a type constructor (C)
        let (typeCons, typeArity) = typeConsPool.[rng.Next(typeConsPool.Length)]
        let subTypes = List.init typeArity (fun _ -> generateType (maxDepth - 1) arity typeConsPool rng)
        C (typeCons, subTypes)

// Generate a 'main' FunDec
let generateMainFun (funDecs: FunDec list) (rng: Random) : FunDec =
    let funCalls =
        if funDecs.IsEmpty then []
        else
            // Make 'main' call a random subset of existing functions
            List.init (rng.Next(1, 4)) (fun _ ->
                let (funName, arity, _) = funDecs.[rng.Next(funDecs.Length)]
                let types = List.init arity (fun _ -> C ("Int", [])) // Use dummy type variables for simplicity
                (funName, types))
    ("main", 0, funCalls)

// Generate a random FunCall, safely handling empty funDecs
let generateFunCall (funDecs: FunDec list) (typeConsPool: (TypeCons*Arity) list) (rng: Random) (arity : Arity) : FunCall =
    if funDecs.IsEmpty then failwith "FunDecs should never be empty when generating the funcalls."
        // // Fallback case: dummy function call
        // let dummyFunName = "dummy"
        // let dummyTypes = List.init (rng.Next(1, 4)) (fun _ -> generateType 3 3 typeConsPool rng)
        // (dummyFunName, dummyTypes)
    else
        let (funName, farity, _) = funDecs.[rng.Next(funDecs.Length)]
        let types = List.init farity (fun _ -> generateType 1 arity typeConsPool rng)
        (funName, types)

// Generate a random FunDec

let generateFunDecWithoutCalls (existingFunNames: FunName list) (typeConsPool: (TypeCons*Arity) list) (rng: Random) : FunDec =
    let funName = "f" + string (List.length existingFunNames) // Ensure unique names
    let arity = rng.Next(1, 4) // Arity between 1 and 3
    (funName, arity, [])
    
let generateFunDec (funDecs: FunDec list) (typeConsPool: (TypeCons*Arity) list) (rng: Random) ((funName, arity, _) : FunDec) : FunDec =
    let numCalls = rng.Next(1, 4) // Number of FunCalls
    let funCalls =
            List.init numCalls (fun _ ->
                let (funName, farity, _) = funDecs.[rng.Next(funDecs.Length)]
                let types = List.init farity (fun _ -> generateType 3 arity typeConsPool rng) // Use dummy type variables for simplicity
                (funName, types))


            // List.init numCalls (fun _ ->
            //     generateFunCall funDecs typeConsPool rng arity)
    (funName, arity, funCalls)

// Generate a random Prog, ensuring a 'main' function
let generateProg (numFunctions: int) (typeConsPool: (TypeCons*Arity) list) (rng: Random) : Prog =
    let rec loop n existingFunDecs =
        if n = 0 then existingFunDecs
        else
            let newFunDec = generateFunDecWithoutCalls (List.map (fun (f, _, _) -> f) existingFunDecs) typeConsPool rng
            loop (n - 1) (newFunDec :: existingFunDecs)
    let funDecsWithoutCalls = loop (numFunctions - 1) []
    let funDecsWithCalls = List.map (generateFunDec funDecsWithoutCalls typeConsPool rng) funDecsWithoutCalls
    let mainFun = generateMainFun funDecsWithCalls rng
    mainFun :: funDecsWithCalls

// Example usage
let rng = Random()
let typeConsPool = [("Int", 0); ("List", 1); ("Option", 1)] // Example type constructors
let randomProg = generateProg 5 typeConsPool rng

// END OF SECTION GENERATED BY CHAT GPT

let propertyBasedTestProg (prog : Prog) : unit =
    let prog' = funDecsAccessibleFromMain prog
    try
        expandingTypesCheck prog' |> ignore
        monomorphization ("main", []) prog' |> ignore
        // printfn "No expanding types detected succesfully."
    with
        | ExpandingTypeError msg -> 
            try
                monomorphization ("main", []) prog' |> ignore
                failwithf "Expanding types detected for function %s but monomorphization was finite." msg 
            with
            | MonomorphizationError -> ()
                // printfn "Expanding types detected succesfully."
            | Failure(msg) -> raise (Failure(msg))
        | MonomorphizationError -> 
             failwithf "No expanding types detected but monomorphization was infinite."
        | Failure(msg) -> raise (Failure(msg))

let rec runPropertyBasedTestingN (n : int) : unit =
    if n % 10 = 0 then printfn "%i Tests to go" n
    if n > 0 then
        let rng = Random()
        let typeConsPool = [("Int", 0); ("List", 1); ("Option", 1)] // Example type constructors
        let randomProg = generateProg 5 typeConsPool rng    
        try
            propertyBasedTestProg randomProg
        with
            | Failure(msg) ->
                printfn "TESTING FAILED: %s" msg
                printfn "PROG NOT AVAILABLE FROM MAIN:\n%A" randomProg
                printfn "PROG AVAILABLE FROM MAIN:\n%A" (funDecsAccessibleFromMain randomProg)
        runPropertyBasedTestingN (n-1)
    else ()
// printfn "NOT AVAILABLE FROM MAIN:\n%s" (ppProg randomProg)
// printfn "AVAILABLE FROM MAIN:\n%s" (ppProg (funDecsAccessibleFromMain randomProg))
// propertyBasedTestProg randomProg
// runPropertyBasedTestingN 1000
runPropertyBasedTestingN 10



// main<<0>> = f1<<int, int>> | f2<<int, int, int>>

// f0<<3>> = f1<<TpVar(1), TpVar(0)>>

// f1<<2>> = f0<<arr<<TpVar(0)>>, TpVar(0), TpVar(1)>>

// f2<<3>> = f1<<opt<<arr<<opt<<TpVar(2)>>>>>>, arr<<TpVar(1)>>>>

// let prog = [("main",0, [("f1", [C ("int",[]) ; C ("int",[])])])
//             // ("main",0, [("f1", [C ("int",[]) ; C ("int",[])]) ; ("f2", [C ("int",[]) ; C ("int",[]) ; C ("int",[])])])
//            ;("f0", 3, [("f1", [V 1 ; V 0])])
//            ;("f1", 2, [("f0", [ C ("arr", [V 0]) ; V 0 ; V 1 ])])
//         //    ;("f2", 3, [("f1", [C ("opt", [C ("arr", [C ("opt", [V 2])])]) ; C ("arr", [V 1])])])
//            ;("f2", 3, [("f1", [C ("opt", [V 2]) ; C ("arr", [V 1])])])
//            ]

// f2<<2>> = f2<<TpVar(1), TpVar(0)>>
// f3<<2>> = f2<<Option<<List<<TpVar(1)>>>>, TpVar(1)>>
// main<<0>> = f3<<Int, Int>>
// let prog = [("f2", 2, [("f2", [V 1; V 0])]);
//             ("f3", 2, [("f2", [C ("Option", [C ("List", [V 1])]); V 1])]);
//             ("main", 0, [("f3", [C ("Int", []); C ("Int", [])])])]
// printfn "%s\n" (ppProg prog)
// propertyBasedTestProg prog