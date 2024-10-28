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
type TypeVarTable = SymTab.SymTab<Type>

type FunToNewFun = Map<(string*(Type list)), (string*TypeVarTable)>

// Should give more informative new function names than this but this is ok for now :O
let mutable i = 0
let newfname name =
  let name' = name+(string i)
  i <- i + 1
  name'

let typedFname (name : string) (tps : Type list) : string =
  let rec typedFnameHelper (tp: Type) : string =
    match tp with
    | Base Int  -> "I"
    | Base Char -> "C"
    | Base Bool -> "B"
    | Array tp  -> "A" + typedFnameHelper tp
    | Tuple tps -> (sprintf "T%i" tps.Length) + List.fold (fun s tp -> s + typedFnameHelper tp) "" tps
  name + List.fold (fun s tp -> s + typedFnameHelper tp) "" tps

let rec absTypeToType tvtab abstp : Type = // We know they will be bound since we checked it in the type checker.
  match abstp with
  | AbsBase btp -> Base btp
  | AbsTuple abstps -> Tuple (List.map (absTypeToType tvtab) abstps)
  | AbsArray abstp -> Array (absTypeToType tvtab abstp)
  | TypeVar s -> match SymTab.lookup s tvtab with
                 | Some tp -> tp
                 | None -> failwith (sprintf "TYPEVAR '%s NOT PRESENT IN tvtab." s)

let rec absTypeParamToTypeParam tvtab (Param (pat, abstp)) = Param (pat, absTypeToType tvtab abstp)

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
    let t' = absTypeToType tvtab t
    (ArrayLit (es', t', p), calls')

  | TupleLit (es, t, p) ->
    let (es', calls') = List.fold (fun (es, calls') e ->
                                        let (e', calls') = M calls' e
                                        (es@[e'], calls')
                                      ) ([], calls) es
    let t' = absTypeToType tvtab t
    (TupleLit (es', t', p), calls')

  | Length (e, t, p) -> 
    let (e', calls') = M calls e
    let t' = absTypeToType tvtab t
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
                                          let tp' = absTypeToType tvtab tp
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
    let t' = absTypeToType tvtab t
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
                                        let tp' = absTypeToType tvtab tp
                                        (es_tps@[(e', tp')], calls')
                                      ) ([], calls) es_tps 
      (Apply (fname, [], es_tps', p), calls')
    | _ ->
      let (FunDec (fname, tpvars, rettype, parms, body, pos)) = match SymTab.lookup fname ftab with Some f -> f | None -> failwith (sprintf "ftab should contain all functions declared. Non-declared functions (%s) called should have been caught in Type Checker." fname)
      let var_tps' = List.map (absTypeToType tvtab) var_tps
      match Map.tryFind (fname, var_tps') calls with
      | Some (fname', _) ->
        let (es_tps', calls') = List.fold (fun (es_tps, calls') (e, tp) ->
                                            let (e', calls') = M calls' e
                                            let tp' = absTypeToType tvtab tp
                                            (es_tps@[(e', tp')], calls')
                                          ) ([], calls) es_tps      
        (Apply (fname', [], es_tps', p), calls')

      | None ->
        //let fname' = newfname fname
        let var_tps' = List.map (absTypeToType tvtab) var_tps
        let typed_fname = typedFname fname var_tps'
        let ftvtab = SymTab.fromList (List.zip tpvars var_tps') 
        let calls' = Map.add (fname, var_tps') (typed_fname, ftvtab) calls
        let (es_tps', calls') = List.fold (fun (es_tps, calls') (e, tp) ->
                                      let (e', calls') = M calls' e
                                      let tp' = absTypeToType tvtab tp
                                      (es_tps@[(e', tp')], calls')
                                    ) ([], calls') es_tps
        (Apply (typed_fname, [], es_tps', p), calls')

  | TupleEntry (e, t, i, p) ->
    let (e', calls') = M calls e
    let t' = absTypeToType tvtab t
    (TupleEntry (e', t', i, p), calls')
  
  | Replicate (e1, e2, t, p) ->
    let (e1', calls') = M calls e1
    let (e2', calls') = M calls' e2
    let t' = absTypeToType tvtab t
    (Replicate (e1', e2', t', p), calls')

  | Index     (e1, e2, t, p) ->
    let (e1', calls') = M calls e1
    let (e2', calls') = M calls' e2
    let t' = absTypeToType tvtab t
    (Index (e1', e2', t', p), calls')

  | Filter (farg, e, t, p) ->
    let (farg', calls') = monomorphizeFunArg calls ftab tvtab farg
    let (e', calls') = M calls' e
    let t' = absTypeToType tvtab t
    (Filter (farg', e', t', p), calls')
  
  | Map    (farg, e, t1, t2, p) ->
    let (farg', calls') = monomorphizeFunArg calls ftab tvtab farg
    let (e', calls') = M calls' e
    let t1' = absTypeToType tvtab t1
    let t2' = absTypeToType tvtab t2
    (Map (farg', e', t1', t2', p), calls')
  
  | Reduce (farg, e1, e2, t, p) ->
    let (farg', calls') = monomorphizeFunArg calls ftab tvtab farg
    let (e1', calls') = M calls' e1
    let (e2', calls') = M calls' e2
    let t' = absTypeToType tvtab t
    (Reduce (farg', e1', e2', t', p), calls')

  | Scan   (farg, e1, e2, t, p) ->
    let (farg', calls') = monomorphizeFunArg calls ftab tvtab farg
    let (e1', calls') = M calls' e1
    let (e2', calls') = M calls' e2
    let t' = absTypeToType tvtab t
    (Scan (farg', e1', e2', t', p), calls')

  | Let (pat, e, tp, body, p) ->
    let tp' = absTypeToType tvtab tp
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
      let var_tps' = List.map (absTypeToType tvtab) var_tps
      match Map.tryFind (fname, var_tps') calls with
      | Some (fname', _) -> (FunName (fname', []), calls)
      | None ->
        let fname' = newfname fname
        let var_tps' = List.map (absTypeToType tvtab) var_tps
        let ftvtab = SymTab.fromList (List.zip tpvars var_tps') 
        let calls' = Map.add (fname, var_tps') (fname', ftvtab) calls
        (FunName (fname', []), calls')
  | Lambda (rettype, parms, body, p) ->
    let rettype' = absTypeToType tvtab rettype
    let parms' = List.map (absTypeParamToTypeParam tvtab) parms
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
      let rettype' = absTypeToType tvtab rettype
      let parms' = List.map (absTypeParamToTypeParam tvtab) parms
      (FunDec (fname', [], rettype', parms', body', fpos), calls)

let monomorphizeProg (prog : TypedProg) : MonomorphizedProg =
  let absftab = SymTab.fromList (List.map2 (fun (FunDec (fname, _, _, _, _, _)) f -> (fname, f)) prog prog)
  

  let (mainf, calls) = match SymTab.lookup "main" absftab with
                        | None   -> raise (MyError("Could not find the main function", (0,0)))
                        | Some (FunDec (fname, tpvars, rettype, parms, body, fpos)) ->
                          let (body', calls) = monomorphizeExp absftab (SymTab.empty()) Map.empty body
                          let rettype' = absTypeToType (SymTab.empty()) rettype
                          let parms' = List.map (absTypeParamToTypeParam (SymTab.empty())) parms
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
