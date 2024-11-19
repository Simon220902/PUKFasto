module  AbSyn
open System
(*
 Types and utilities for the abstract syntax tree (AbSyn) of Fasto.
 Fasto er et funktionelt array-sprog til oversættelse, F-A-S-T-O.
 Fasto er også et spansk ord, der betyder "pomp" eller "pragt".
 Derfor skal vi programmere en "pragtfuld" oversætter for Fasto.

 The abstract syntax of a (Fasto) program is a representation of the (Fasto)
 program in terms of a data type in another programming language (F#).

 Some expressions in Fasto (e.g. array constants, indexing operations, map,
 reduce) are implicitly typed, their types are not explicitly stated in the
 program text. Their types are infered at run-time by an interpreter, or at
 compile-time by a type-checker.

 In support of this, this module defines type-parameterized datatypes for
 expressions "Exp<'T>", let declarations "Dec<'T>", function arguments
 "FunArg<'T>", function declaration "FunDec<'T>", and program "Prog<'T>".
 These datatypes are instantiated over the "unit" and "Type" types to provide
 an abstract syntax tree without type information, e.g., "UntypedProg = Prog<unit>",
 and another abstract syntax tree in which the inferred type information
 is made explicit in the representation "TypedProg = Prog<Type>".

 For example:
 - interpretation uses the untyped version "TypedProg",
 - the type checking phase receives as input an untype program ("UntypedProg")
   and produces a typed program ("TypedProg")
 - the other compiler phases work on the typed program.

 Note that semantically we use two different AbSyns, but we avoid code duplication
 by means of the afore-mentioned type parameterization.

 Also our AbSyn stores not just the program structure, but also the positions of
 the program substructures in the original program text. This is useful for
 reporting errors at later passes of the compiler, e.g. type errors.

 This module also provides pretty printing functionality, printing a valid Fasto
 program given its abstract syntax. "pp" is used in this module as a shorthand
 for "prettyPrint".
*)

(*** Helper Functions ***)
let toCString (s : string) : string =
    let escape c =
        match c with
            | '\\' -> "\\\\"
            | '"'  -> "\\\""
            | '\n' -> "\\n"
            | '\t' -> "\\t"
            | _    -> System.String.Concat [c]
    String.collect escape s

// Doesn't actually support all escapes.  Too badefacilliteter.
let fromCString (s : string) : string =
    let rec unescape l: char list =
        match l with
            | []                -> []
            | '\\' :: 'n' :: l' -> '\n' :: unescape l'
            | '\\' :: 't' :: l' -> '\t' :: unescape l'
            | '\\' :: c   :: l' -> c    :: unescape l'
            | c           :: l' -> c    :: unescape l'
    Seq.toList s |> unescape |> System.String.Concat

(* position: (line, column) *)
type Position = int * int
exception MyError of string * Position
let printWarning s =
  printfn "WARNING: %s." s

let printWarningPos s pos =
  let (line, col) = pos
  printfn "WARNING: %s at line %d, column %d" s line col

type BaseType =
    Int
  | Char
  | Bool

type GType<'V> =
    Base of BaseType
  | Tuple of (GType<'V> list)
  | Array of GType<'V>
  | TypeVar of 'V
  | TypeId of string * GType<'V> list // Type Arguments (For sum-type)
  | Sum of (((string * (GType<'V> option)) list)) // The type parameterized GType option is an experiment.
   //       REMOVE STRING LIST OPTION.

type AbsType = GType<string>
type empty = Empty of empty
type Type = GType<empty>
type Untype = Unit | Type of AbsType

type TypeParam = string
type TypeDec<'T>  = string*((TypeParam list)*'T)

let untypeToAbsType (untp : Untype) pos : AbsType =
  match untp with
  | Unit -> raise (MyError("Untype was expected to be Type of AbsType but was Unit. This should not be possible after parsing.", pos))
  | Type abstp -> abstp

let rec impossible ((Empty e) : empty) : 'a = impossible e

type Value =
    IntVal   of int
  | BoolVal  of bool
  | CharVal  of char
  | ArrayVal of Value list * Type     (* Type corresponds to the element-type of the array *)
  | TupleVal of Value list
  | SumVal   of string * (Value option) * Type (* Type coresponds to the actual Type of the value. *)
                                               (* Eg. An option<<int>> value of None would be SumVal ("None", None, TypeId ("option", Some [Base Int])) *)

type Pat =
    Wildcard
  // | ConstantPat of Value // Wait until we introduce proper errors in pattern matching
  | Variable of string
  | TuplePat of Pat list
  // | SUMTYPE SOMETHING

let extractNamesFromPattern (pat : Pat) : string list =
  let rec extractNamesFromPatternHelper lst pat =
    match pat with
      Wildcard -> lst
    | Variable id -> id::lst
    | TuplePat pats -> List.fold extractNamesFromPatternHelper lst pats
  extractNamesFromPatternHelper [] pat

(* Indentifies value types (for type checking) *)
let rec valueType = function
  | (IntVal _)         -> Base Int
  | (BoolVal _)        -> Base Bool
  | (CharVal _)        -> Base Char
  | (ArrayVal (_,tp))  -> Array tp
  | (TupleVal vals)    -> Tuple (List.map valueType vals)
  | SumVal (_, _, tp) -> tp

(* pretty printing types *)
let ppBaseType = function
  | Int      -> "int"
  | Char     -> "char"
  | Bool     -> "bool"

let rec ppGType (ppV : 'V -> string) (t : GType<'V>) =
  match t with
  | Base btp      -> ppBaseType btp
  | Array tp -> "[" + (ppGType ppV tp) + "]"
  | Tuple tps -> "(" + String.concat ", " (List.map (ppGType ppV) tps) + ")"
  | TypeVar v -> ppV v
  | TypeId (id, []) -> id
  | TypeId (id, tps) -> id + "<<" + (String.concat ", " (List.map (ppGType ppV) tps)) + ">>"
  | Sum _ -> failwith "There is no rules in the parser for actually creating it as a type but only as a type declaration." // There is currently no way to parse a nominal Sum type?

let ppType = ppGType impossible
  // function
  // | Base btp      -> ppBaseType btp
  // | Array tp -> "[" + ppType tp + "]"
  // | Tuple tps -> "(" + String.concat ", " (List.map ppType tps) + ")"
  // | TypeVar c -> $"'{c}"
  // | _ -> failwith "New types are not implemented yet"
  
let ppAbsType = ppGType (sprintf "'%s")
let ppUntype = function
  | Unit -> "()"
  | Type abstp -> ppAbsType abstp
  // function
  // | AbsBase btp -> ppBaseType btp
  // | AbsArray tp -> "[" + ppAbsType tp + "]"
  // | AbsTuple tps -> "(" + String.concat ", " (List.map ppAbsType tps) + ")"
  // | TypeVar s -> "'" + s

(* Parameter declaration *)
type Param<'T> =
  Param of Pat * 'T

type Exp<'T> =
    Constant  of Value * Position
  | StringLit of string * Position
  | ArrayLit  of Exp<'T> list * 'T * Position
  | TupleLit  of Exp<'T> list * 'T * Position
  | SumLit    of string * (AbsType list) option * Exp<'T> option * Position // Constructor<<type-arguments>> (Value option)
  | Var   of string * Position
  | Plus  of Exp<'T> * Exp<'T> * Position
  | Minus of Exp<'T> * Exp<'T> * Position
  | Equal of Exp<'T> * Exp<'T> * 'T * Position
  | Less  of Exp<'T> * Exp<'T> * Position
  | If    of Exp<'T> * Exp<'T> * Exp<'T> * Position
  | Apply of string * (AbsType list) option * (Exp<'T> * 'T) list * Position
  | Let of Pat * Exp<'T> * 'T * Exp<'T> * Position // First 'T is the type of the expression being bound.
  | Index of Exp<'T> * Exp<'T> * 'T * Position // First Exp<'T> is the expression for the array and the second is the expression for the index.
  | TupleEntry of Exp<'T> * 'T * int * Position // 'T is the type of the tuple 

  (* dirty I/O *)
  // | Read  of Type * Position
  | Read  of BaseType * Position
  | Write of ((Exp<'T> * 'T) list) * Position

  (* Project implementations *)
  | Times  of Exp<'T> * Exp<'T> * Position
  | Divide of Exp<'T> * Exp<'T> * Position
  | Negate of Exp<'T> * Position
  | And of Exp<'T> * Exp<'T> * Position
  | Or  of Exp<'T> * Exp<'T> * Position
  | Not of Exp<'T> * Position

  (* Array constructors/combinators implementations *)
  | Length of Exp<'T> * 'T * Position
  | Iota   of Exp<'T> * Position

  (* map (f, array)
      the first 'T corresponds to the mapped array element type,
       which is the same as the f's input type;
      the second 'T corresponds to the result-array element type,
       which is the same as the f's result type.
  *)
  | Map    of  FunArg<'T> * Exp<'T> * 'T * 'T * Position

  (* reduce (f, acc, array)
      the 'T argument corresponds to the array element type,
      which is the same as the f's result type.
  *)
  | Reduce of FunArg<'T> * Exp<'T> * Exp<'T> * 'T * Position

  (* replicate(n, a); the 'T argument is the type of the
     the second expression (i.e., a's type)
  *)
  | Replicate of Exp<'T> * Exp<'T> * 'T * Position

  (* filter (p, array)
      p is a predicate, i.e., a function of type alpha -> bool
      the 'T argument corresponds to the array element type,
       which is the same as the f's input type (alpha);
  *)
  | Filter of FunArg<'T> * Exp<'T> * 'T * Position

  (* scan (f, acc, array); the 'T argument is as in reduce's case *)
  | Scan   of FunArg<'T> * Exp<'T> * Exp<'T> * 'T * Position

and FunArg<'T> =
    FunName of string * (AbsType list) option
  | Lambda of 'T * Param<'T> list * Exp<'T> * Position

(* A function declaration is a tuple of:
(i) function name,
(ii) list of type variables used,
(iii) return type,
(iv) formal arguments names & types,
(v) function's body,
(vi) Position. *)
type FunDec<'T> =
  FunDec of string * string list * 'T * Param<'T> list * Exp<'T> * Position

// type TypeDec =
//     Alias of AbsType * Position
//   | SumType of (string list) option * (((string * (AbsType option)) list)) * Position


(* Functions for extracting function properties *)
let getFunName (FunDec(fid, _, _, _, _, _)) = fid
let getFunTVars (FunDec(_, tvs, _, _, _, _)) = tvs
let getFunRTP  (FunDec(_, _, rtp, _, _, _)) = rtp
let getFunArgs (FunDec(_, _, _, arg, _, _)) = arg
let getFunBody (FunDec(_, _, _, _, bdy, _)) = bdy
let getFunPos  (FunDec(_, _, _, _, _, pos)) = pos

type Prog<'T> = (TypeDec<'T> list) * (FunDec<'T> list)

(****************************************************)
(********** Pretty-Printing Functionality ***********)
(****************************************************)

let rec indent = function
  | 0 -> ""
  | n -> "  " + indent (n-1)

let rec ppPat d = function
  | Wildcard      -> "_"
  | Variable id   -> id
  | TuplePat pats -> "(" + (String.concat ", " (List.map (ppPat d) pats )) + ")"

let ppParam pp_tp = function //| _-> "| ppParam not yet implemented for new types |"
  | Param(pat, tp) -> pp_tp tp + " " + (ppPat 0 pat)

let rec ppParams pp_tp = function //| _-> "| ppParams not yet implemented for new types |"
  | [] -> ""
  | [bd] -> ppParam pp_tp bd
  | bd::l -> ppParam pp_tp bd + ", " + ppParams pp_tp l

let rec ppVal d = function
  | IntVal n           -> sprintf "%i" n
  | BoolVal b          -> sprintf "%b" b
  | CharVal c          -> "'" + toCString (string c) + "'"
  | ArrayVal (vals, t) -> "{ " + (String.concat ", " (List.map (ppVal d) vals)) + " }"
  | TupleVal vals -> "(" + (String.concat ", " (List.map (ppVal d) vals)) + ")"
  | SumVal (cons, val_opt, tp) -> cons + (match val_opt with Some v -> " " + (ppVal d v) | None -> "")

let newLine exp = match exp with
                     | Let _ -> ""
                     | _     -> "\n"

let ppTpArgs = function
  | Some tp_args -> 
    "<<" + (String.concat ", " (List.map ppAbsType tp_args)) + ">>"
  | None -> ""
let ppTpPars = function
  | Some tp_pars -> 
    "<<" + (String.concat ", " (List.map (fun s -> "'"+s) tp_pars)) + ">>"
  | None -> ""

let rec ppExp pp_tp d = function 
  // | _ -> " | PPEXP NOT YET IMPLEMENTED FOR THE NEW TYPES | "
  | Constant(v, _)              -> ppVal d v
  | StringLit(s,_)              -> "\"" + toCString s + "\""
  | ArrayLit(es, t, _)          -> "{ " + (String.concat ", " (List.map (ppExp pp_tp d) es)) + " }"
  | SumLit (cons, abs_tp_lst_opt, exp_opt, _) ->
    cons + (ppTpArgs abs_tp_lst_opt)
         + (match exp_opt with
            | Some exp -> " " + (ppExp pp_tp d exp)
            | None -> "")
  | TupleLit (es, _, _)            -> "( " + (String.concat ", " (List.map (ppExp pp_tp d) es)) + " )"
  | Var (id, _)                 -> id
  | Plus (e1, e2, _)            -> "(" + ppExp pp_tp d e1 + " + "  + ppExp pp_tp d e2 + ")"
  | Minus (e1, e2, _)           -> "(" + ppExp pp_tp d e1 + " - "  + ppExp pp_tp d e2 + ")"
  | Times (e1, e2, _)           -> "(" + ppExp pp_tp d e1 + " * "  + ppExp pp_tp d e2 + ")"
  | Divide (e1, e2, _)          -> "(" + ppExp pp_tp d e1 + " / "  + ppExp pp_tp d e2 + ")"
  | And (e1, e2, _)             -> "(" + ppExp pp_tp d e1 + " && " + ppExp pp_tp d e2 + ")"
  | Or (e1, e2, _)              -> "(" + ppExp pp_tp d e1 + " || " + ppExp pp_tp d e2 + ")"
  | Not (e, _)                  -> "not("+ppExp pp_tp d e + ")"
  | Negate (e, _)               -> "~(" + ppExp pp_tp d e + ")"
  | Equal (e1, e2, _, _)           -> "(" + ppExp pp_tp d e1 + " == " + ppExp pp_tp d e2 + ")"
  | Less (e1, e2, _)            -> "(" + ppExp pp_tp d e1 + " < " + ppExp pp_tp d e2 + ")"
  | If (e1, e2, e3, _)          -> ("if (" + ppExp pp_tp d e1 + ")\n" +
                                    indent (d+2) + "then " + ppExp pp_tp (d+2) e2 + "\n" +
                                    indent (d+2) + "else " + ppExp pp_tp (d+2) e3 + "\n" +
                                    indent d)
  | Apply (id, var_tps_opt, args_tps, _) -> id + ppTpArgs var_tps_opt
                                               + "(" + (String.concat ", " (List.map (ppExp pp_tp d) (List.map fst args_tps))) + ")"

  | Let (pat, e1, _, e2, _) -> ("\n" + indent (d+1) + "let " + (ppPat d pat) + " = " +
                                    ppExp pp_tp (d+2) e1 + " in" + newLine e2 +
                                    indent (d+1) + ppExp pp_tp d e2)
  | Index (a_e, i_e, t, _)         -> ppExp pp_tp d a_e + "[" + ppExp pp_tp d i_e + "]"
  | TupleEntry (e, _, i, _)        -> (ppExp pp_tp d e) + "." + (sprintf "%i" i)
  | Iota (e, _)                 -> "iota(" + ppExp pp_tp d e + ")"
  | Length (e, _, _)            -> "length(" + ppExp pp_tp d e + ")"
  | Replicate (e, el, t, pos)   -> "replicate(" + ppExp pp_tp d e + ", " + ppExp pp_tp d el + ")"
  | Map (f, e, _, _, _)         -> "map(" + ppFunArg pp_tp d f + ", " + ppExp pp_tp d e + ")"
  | Filter (f, arr, _, _)     -> ("filter(" + ppFunArg pp_tp d f + ", " + ppExp pp_tp d arr + ")")
  | Reduce (f, el, lst, _, _)   ->
      "reduce(" + ppFunArg pp_tp d f + ", " + ppExp pp_tp d el + ", " + ppExp pp_tp d lst + ")"
  | Scan (f, acc, arr, _, pos)  -> ("scan(" + ppFunArg pp_tp d f +
                                    ", " + ppExp pp_tp d acc +
                                    ", " + ppExp pp_tp d arr + ")")
  | Read (t, _)                 -> "read(" + ppBaseType t + ")"
  | Write (es_tps, _)             ->
    "write(" + (String.concat ", " (List.map (ppExp pp_tp d) (List.map fst es_tps))) + ")"

and ppFunArg pp_tp d = function
  // | _ -> " | PPFUNARG NOT YET IMPLEMENTED FOR NEW TYPES | "
  | FunName (s, tp_vars_opt) -> s +
                                  (match tp_vars_opt with
                                  | Some tp_vars -> "<<" + (String.concat ", " (List.map ppAbsType tp_vars)) + ">>"
                                  | None -> "")
  | Lambda (rtp, args, body, _)   -> ("fn " + pp_tp rtp + " (" +
                                      ppParams pp_tp args + ") => " + ppExp pp_tp (d+2) body)

(* pretty prints a function declaration *)
let ppFun pp_tp d = function
  | FunDec(id, tp_vars, rtp, args, body, _) -> ( "fun " + pp_tp rtp + " " + id +
                                                (match tp_vars with
                                                | [] -> ""
                                                | _  -> "<<" + (String.concat ", " (List.map (sprintf "'%s") tp_vars)) + ">>")
                                                +
                                                "(" + (ppParams pp_tp args) + ") =" +
                                                (indent (d+1)) + (ppExp pp_tp (d+1) body)
                                               )

// let ppTypeDec d = function
//   | (tpid, Alias (tp, _)) ->
//     ("type " + tpid + " = " + (ppAbsType tp)) + "\n\n"
//   | (tpid, SumType (tp_pars_opt, cons_tps_opt_lst, _)) ->
//     ("type " + tpid + (ppTpPars tp_pars_opt) + " =" + "\n" + (indent (d+1)) + "  " + 
//     (String.concat ("\n" + (indent (d+1)) + "| ")
//                   (List.map (fun (cons, tp_opt) ->
//                                   cons + match tp_opt with Some tp -> " of " + (ppAbsType tp) | None -> ""
//                               ) cons_tps_opt_lst
//                   )
//     )) + "\n\n"


(* Pretty pringint a program *)
let ppProg pp_tp (p : Prog<'T>) =
  let (tdecs, fdecs) = p
  // (String.concat "\n\n" (List.map (ppTypeDec 0) tdecs)) +
  "!!!!!! PRETTY PPRINTING OF TYPE DECLARATIONS NOT IMPLEMENTED YET !!!!!!" +
  (String.concat "\n\n" (List.map (ppFun pp_tp 0) fdecs)) + "\n"

let expPos = function
  | Constant (_, p) -> p
  | StringLit (_, p) -> p
  | ArrayLit (_, _, p) -> p
  | SumLit (_, _, _, p) -> p
  | Var (_, p) -> p
  | Plus (_, _, p) -> p
  | Minus (_, _, p) -> p
  | Equal (_, _, _, p) -> p
  | Less (_, _, p) -> p
  | If (_, _, _, p) -> p
  | Apply (_, _, _, p) -> p
  | Let (_, _, _, _, p) -> p
  | Index (_, _, _, p) -> p
  | TupleEntry (_, _, _, p) -> p
  | Iota (_, p) -> p
  | Length (_, _, p) -> p
  | Replicate (_, _, _, p) -> p
  | Map (_, _, _, _, p) -> p
  | Filter (_, _, _, p) -> p
  | Reduce (_, _, _, _, p) -> p
  | Scan (_, _, _, _, p) -> p
  | Read (_, p) -> p
  | Write (_, p) -> p
  | Times (_, _, p) -> p
  | Divide (_, _, p) -> p
  | And (_, _, p) -> p
  | Or (_, _, p) -> p
  | Not (_, p) -> p
  | Negate (_, p) -> p
  | TupleLit (_, _, p) -> p


type UntypedExp = Exp<Untype>
type TypedExp = Exp<AbsType>
type MonomorphizedExp = Exp<Type>

type UntypedFunDec = FunDec<Untype>
type TypedFunDec = FunDec<AbsType>
type MonomorphizedFunDec = FunDec<Type>

type UntypedFunArg = FunArg<Untype>
type TypedFunArg = FunArg<AbsType>
type MonomorphizedFunArg = FunArg<Type>

type UntypedProg = Prog<Untype>
type TypedProg = Prog<AbsType>
type MonomorphizedProg = Prog<Type>