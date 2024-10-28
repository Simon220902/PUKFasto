(* A polymorphic symbol table. *)

module SymTab

open System

(*
A symbol table is just a list of tuples identifiers and values. This allows for
easy shadowing, as a shadowing binding can be quickly placed at the head of the
list.
*)
type SymTab<'a> = Map<string, 'a>

let empty () = Map.empty

let rec lookup n tab = Map.tryFind n tab

let bind n i tab = Map.add n i tab

let remove n tab = Map.remove n tab

let removeMany ns tab = List.fold (fun tab n -> Map.remove n tab) tab ns

let combine tab1 tab2 = Map.ofList ((Map.toList tab1) @ (Map.toList tab2))

let fromList l = Map.ofList l

let toList tab = Map.toList tab
