module Monomorphization

open AbSyn

exception MyError of string * Position

(*
Plan for monomorphization:
- Make a function table of all abstract functions.
- Find main. Go through its body and for each function used add them to the set with the concrete types used.
- For these functions add them to the concrete function table and monomorphize its body. (By binding the abstract )


Go through each call to functions and replace them with PROPER TYPES.
This also requires retyping of expressions but that should be "relatively" simple match replace.
*)

type AbsFunTable = SymTab.SymTab<TypedFunDec>
type VarTable = SymTab.SymTab<AbsType>
type TypeVarTable = Map<char, Type>

type FunToNewFun = Map<(string*(Type list)), (string*TypeVarTable)>

// let AddBuiltInFuns calls : FunToNewFun =
//     Map.add ("chr", []) ("chr", Map.empty) calls
//     |> Map.add ("ord", []) ("ord", Map.empty)
let AddBuiltInFuns calls : FunToNewFun = calls

// Should give more informative new function names than this but this is ok for now :O
let mutable i = 0
let newfname name =
  let name' = name+(string i)
  i <- i + 1
  name'


let rec AbsTypeToType tvtab abstp : Type = // We know they will be bound since we checked it in the type checker.
  match abstp with
  | AbsBase btp -> Base btp
  | AbsTuple abstps -> Tuple (List.map (AbsTypeToType tvtab) abstps)
  | AbsArray abstp -> Array (AbsTypeToType tvtab abstp)
  | TypeVar c -> match Map.tryFind c tvtab with
                 | Some tp -> tp
                 | None -> failwith (sprintf "TYPEVAR '%c NOT PRESENT IN tvtab." c)

let rec AbsTypeParamToTypeParam tvtab (Param (pat, abstp)) = Param (pat, AbsTypeToType tvtab abstp)

let rec monomorphizeExp (ftab : AbsFunTable)
                        (tvtab : TypeVarTable)
                        (calls : FunToNewFun)
                        (e : TypedExp)
                        : (MonomorphizedExp * FunToNewFun) =
  let M = monomorphizeExp ftab tvtab
  match e with
  | Constant (v, p) -> (Constant (v, p), calls)
  | StringLit (s, p) -> (StringLit (s, p), calls)
  | Read (btp, p) -> (Read (btp, p), calls)
  | ArrayLit (es, t, p) ->
    let (es', calls') = List.fold (fun (es, calls') e ->
                                        let (e', calls') = M calls' e
                                        (es@[e'], calls')
                                      ) ([], calls) es
    let t' = AbsTypeToType tvtab t
    (ArrayLit (es', t', p), calls')

  | TupleLit (es, t, p) ->
    let (es', calls') = List.fold (fun (es, calls') e ->
                                        let (e', calls') = M calls' e
                                        (es@[e'], calls')
                                      ) ([], calls) es
    let t' = AbsTypeToType tvtab t
    (TupleLit (es', t', p), calls')

  | Length (e, t, p) -> 
    let (e', calls') = M calls e
    let t' = AbsTypeToType tvtab t
    (Length (e', t', p), calls')

  | Var (name, p) -> (Var (name, p), calls)

  | Not    (e, p) ->
    let (e', calls') = M calls e
    (Not (e', p), calls')

  | Negate (e, p) ->
    let (e', calls') = M calls e
    (Negate (e', p), calls')

  | Iota   (e, p) ->
    let (e', calls') = M calls e
    (Iota (e', p), calls')
  
  | Write  (es_tps, p) ->
    let (es_tps', calls') = List.fold (fun (es_tps, calls') (e, tp) ->
                                          let (e', calls') = M calls' e
                                          let tp' = AbsTypeToType tvtab tp
                                          (es_tps@[(e', tp')], calls')
                                        ) ([], calls) es_tps
    (Write (es_tps', p), calls')

  
  | Plus   (e1, e2, p) -> 
    let (e1', calls') = M calls e1
    let (e2', calls') = M calls' e2
    (Plus (e1', e2', p), calls')
  | Minus  (e1, e2, p) -> 
    let (e1', calls') = M calls e1
    let (e2', calls') = M calls' e2
    (Minus (e1', e2', p), calls')
  | Less   (e1, e2, p) -> 
    let (e1', calls') = M calls e1
    let (e2', calls') = M calls' e2
    (Less (e1', e2', p), calls')
  | Times  (e1, e2, p) -> 
    let (e1', calls') = M calls e1
    let (e2', calls') = M calls' e2
    (Times (e1', e2', p), calls')
  | Divide (e1, e2, p) -> 
    let (e1', calls') = M calls e1
    let (e2', calls') = M calls' e2
    (Divide (e1', e2', p), calls')
  | And    (e1, e2, p) -> 
    let (e1', calls') = M calls e1
    let (e2', calls') = M calls' e2
    (And (e1', e2', p), calls')
  | Or     (e1, e2, p) -> 
    let (e1', calls') = M calls e1
    let (e2', calls') = M calls' e2
    (Or (e1', e2', p), calls')
  | Equal  (e1, e2, t, p) ->
    let (e1', calls') = M calls e1
    let (e2', calls') = M calls' e2
    let t' = AbsTypeToType tvtab t
    (Equal (e1', e2', t', p), calls')
  | If (cond, e1, e2, p) ->
    let (cond', calls') = M calls cond
    let (e1', calls') = M calls' e1
    let (e2', calls') = M calls' e2
    (If (cond', e1', e2', p), calls')
  
  | Apply (fname, var_tps, es_tps, p) ->
    match fname with
    | "chr" | "ord" -> 
      let (es_tps', calls') = List.fold (fun (es_tps, calls') (e, tp) ->
                                        let (e', calls') = M calls' e
                                        let tp' = AbsTypeToType tvtab tp
                                        (es_tps@[(e', tp')], calls')
                                      ) ([], calls) es_tps 
      (Apply (fname, [], es_tps', p), calls')
    | _ ->
      let (FunDec (fname, tpvars, rettype, parms, body, pos)) = match SymTab.lookup fname ftab with Some f -> f | None -> failwith (sprintf "ftab should contain all functions declared. Non-declared functions (%s) called should have been caught in Type Checker." fname)
      let var_tps' = List.map (AbsTypeToType tvtab) var_tps
      match Map.tryFind (fname, var_tps') (AddBuiltInFuns calls) with
      | Some (fname', _) ->
        let (es_tps', calls') = List.fold (fun (es_tps, calls') (e, tp) ->
                                            let (e', calls') = M calls' e
                                            let tp' = AbsTypeToType tvtab tp
                                            (es_tps@[(e', tp')], calls')
                                          ) ([], calls) es_tps      
        (Apply (fname', [], es_tps', p), calls')

      | None ->
        let fname' = newfname fname
        let var_tps' = List.map (AbsTypeToType tvtab) var_tps
        let ftvtab = Map.ofList (List.zip tpvars var_tps') 
        let calls' = Map.add (fname, var_tps') (fname', ftvtab) calls
        let (es_tps', calls') = List.fold (fun (es_tps, calls') (e, tp) ->
                                      let (e', calls') = M calls' e
                                      let tp' = AbsTypeToType tvtab tp
                                      (es_tps@[(e', tp')], calls')
                                    ) ([], calls') es_tps
        (Apply (fname', [], es_tps', p), calls')

  | TupleEntry (e, t, i, p) ->
    let (e', calls') = M calls e
    let t' = AbsTypeToType tvtab t
    (TupleEntry (e', t', i, p), calls')
  
  | Replicate (e1, e2, t, p) ->
    let (e1', calls') = M calls e1
    let (e2', calls') = M calls' e2
    let t' = AbsTypeToType tvtab t
    (Replicate (e1', e2', t', p), calls')

  | Index     (e1, e2, t, p) ->
    let (e1', calls') = M calls e1
    let (e2', calls') = M calls' e2
    let t' = AbsTypeToType tvtab t
    (Index (e1', e2', t', p), calls')

  | Filter (farg, e, t, p) ->
    let (farg', calls') = monomorphizeFunArg calls ftab tvtab farg
    let (e', calls') = M calls' e
    let t' = AbsTypeToType tvtab t
    (Filter (farg', e', t', p), calls')
  
  | Map    (farg, e, t1, t2, p) ->
    let (farg', calls') = monomorphizeFunArg calls ftab tvtab farg
    let (e', calls') = M calls' e
    let t1' = AbsTypeToType tvtab t1
    let t2' = AbsTypeToType tvtab t2
    (Map (farg', e', t1', t2', p), calls')
  
  | Reduce (farg, e1, e2, t, p) ->
    let (farg', calls') = monomorphizeFunArg calls ftab tvtab farg
    let (e1', calls') = M calls' e1
    let (e2', calls') = M calls' e2
    let t' = AbsTypeToType tvtab t
    (Reduce (farg', e1', e2', t', p), calls')

  | Scan   (farg, e1, e2, t, p) ->
    let (farg', calls') = monomorphizeFunArg calls ftab tvtab farg
    let (e1', calls') = M calls' e1
    let (e2', calls') = M calls' e2
    let t' = AbsTypeToType tvtab t
    (Scan (farg', e1', e2', t', p), calls')

  | Let (pat, e, tp, body, p) ->
    let tp' = AbsTypeToType tvtab tp
    let (e', calls') = M calls e
    let (body', calls') = M calls' body
    (Let (pat, e', tp', body', p), calls')

and monomorphizeFunArg (calls : FunToNewFun)
                       (ftab : AbsFunTable)
                       (tvtab : TypeVarTable)
                       (farg : TypedFunArg)
                       : (MonomorphizedFunArg * FunToNewFun) =
  match farg with
  | FunName (fname, var_tps) ->
    match fname with
    | "chr" | "ord" -> 
      (FunName (fname, []), calls)
    | _ ->
      let (FunDec (fname, tpvars, rettype, parms, body, pos)) = match SymTab.lookup fname ftab with Some f -> f | None -> failwith "ftab should contain all functions declared. Non-declared functions called should have been caught in Type Checker."
      let var_tps' = List.map (AbsTypeToType tvtab) var_tps
      match Map.tryFind (fname, var_tps') (AddBuiltInFuns calls) with
      | Some (fname', _) -> (FunName (fname', []), calls)
      | None ->
        let fname' = newfname fname
        let var_tps' = List.map (AbsTypeToType tvtab) var_tps
        let ftvtab = Map.ofList (List.zip tpvars var_tps') 
        let calls' = Map.add (fname, var_tps') (fname', ftvtab) calls
        (FunName (fname', []), calls')
  | Lambda (rettype, parms, body, p) ->
    let rettype' = AbsTypeToType tvtab rettype
    let parms' = List.map (AbsTypeParamToTypeParam tvtab) parms
    let (body', calls') = monomorphizeExp ftab tvtab calls body
    (Lambda (rettype', parms', body', p), calls')

let monomorphizeFunDec (absftab : AbsFunTable)
                       (calls : FunToNewFun)
                       (fname : string)
                       (var_tps' : Type list)
                       (fname' : string)
                       (tvtab : TypeVarTable)
                       : (MonomorphizedFunDec * FunToNewFun) =
  match SymTab.lookup fname absftab with
    | None   -> raise (MyError((sprintf "Could not find function %s" fname), (0,0)))
    | Some (FunDec (fname, tpvars, rettype, parms, body, fpos)) ->
      // let tvtab = Map.ofList (List.zip tpvars var_tps')


      let (body', calls) = monomorphizeExp absftab tvtab calls body
      let rettype' = AbsTypeToType tvtab rettype
      let parms' = List.map (AbsTypeParamToTypeParam tvtab) parms
      (FunDec (fname', [], rettype', parms', body', fpos), calls)

let MonomorphizeProg (prog : TypedProg) : MonomorphizedProg =
  let absftab = SymTab.fromList (List.map2 (fun (FunDec (fname, _, _, _, _, _)) f -> (fname, f)) prog prog)
  

  let (mainf, calls) = match SymTab.lookup "main" absftab with
                        | None   -> raise (MyError("Could not find the main function", (0,0)))
                        | Some (FunDec (fname, tpvars, rettype, parms, body, fpos)) ->
                          let (body', calls) = monomorphizeExp absftab Map.empty Map.empty body
                          let rettype' = AbsTypeToType Map.empty rettype
                          let parms' = List.map (AbsTypeParamToTypeParam (Map.empty)) parms
                          (FunDec (fname, [], rettype', parms', body', fpos), calls)

  let rec monomorphizeFunCalls mono_fundecs calls : MonomorphizedProg =
    let calls_newfunc_names_set = Map.values calls |> Seq.map fst |> Set.ofSeq
    let mono_fundecs_names_set = Set.ofList (List.map getFunName mono_fundecs)
    let calls_mono_fundecs_diff = Set.difference calls_newfunc_names_set mono_fundecs_names_set |> Set.toList
    match calls_mono_fundecs_diff with
      | [] -> mono_fundecs
      | fname'::fns ->
        let ((fname, var_tps'), (fname', tvtab)) = List.find (fun ((_, _), (f', _)) -> f' = fname') (Map.toList calls)
        let (mono_fundec, calls') = monomorphizeFunDec absftab calls fname var_tps' fname' tvtab
        monomorphizeFunCalls (mono_fundecs@[mono_fundec]) calls'
  
  monomorphizeFunCalls [mainf] calls
