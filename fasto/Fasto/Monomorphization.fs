module Monomorphization

open AbSyn
open System.Collections.Generic

exception MyError of string * Position

(*
Plan for monomorphization:
- Make a function table of all abstract functions.
- Find main. Go through its body and for each function used add them to the set with the concrete types used.
- For these functions add them to the concrete function table and monomorphize its body. (By binding the abstract )


Go through each call to functions and replace them with PROPER TYPES.
This also requires retyping of expressions but that should be "relatively" simple match replace.
*)

let POLYMORPHISM_DEPTH = 10

type AbsFunTable = SymTab.SymTab<TypedFunDec>
type VarTable = SymTab.SymTab<AbsType>
type TypeVarTable = SymTab.SymTab<Type>


type FunToNewFun = Dictionary<(string*(Type list)), (string*TypeVarTable)>
type TypeToNewType = Dictionary<(string*(Type list)), (string*Type)>
type ConsToNewCons = Dictionary<(string*(Type list)), string>
// type option<<'a> = Some of 'a | None
// Some<<int>> 10 --> TYPETONEWTYPE = "option", [int] -> "option_I", Sum [("Some_I", Some int), ("None_I", None)]
// Some<<int>> 12 --> Simply gets translated to Some_I 12


// let rec unexpandedType (old_tp : Type) (new_tp : Type) =
//   match (old_tp, new_tp) with
//   | (TypeId _, _)
//   | (_, TypeId _) -> failwith "TypeIDs not yet implemented for Monomorphization."
//   | (TypeVar _, _)
//   | (_, TypeVar _) -> failwith "TypeVars not possible for Type."
//   | (_, Sum _)
//   | (Sum _, _) -> failwith "Sumtypes not implemented in Monommorphization."
//   | (_, Base _) -> true
//   | (Base _, _) -> false
//   | (Array old_tp', Array new_tp') -> unexpandedType old_tp' new_tp'
//   | (Array old_tp', _) -> unexpandedType old_tp' new_tp
//   | (Tuple old_tps', Tuple new_tps') when old_tps'.Length >= new_tps'.Length ->
//     new_tps'
//     |> List.forall (fun new_tp' ->
//         old_tps'
//         |> List.exists (fun old_tp' -> unexpandedType old_tp' new_tp')
//     )
//   | (Tuple old_tps', _) -> List.exists (fun old_tp' -> unexpandedType old_tp' new_tp) old_tps'

// let unexpandedTypes (old_tps : Type list) (new_tps : Type list) =
//     new_tps
//     |> List.forall (fun new_tp ->
//         old_tps
//         |> List.exists (fun old_tp -> unexpandedType old_tp new_tp)
//     )

let typedFname (name : string) (tps : Type list) : string = //Make sure generated name does not collide with any name already in ftable.
  let rec typedFnameHelper (tp: Type) : string =
    match tp with
    | Base Int  -> "I"
    | Base Char -> "C"
    | Base Bool -> "B"
    | Array tp  -> "A" + typedFnameHelper tp
    | Tuple tps -> (sprintf "T%i" tps.Length) + List.fold (fun s tp -> s + typedFnameHelper tp) "" tps
    | TypeVar e -> impossible e
    | TypeId _ -> failwith "TypeDec not implemented in Monommorphization."
    | Sum _ -> failwith "Sumtypes not implemented in Monommorphization."
  name + "_" + List.fold (fun s tp -> s + typedFnameHelper tp) "" tps

let rec absTypeToType tvtab abstp : Type = // We know they will be bound since we checked it in the type checker.
  match abstp with
  | Base btp -> Base btp
  | Tuple abstps -> Tuple (List.map (absTypeToType tvtab) abstps)
  | Array abstp -> Array (absTypeToType tvtab abstp)
  | TypeVar s -> match SymTab.lookup s tvtab with
                 | Some tp -> tp
                 | None -> failwith (sprintf "TYPEVAR '%s NOT PRESENT IN tvtab." s)
  | TypeId _ -> failwith "TypeDec not implemented in Monommorphization."
  | Sum _ -> failwith "Sumtypes not implemented in Monommorphization."

let rec absTypeParamToTypeParam tvtab (Param (pat, abstp)) = Param (pat, absTypeToType tvtab abstp)

let rec monomorphizeExp (ftab : AbsFunTable)
                        (tvtab : TypeVarTable)
                        (calls : FunToNewFun)
                        (e : TypedExp)
                        : MonomorphizedExp =
  let Mono = monomorphizeExp ftab tvtab calls
  let Monos = List.map Mono 
  let Monos_tps = List.map (fun (e, tp) -> (Mono e, absTypeToType tvtab tp))
  let MonoFArg = monomorphizeFunArg calls ftab tvtab
  let atp_to_tp = absTypeToType tvtab
  let atps_to_tps =  List.map (absTypeToType tvtab)
  match e with
  | Constant (v, p) -> Constant (v, p)
  | StringLit (s, p) -> StringLit (s, p)
  | Read (btp, p) -> Read (btp, p)
  | ArrayLit (es, t, p) -> ArrayLit (Monos es, atp_to_tp t, p)
  | TupleLit (es, t, p) -> TupleLit (Monos es, atp_to_tp t, p)
  | SumLit (_, _, _, _) -> failwith "Sum types not yet implemented in Monomorphization."
  | Length (e, t, p) -> Length (Mono e, atp_to_tp t, p)
  | Var (name, p) -> Var (name, p)
  | Not    (e, p) -> Not (Mono e, p)
  | Negate (e, p) -> Negate (Mono e, p)
  | Iota   (e, p) -> Iota (Mono e, p)
  | Write  (es_tps, p) -> Write  (Monos_tps es_tps, p)
  | Plus   (e1, e2, p) -> Plus   (Mono e1, Mono e2, p)
  | Minus  (e1, e2, p) -> Minus  (Mono e1, Mono e2, p)
  | Less   (e1, e2, p) -> Less   (Mono e1, Mono e2, p)
  | Times  (e1, e2, p) -> Times  (Mono e1, Mono e2, p)
  | Divide (e1, e2, p) -> Divide (Mono e1, Mono e2, p)
  | And    (e1, e2, p) -> And    (Mono e1, Mono e2, p)
  | Or     (e1, e2, p) -> Or     (Mono e1, Mono e2, p)
  | Equal  (e1, e2, t, p) -> Equal  (Mono e1, Mono e2, absTypeToType tvtab t, p)
  | If (cond, e1, e2, p) -> If (Mono cond, Mono e1, Mono e2, p)
  | Case _ -> failwith "Case of expressions not yet implemented"
  | Apply (fname, var_tps_opt, es_tps, p) ->
    match fname with
    | "chr" | "ord" -> Apply (fname, None, Monos_tps es_tps, p)
    | _ ->
      let (FunDec (fname, tpvars, rettype, parms, body, pos)) = match SymTab.lookup fname ftab with Some f -> f | None -> failwith (sprintf "ftab should contain all functions declared. Non-declared functions (%s) called should have been caught in Type Checker." fname)
      let var_tps' =
        match var_tps_opt with
        | Some var_tps -> atps_to_tps var_tps
        | None -> []
      if calls.ContainsKey((fname, var_tps')) then
        let (fname', _) = calls.[(fname, var_tps')]
        Apply (fname', None, Monos_tps es_tps, p)
      else 
        let typed_fname =
          if tpvars = [] then fname
          else typedFname fname var_tps'
        let ftvtab = SymTab.fromList (List.zip tpvars var_tps') 
        calls.Add((fname, var_tps'),(typed_fname, ftvtab))
        Apply (typed_fname, None, Monos_tps es_tps, p)

  | TupleEntry (e, t, i, p) -> TupleEntry (Mono e, absTypeToType tvtab t, i, p)
  | Replicate (e1, e2, t, p) -> Replicate (Mono e1, Mono e2, absTypeToType tvtab t, p)
  | Index     (e1, e2, t, p) -> Index (Mono e1, Mono e2, absTypeToType tvtab t, p)
  | Filter (farg, e, t, p) ->  Filter (MonoFArg farg, Mono e, absTypeToType tvtab t, p)
  | Map    (farg, e, t1, t2, p) -> Map    (MonoFArg farg, Mono e, absTypeToType tvtab t1, absTypeToType tvtab t2, p)
  | Reduce (farg, e1, e2, t, p) -> Reduce (MonoFArg farg, Mono e1, Mono e2, absTypeToType tvtab t, p)
  | Scan   (farg, e1, e2, t, p) ->  Scan (MonoFArg farg, Mono e1, Mono e2, absTypeToType tvtab t, p)
  | Let (pat, e, tp, body, p) -> Let (pat, Mono e, absTypeToType tvtab tp, Mono body, p)

and monomorphizeFunArg (calls : FunToNewFun)
                       (ftab : AbsFunTable)
                       (tvtab : TypeVarTable)
                       (farg : TypedFunArg)
                       : MonomorphizedFunArg =
  match farg with
  | FunName (fname, var_tps_opt) ->
    match fname with
    | "chr" | "ord" -> 
      FunName (fname, None)
    | _ ->
      let (FunDec (fname, tpvars, rettype, parms, body, pos)) = match SymTab.lookup fname ftab with Some f -> f | None -> failwith "ftab should contain all functions declared. Non-declared functions called should have been caught in Type Checker."
      let var_tps' = Option.defaultValue [] var_tps_opt |> List.map (absTypeToType tvtab)
      if calls.ContainsKey((fname, var_tps')) then
        let (fname', _) = calls.[(fname, var_tps')]
        FunName (fname', None)
      else 
        let fname' = if tpvars = [] then fname
                     else typedFname fname var_tps'
        let ftvtab = SymTab.fromList (List.zip tpvars var_tps') 
        calls.Add((fname, var_tps'),(fname', ftvtab))
        FunName (fname', None)

  | Lambda (rettype, parms, body, p) ->
    let rettype' = absTypeToType tvtab rettype
    let parms' = List.map (absTypeParamToTypeParam tvtab) parms
    let body' = monomorphizeExp ftab tvtab calls body
    Lambda (rettype', parms', body', p)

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
      let body'  = monomorphizeExp absftab tvtab calls body
      let rettype' = absTypeToType tvtab rettype
      let parms' = List.map (absTypeParamToTypeParam tvtab) parms
      (FunDec (fname', [], rettype', parms', body', fpos), calls)

let monomorphizeProg (prog : TypedProg) : MonomorphizedProg =
  let (abstdecs, fdecs) = prog
  let absftab = SymTab.fromList (List.map2 (fun (FunDec (fname, _, _, _, _, _)) f -> (fname, f)) fdecs fdecs)
  

  let (mainf, calls) = match SymTab.lookup "main" absftab with
                        | None   -> raise (MyError("Could not find the main function", (0,0)))
                        | Some (FunDec (fname, tpvars, rettype, parms, body, fpos)) ->
                          let calls = FunToNewFun()
                          let body' = monomorphizeExp absftab (SymTab.empty()) calls body
                          let rettype' = absTypeToType (SymTab.empty()) rettype
                          let parms' = List.map (absTypeParamToTypeParam (SymTab.empty())) parms
                          (FunDec (fname, [], rettype', parms', body', fpos), calls)

  let rec monomorphizeFunCalls mono_fundecs (calls: FunToNewFun) : MonomorphizedFunDec list =
    // Check that there are no more than 
    let checkPolymorphismDepth () =
      let (fnames, _) = List.unzip (Seq.toList calls.Keys)
      List.fold (fun name_calls fname ->
                  match Map.tryFind fname name_calls with
                  | Some calls -> Map.add fname (calls+1) name_calls
                  | None -> Map.add fname 1 name_calls
                ) Map.empty fnames
      |> Map.iter (fun fname calls ->
                    if calls > POLYMORPHISM_DEPTH then
                      raise (MyError((sprintf "Function %s exceeded polymorphism depth" fname), (0,0)))
                    else ()
                  )
    checkPolymorphismDepth ()
  //   let calls_newfunc_names_set = calls.Values |> Seq.map (fun (first, _, _) -> first) |> Set.ofSeq
  //   let mono_fundecs_names_set = Set.ofList (List.map getFunName mono_fundecs)
  //   let calls_mono_fundecs_diff = Set.difference calls_newfunc_names_set mono_fundecs_names_set |> Set.toList
  //   match calls_mono_fundecs_diff with
  //     | [] -> mono_fundecs
  //     | fname'::fns ->
  //       let calls_as_list = calls |> Seq.map (fun kvp -> (kvp.Key, kvp.Value)) |> Seq.toList
  //       let ((fname, var_tps'), (fname', tvtab, call_path)) = List.find (fun ((_, _), (f', _, _)) -> f' = fname') calls_as_list
  //       // CHECK IF FNAME IS IN CALL_PATH, AND NOT EXPANSIVE
  //       match List.tryFind (fun (fname', _) -> fname = fname') call_path with
  //       | Some (_, old_tp_args) ->
  //         if unexpandedTypes old_tp_args var_tps' then ()
  //         else raise (MyError((sprintf "Function %s has recursive call with expansive types: Old call %s<<%s>> New call %s<<%s>>" fname fname ((String.concat ", " (List.map ppType old_tp_args))) fname ((String.concat ", " (List.map ppType var_tps')))), (0,0)))
  //       | None -> ()
  //       let (mono_fundec, calls') = monomorphizeFunDec call_path absftab calls fname var_tps' fname' tvtab
  //       monomorphizeFunCalls (mono_fundecs@[mono_fundec]) calls'
  
  // ([], monomorphizeFunCalls [mainf] calls)

    let calls_newfunc_names_set = calls.Values |> Seq.map fst |> Set.ofSeq
    let mono_fundecs_names_set = Set.ofList (List.map getFunName mono_fundecs)
    let calls_mono_fundecs_diff = Set.difference calls_newfunc_names_set mono_fundecs_names_set |> Set.toList
    match calls_mono_fundecs_diff with
      | [] -> mono_fundecs
      | fname'::fns ->
        let calls_as_list = calls |> Seq.map (fun kvp -> (kvp.Key, kvp.Value)) |> Seq.toList
        let ((fname, var_tps'), (fname', tvtab)) = List.find (fun ((_, _), (f', _)) -> f' = fname') calls_as_list
        let (mono_fundec, calls') = monomorphizeFunDec absftab calls fname var_tps' fname' tvtab
        monomorphizeFunCalls (mono_fundecs@[mono_fundec]) calls'

  ([], monomorphizeFunCalls [mainf] calls)

// We assume that we don't have to check that TypeDeclarations are expanding or not as it will be caught by calls.
// TODO:
// Add calls like think but for types (and constructors)
// Rename systematically. And make the TypeId(, tpparms) to a new type with no tpparms.
