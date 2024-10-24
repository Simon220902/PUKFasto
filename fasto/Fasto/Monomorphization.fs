module Monomorphization

open AbSyn

let monomorphizeProg (prog : TypedProg) : MonomorphizedProg =
  failwith "Monompization not yet implemented."

(*
Plan for monomorphization:
Make a function table of all abstract functions.
Go through each call to functions and replace them with PROPER TYPES.
This also requires retyping of expressions but that should be "relatively" simple match replace.
*)