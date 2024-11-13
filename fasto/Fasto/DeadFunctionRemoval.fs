module DeadFunctionRemoval

open AbSyn
open CallGraph

let removeDeadFunction (prog : MonomorphizedProg) =
    let graph = callGraph prog
    let fdecs = match prog with
                | ([], fdecs) -> fdecs
                | _ -> failwith "Type Declarations not implemented for DeadFuntionRemoval."
    let alive (FunDec (fname, _, _, _, _, _)) =
        fname = "main" || calls "main" fname graph
    ([], List.filter alive fdecs)
