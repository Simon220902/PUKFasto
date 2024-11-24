(* We will inline any function that does not call itselt. *)
module Inlining

open AbSyn
open CallGraph

let mutable inlining_ctr = 0 (* for generating fresh variable names *)

let newSuffix () =
    inlining_ctr <- inlining_ctr + 1
    "_I" + string inlining_ctr

let rec inlineInExp (graph : CallGraph)
                    (prog  : MonomorphizedProg)
                    (e     : MonomorphizedExp) =
    match e with
        | Constant _ -> e
        | StringLit _ -> e
        | ArrayLit (es, t, pos) ->
            ArrayLit (List.map (inlineInExp graph prog) es, t, pos)
        | TupleLit  (es, t, pos) ->
          TupleLit ((List.map (inlineInExp graph prog) es), t, pos)
        | SumLit (_, _, _, _) -> failwith "Sum types not yet implemented in Inlining."
        | Var _ -> e
        | Plus (e1, e2, pos) ->
            Plus (inlineInExp graph prog e1,
                  inlineInExp graph prog e2, pos)
        | Minus (e1, e2, pos) ->
            Minus (inlineInExp graph prog e1,
                   inlineInExp graph prog e2, pos)
        | Equal (e1, e2, t, pos) ->
            Equal (inlineInExp graph prog e1,
                   inlineInExp graph prog e2, t, pos)
        | Less (e1, e2, pos) ->
            Less (inlineInExp graph prog e1,
                  inlineInExp graph prog e2, pos)
        | If (e1, e2, e3, pos) ->
            If (inlineInExp graph prog e1,
                inlineInExp graph prog e2,
                inlineInExp graph prog e3,
                pos)
        | Case _ -> failwith "Case of expressions not yet implemented"
        | Apply (fname, None, es_tps, pos) ->
            let (es, tps) = List.unzip es_tps
            if calls fname fname graph then
                (* Function is recursive - do not inline. *)
                Apply (fname, None, (List.zip (List.map (inlineInExp graph prog) es) tps), pos)
            else (* OK - inline. *)
            inlineFuncall fname graph prog es tps pos
        | Apply _ -> failwith "After monomorphization we expect no type arguemtns in Apply."
        | Let (pats, e, tp, body, pos) ->
            Let (pats, 
                 inlineInExp graph prog e,
                 tp,
                 inlineInExp graph prog body,
                 pos)
        | Index (name, e, t, pos) ->
            Index (name, inlineInExp graph prog e, t, pos)
        | TupleEntry (e, t, i, pos) ->
            TupleEntry (inlineInExp graph prog e, t, i, pos)
        | Iota (e, pos) ->
            Iota (inlineInExp graph prog e, pos)
        | Length (e, t, pos) ->
            Length (inlineInExp graph prog e, t, pos)
        | Map (farg, e, t1, t2, pos) ->
            Map (inlineInFunArg graph prog farg,
                 inlineInExp graph prog e,
                 t1, t2, pos)
        | Filter (farg, e, t1, pos) ->
            Filter (inlineInFunArg graph prog farg,
                    inlineInExp graph prog e,
                    t1, pos)
        | Reduce (farg, e1, e2, t, pos) ->
            Reduce (inlineInFunArg graph prog farg,
                    inlineInExp graph prog e1,
                    inlineInExp graph prog e2,
                    t, pos)
        | Replicate (n, e, t, pos) ->
            Replicate (inlineInExp graph prog n,
                       inlineInExp graph prog e,
                       t, pos)
        | Scan (farg, e1, e2, t, pos) ->
            Scan (inlineInFunArg graph prog farg,
                  inlineInExp graph prog e1,
                  inlineInExp graph prog e2,
                  t, pos)
        | Times (e1, e2, pos) ->
            Times (inlineInExp graph prog e1,
                   inlineInExp graph prog e2,
                   pos)
        | Divide (e1, e2, pos) ->
            Divide (inlineInExp graph prog e1,
                    inlineInExp graph prog e2,
                    pos)
        | And (e1, e2, pos) ->
            And (inlineInExp graph prog e1,
                 inlineInExp graph prog e2,
                 pos)
        | Or (e1, e2, pos) ->
            Or (inlineInExp graph prog e1,
                inlineInExp graph prog e2,
                pos)
        | Not (e, pos) ->
            Not (inlineInExp graph prog e, pos)
        | Negate (e, pos) ->
            Negate (inlineInExp graph prog e, pos)
        | Read (t, pos) ->
            Read (t, pos)
        | Write (es_tps, pos) ->
            Write (List.map (fun (e, t) -> ((inlineInExp graph prog e), t)) es_tps, pos)

and inlineInFunArg (graph : CallGraph)
                   (prog  : MonomorphizedProg) = function
    | Lambda (rettype, paramls, body, pos) ->
        Lambda (rettype, paramls, inlineInExp graph prog body, pos)
    | FunName (fname, None) ->
        let fdecs = match prog with
                    | ([], fdecs) -> fdecs
                    | _ -> failwith "Type Declarations not implemented for Inlining."
        match List.tryFind (fun (FunDec (x, _, _, _, _, _)) -> x = fname) fdecs with
        | None -> FunName (fname, None)
        | Some (FunDec (_, _, rettype, paramls, body, pos)) ->
            inlineInFunArg graph prog (Lambda (rettype, paramls, body, pos))
    | FunName _ -> failwith "After monomorhization we expect no typre arguments when calling a function."

and inlineFuncall (fname : string)
                  (graph : CallGraph)
                  (prog  : MonomorphizedProg)
                  (args  : MonomorphizedExp list)
                  (tps  : Type list)
                  (pos   : Position) =
    let fdecs = match prog with
                | ([], fdecs) -> fdecs
                | _ -> failwith "Type Declarations not implemented for Inlining."
    match List.tryFind (fun (FunDec(x, _, _, _, _, _)) -> x = fname) fdecs with
        | None -> Apply (fname, None, (List.zip (List.map ( inlineInExp graph prog) args) tps), pos)
        | Some (FunDec (_, _, _, paramls, body, _)) ->
            let pats = List.map (fun (Param (pat, tp)) -> pat) paramls
            inlineInExp graph prog (Let (TuplePat pats,
                                         TupleLit (args, Tuple tps, pos),
                                         Tuple tps,
                                         body,
                                         pos))

let inlineInFunction (graph : CallGraph)
                     (prog : MonomorphizedProg)
                     (FunDec (fname, tp_vars, rettype, paramls, body, pos)) =
    if tp_vars <> [] then
        failwith "inlineInFunction not yet implemeneted for type vars"
    FunDec (fname, [], rettype, paramls, inlineInExp graph prog body, pos)

let inlineOptimiseProgram (prog : MonomorphizedProg) =
    let graph = callGraph prog
    let fdecs = match prog with
                | ([], fdecs) -> fdecs
                | _ -> failwith "Type Declarations not implemented for Inlining."
    ([], List.map (inlineInFunction graph prog) fdecs)
