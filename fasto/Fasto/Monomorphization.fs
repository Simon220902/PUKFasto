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
type ConstantTables = { ttab: TypeTable<AbsType>; ctab: ConsTable; ftab: AbsFunTable}


type FunToNewFun = Dictionary<(string*(Type list)), (string*TypeVarTable)>
type TypeToNewType = Dictionary<(string*(Type list)), (string*Type)>
type ConsToNewCons = Dictionary<(string*(Type list)), string>
type MonoDicts = { calls: FunToNewFun; new_tps: TypeToNewType; new_cons: ConsToNewCons }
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

Some<<int>> 10 : option<<int>>                      -> [SOME_ID, 10]
Some<<(int, int)>> (10, 10) : option<<(int, int)>>  -> [SOME_ID, 10, 10]

let rec namedType (new_tps : TypeToNewType) (tp: Type) : string =
    match tp with
    | Base Int  -> "I"
    | Base Char -> "C"
    | Base Bool -> "B"
    | Array tp'  -> "A" + namedType new_tps tp'
    | Tuple tps -> (sprintf "T%i" tps.Length) + List.fold (fun s tp -> s + namedType new_tps tp) "" tps
    | TypeVar e -> impossible e
    | TypeId (tp_id, tp_args) ->
      tp_id + "_" + List.fold (fun s tp -> s + (namedType new_tps) tp) "" tp_args + "_"
      // if new_tps.ContainsKey((tp_id, tp_args)) then fst new_tps[(tp_id, tp_args)]
      // else failwith (sprintf "TypeId %s with Type Parameters %A was expected to be in new_types at this point." tp_id tp_pars) 
    | Sum _ -> failwith "Sumtypes not implemented in Monommorphization."

let typedFname (new_tps : TypeToNewType) (name : string) (tps : Type list) : string = //Make sure generated name does not collide with any name already in ftable.
  name + "_" + List.fold (fun s tp -> s + (namedType new_tps) tp) "" tps

let newTname (new_tps : TypeToNewType) (tp_id : TypeName) (tp_args : Type list) : TypeName =  
  tp_id + "_" + List.fold (fun s tp -> s + (namedType new_tps) tp) "" tp_args + "_"

let newCname (new_tps : TypeToNewType) (cons : ConsName) (tp_args : Type list) : ConsName =  
  cons + "_" + List.fold (fun s tp -> s + (namedType new_tps) tp) "" tp_args + "_"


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

let rec substituteTypeVars (const_tabs : ConstantTables)
                           (tvtab : TypeVarTable)
                           (mono_dicts : MonoDicts)
                           (abstp : AbsType) : Type = // From interpreter
  match abstp with
  | Base btp -> Base btp
  | Array abstp -> Array (substituteTypeVars const_tabs tvtab mono_dicts abstp)
  | Tuple asbtps -> Tuple (List.map (substituteTypeVars const_tabs tvtab mono_dicts) asbtps)
  | TypeVar s ->
    match SymTab.lookup s tvtab with
    | Some abstp -> abstp
    | None -> failwith "Type variable not bound to type."
  | TypeId (tp_id, abstp_args) -> 
    let tp_id' = substituteTypeVars const_tabs tvtab mono_dicts (tp_id, abstp_args)
    TypeId (tp_id', [])
  | Sum cons_abstp_opt_lst -> failwith "Sum type should never appear as a type argument."
    // let (cons_lst, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
    // Sum (List.zip cons_lst (List.map (Option.map (substituteTypeVars const_tabs tvtab mono_dicts)) abstp_opt_lst))

// type either<<'a, 'b>> = Left of 'a | Right of 'b
// type eitherLI<<'b>> = either<<int,'b>>
// type eitherLIRC = eitherLI<<char>>
//   = AFTER MONO =>
//   type either_IC_ = Left_IC_ of int | Right_IC_ of char
//   type eitherLI_C_ = either_IC_
//   type eitherLIRC__ = eitherLI_C_

and rec makeConcreteType (const_tabs : ConstantTables)
                         (tvtab : TypeVarTable)
                         (mono_dicts : MonoDicts)
                         ((tp_pars, abstp) : (TypeVar list)*AbsType)
                         (tp_args : Type list) =
  let mCT = makeConcreteType const_tabs tvtab mono_dicts
  let typedec_tvtab = SymTab.fromList (List.zip tp_pars tp_args)
  match abstp with
  | Base btp -> abstp
  | Array arrtp -> Array (mCT (tp_pars, arrtp) tp_args)
  | Tuple abstps -> Tuple (List.map (fun abstp -> mCT (tp_pars, abstp) tp_args) abstps)
  | TypeVar v ->
    match SymTab.lookup v typedec_tvtab with
    | Some tp -> tp
    | None -> failwith "TypeVar in TypeDec not in arguments. Should have been caught previously."
  | TypeId (tp_id, tp_id_abstp_args) ->
    let tp_id_tp_args = List.map (substituteTypeVars tvtab) tp_id_abstp_args
    if tp_id = tp_id_being_made_concrete && tp_args = 
    let new_tp_id = typeIdToNewTypeId const_tabs tvtab mono_dicts (tp_id, tp_id_tp_args)
    TypeId (new_tp_id, [])
  | Sum cons_abstp_opt_lst ->
    let (old_cons_lst, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
    let new_cons_lst = List.map (fun cons -> newCname mono_dicts.new_tps cons tp_args) old_cons_lst
    List.iter2 (fun old_cons new_cons -> mono_dicts.new_cons.Add((old_cons, tp_args), new_cons)) old_cons_lst new_cons_lst
    let tp_opt_lst = List.map (fun abstp_opt -> Option.map (fun abstp -> mCT (tp_pars, abstp) tp_args)) abstp_opt_lst
    Sum (List.zip new_cons_lst tp_opt_lst)

type tree<<'a, 'b>> = Branch of (tree<<'b, 'a>>, tree<<'b, 'a>>) | LeafA of 'a | LeafB of 'b
Branch<<int, char>> (LeafA<<int, char>> 10, LeafB<<int, char>> 'c')
tree<<'a = int, 'b = char>> =
  old_cons_lst = [Branch, LeafA, LeafB]
  abstp_opt_lst = [Some (tree<<'b, 'a>>, tree<<'b, 'a>>), Some 'a, Some 'b]
  new_cons_lst = [Branch_IC_, LeafA_IC_, LeafB_IC_]
  tp_opt_lst = 


// !!! Try replacing all calls to substituteTypeVars with makeConcreteType.
and rec typeIdToNewTypeId (const_tabs : ConstantTables)
                          (tvtab : TypeVarTable)
                          (mono_dicts : MonoDicts)
                          ((tp_id, abstp_args) : (TypeName*(AbsType list)))
                          : TypeName =
  let ttab = const_tabs.ttab
  let (new_tps, new_cons) = (mono_dicts.new_tps, mono_dicts.new_cons)
  let tp_args = List.map (substituteTypeVars tvtab) abstp_args
  // If type has already been renamed... just return the new type name
  if new_tps.ContainsKey((tp_id, tp_args)) then
    fst new_tps[(tp_id, tp_args)]
  else
    // Give the type a new unused name
    let new_tp_id = newTname new_tps tp_id tp_args // Since we have already called substituteTypeVars on the tp_args we assume that all the type ids in type args have been monomorphized
    let (tp_pars, abstp) =
      match SymTab.lookup cons_tp_id ttab with
      | None ->  failwith "TypeId in ConsTable was not in TypeTable"
      | Some tup -> tup
    let new_tp = makeConcreteType const_tabs tvtab mono_dicts (tp_pars, abstp) tp_args //Slå op i ttab, få type kald makeConcreteType med typen, type parametrene og type argumenterne

    new_tps.Add((tp_id, tp_args), (new_tp_id, new_tp))

    // Go through type and substitute all things

  

  

let rec monomorphizeExp (const_tabs : ConstantTables)
                        (tvtab : TypeVarTable)
                        (mono_dicts : MonoDicts)
                        (e : TypedExp)
                        : MonomorphizedExp =
  let (ttab, ctab, ftab) = (const_tabs.ttab, const_tabs.ctab, const_tabs.ftab)
  let (calls, new_tps, new_cons) = (mono_dicts.calls, mono_dicts.new_tps, mono_dicts.new_cons)
  let atp_to_tp = absTypeToType tvtab
  let atps_to_tps =  List.map (atp_to_tp)
  let Mono = monomorphizeExp const_tabs tvtab mono_dicts
  let Monos = List.map Mono 
  let Monos_tps = List.map (fun (e, tp) -> (Mono e, atp_to_tp tp))
  let MonoFArg = monomorphizeFunArg const_tabs tvtab mono_dicts
  match e with
  | Constant (v, p) -> Constant (v, p)
  | StringLit (s, p) -> StringLit (s, p)
  | Read (btp, p) -> Read (btp, p)
  | ArrayLit (es, t, p) -> ArrayLit (Monos es, atp_to_tp t, p)
  | TupleLit (es, t, p) -> TupleLit (Monos es, atp_to_tp t, p)
  | SumLit (cons, tp_args_opt, exp_opt, p) -> failwith "not implemen."
    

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
        let typed_fname = typedFname new_tps fname var_tps' // If it does not have any type arguments then we add "_" at the end.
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

and monomorphizeFunArg (const_tabs : ConstantTables)
                       (tvtab : TypeVarTable)
                       (mono_dicts : MonoDicts)
                       (farg : TypedFunArg)
                       : MonomorphizedFunArg =
  let ftab = const_tabs.ftab
  let calls = mono_dicts.calls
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
        let fname' = typedFname mono_dicts.new_tps fname var_tps' // If it does not have any type arguments then we add "_" at the end.
        let ftvtab = SymTab.fromList (List.zip tpvars var_tps') 
        calls.Add((fname, var_tps'),(fname', ftvtab))
        FunName (fname', None)

  | Lambda (rettype, parms, body, p) ->
    let rettype' = absTypeToType tvtab rettype
    let parms' = List.map (absTypeParamToTypeParam tvtab) parms
    let body' = monomorphizeExp const_tabs tvtab mono_dicts body
    Lambda (rettype', parms', body', p)

let monomorphizeFunDec (const_tabs : ConstantTables)
                       (mono_dicts : MonoDicts)
                       (fname : string)
                       (var_tps' : Type list)
                       (fname' : string)
                       (tvtab : TypeVarTable)
                       : (MonomorphizedFunDec * FunToNewFun) =
  let absftab = const_tabs.ftab
  let calls = mono_dicts.calls
  match SymTab.lookup fname absftab with
  | None   -> raise (MyError((sprintf "Could not find function %s" fname), (0,0)))
  | Some (FunDec (fname, tpvars, rettype, parms, body, fpos)) ->
    let body'  = monomorphizeExp const_tabs tvtab mono_dicts body
    let rettype' = absTypeToType tvtab rettype
    let parms' = List.map (absTypeParamToTypeParam tvtab) parms
    (FunDec (fname', [], rettype', parms', body', fpos), calls)

let monomorphizeProg (prog : TypedProg) : MonomorphizedProg =
  let (abstdecs, fdecs) = prog
  let absftab = SymTab.fromList (List.map2 (fun (FunDec (fname, _, _, _, _, _)) f -> (fname, f)) fdecs fdecs)
  let const_tabs = {ttab = buildTtab abstdecs; ctab = buildCtab abstdecs; ftab = absftab}
  let mono_dicts : MonoDicts = { calls = FunToNewFun(); new_tps = TypeToNewType(); new_cons = ConsToNewCons() }
  let mainf = 
    match SymTab.lookup "main" absftab with
    | None   -> raise (MyError("Could not find the main function", (0,0)))
    | Some (FunDec (fname, tpvars, rettype, parms, body, fpos)) ->
      let body' = monomorphizeExp const_tabs (SymTab.empty()) mono_dicts body
      let rettype' = absTypeToType (SymTab.empty()) rettype
      let parms' = List.map (absTypeParamToTypeParam (SymTab.empty())) parms
      FunDec (fname, [], rettype', parms', body', fpos)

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
      let (mono_fundec, calls') = monomorphizeFunDec const_tabs mono_dicts fname var_tps' fname' tvtab
      monomorphizeFunCalls (mono_fundecs@[mono_fundec]) calls'

  ([], monomorphizeFunCalls [mainf] mono_dicts.calls)

// Where do we need to change things:
// - Apply (if uses TypeIds)
// - FunArgs
// - SumLit
// - monomorphizeFunDec (we need to replace typeIds wit type arguments with their new ones.)


// type il = Cons of (option<<int>>, il) | Single of option<<int>>
// Cons (None<<int>>, Single None<<int>>)

// Cons -> TypeId("il", [])
// "il" -> Sum ([("Cons", Some (Tuple [TypeId("option", [Base Int]), TypeId("il", [])]));
//               ("Single", Some TypeId("option", [Base Int])); 
//             ])

// OBSERVATION:
// If we add mutual recursion for sum-types we have to check type declarations for expanding types (or add similar type_recursion_depth)
// type rec1<<'a>> = A of rec2<<('a, 'a)>>
// type rec2<<'a>> = B of rec1<<('a, 'a)>>
// fun option<<rec1<<int>>>> f() = None
// THEN Monomorphization would look something like this:
// rec1_int = A of rec2_tuple_int_int
// rec2_tuple_int_int = B of rec1_tuple_tuple_int_int_tuple_int_int
// rec1_tuple_tuple_int_int_tuple_int_int = ...

