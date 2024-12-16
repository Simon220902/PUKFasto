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


type Node = FunName * TypeVar

type Edge = {
  Source: Node
  Destination: Node
  TypeArg: Type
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

let rec extractTpVars = function
        | V i -> [i]
        | C (_, tp_args) -> List.collect extractTpVars tp_args
let rec substituteTypeVar (tvmap : (TypeVar * Type)) call_tp =
    match call_tp with
    | V i -> if fst tvmap = i then snd tvmap else V i
    | C (cons_id, cons_tp_args) -> C (cons_id, (List.map (substituteTypeVar tvmap) cons_tp_args))

let rec substituteTypeVars (tp_args : Type list) call_tp =
    match call_tp with
    | V i -> tp_args.[i]
    | C (cons_id, cons_tp_args) -> C (cons_id, (List.map (substituteTypeVars tp_args) cons_tp_args))

let rec propagateTpArgs (path : Path) : (Node * Type) =
    match path with
    | [] -> failwith "cycle can't be empty"
    | e1::e2::t ->
        let tvmap = (snd e1.Destination, e1.TypeArg)
        propagateTpArgs ({e2 with TypeArg = substituteTypeVar tvmap (e2.TypeArg)}::t)
    | [e] -> (e.Destination, e.TypeArg)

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
    
let getCycles (prog : Prog) : (Node * Type list) list = // f<k> : {f<tp_args1>, f<tp_args2>, ..., f<tp_argsk>}
    let prog_graph =
        let nodes = 
            List.collect (fun (fname, arity, _) -> 
                List.init arity (fun i -> (fname, i))
            ) prog |> Set.ofList
        let edges =
            List.collect (fun (fname, arity, fcalls) ->
                List.collect (fun (call_fname, tp_args) ->
                    List.mapi (fun i tp_arg ->
                        let tp_params = extractTpVars tp_arg |> Set.ofList |> Set.toList
                        List.map (fun tp_param ->
                            {Source = (fname,tp_param) ; Destination = (call_fname, i); TypeArg = tp_arg}
                        ) tp_params
                    ) tp_args
                    |> List.concat
                ) fcalls
            ) prog |> Set.ofList
        {Nodes = nodes; Edges = edges}
    
    collectAllCyclesDFS prog_graph
    |> Set.map (fun cycle -> propagateTpArgs cycle)
    |> Set.fold (fun m (node, cycle) ->
            let previous_cycles = Map.tryFind node m |> Option.defaultValue []
            Map.add node (cycle::previous_cycles) m
        ) Map.empty
    |> Map.toList

// Expanding types check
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

let expandingTypesCheck prog : unit =
    let rec simple = function
        | C (_, tp_args) -> List.fold (fun b tp -> (simple tp) && b) true tp_args
        | V _ -> false
    let isTypeVar = function
        | V _ -> true
        | _ -> false

    let isInitiallyNotExpanding tp =
        (isTypeVar tp) || (simple tp)

    let findTypeVarGraph (tp_param : TypeVar) f_original_cycles : Set<TypeVar*TypeVar> = 
        List.fold (fun t_set tp ->
            let from_tp_vars = extractTpVars tp |> Set.ofList
            Set.fold (fun t_set from -> Set.add (from, tp_param) t_set) t_set from_tp_vars
        ) (Set.empty) f_original_cycles
        |> transitiveClosure

    let detectExpandingTypesInF ((fname, _), fcycles) : unit =
        List.iter (fun fcycle ->
            if not (isInitiallyNotExpanding fcycle)
            then raise (ExpandingTypeError fname)
        ) fcycles

    let all_cycles : (Node * Type list) list = getCycles prog 
    List.iter detectExpandingTypesInF all_cycles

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
let randomProg = generateProg 4 typeConsPool rng

// END OF SECTION GENERATED BY CHAT GPT

let propertyBasedTestProg (prog : Prog) : int =
    let prog' = funDecsAccessibleFromMain prog
    try
        expandingTypesCheck prog' |> ignore
        monomorphization ("main", []) prog' 10000 |> Set.count
    with
        | ExpandingTypeError msg -> 
            try
                monomorphization ("main", []) prog' 200 |> ignore
                failwithf "Expanding types detected for function %s but monomorphization was finite." msg 
            with
            | MonomorphizationError -> 0
            | Failure(msg) -> raise (Failure(msg))
        | MonomorphizationError -> 
             failwithf "No expanding types detected but monomorphization was infinite."
        | Failure(msg) -> raise (Failure(msg))

let rec runPropertyBasedTestingN (n : int) : unit =
    printfn "Running property based testing on %i random programs" n
    let mutable cnt_fails = 0
    let rng = Random()
    let typeConsPool = [("Int", 0); ("List", 1); ("Option", 1)] // Example type constructors
    let mutable max_number_funs = 0 
    let mutable max_prog = generateProg 4 typeConsPool rng  
    for i in [n .. -1 .. 1] do
        printf "\rTests to go: %d " i
        let randomProg = generateProg 4 typeConsPool rng    
        try
            let number_funs' = propertyBasedTestProg randomProg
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
    printfn "\nThe program with most functions after monomorphization was following with %i functions:\n%A" max_number_funs max_prog

[<EntryPoint>]
let main argv =
    runPropertyBasedTestingN 10000
    0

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