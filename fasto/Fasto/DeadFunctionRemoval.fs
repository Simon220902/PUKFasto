module DeadFunctionRemoval

open AbSyn
open CallGraph

let removeDeadFunction (prog : MonomorphizedProg) =
    let graph = callGraph prog
    let (tdecs, fdecs) = prog
    let alive (FunDec (fname, _, _, _, _, _)) =
        fname = "main" || calls "main" fname graph
    (tdecs, List.filter alive fdecs)
