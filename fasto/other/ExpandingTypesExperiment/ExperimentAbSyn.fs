module ExperimentAbSyn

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