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

// type option<<'a> = Some of 'a | None
// Some<<int>> 10 --> TYPETONEWTYPE = "option", [int] -> "option_I", Sum [("Some_I", Some int), ("None_I", None)]
// Some<<int>> 12 --> Simply gets translated to Some_I 12

let typedFname (name : string) (tps : Type list) : string = //Make sure generated name does not collide with any name already in ftable.
  let rec typedFnameHelper (tp: Type) : string =
    match tp with
    | Base Int  -> "I"
    | Base Char -> "C"
    | Base Bool -> "B"
    | Array tp  -> "A" + typedFnameHelper tp
    | Tuple tps -> (sprintf "T%i" tps.Length) + List.fold (fun s tp -> s + typedFnameHelper tp) "" tps
    | TypeVar e -> impossible e
    | TypeId (tp_id, tp_args) ->
      tp_id + "_" + List.fold (fun s tp -> s + typedFnameHelper tp) "" tp_args + "_"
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
  | TypeId (tp_id, abstp_args) -> TypeId (tp_id, List.map (absTypeToType tvtab) abstp_args)
  | Sum cons_abstp_opt_lst ->
    let (cons_lst, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
    let tp_opt_lst = List.map (Option.map (absTypeToType (SymTab.empty()))) abstp_opt_lst
    Sum (List.zip cons_lst tp_opt_lst)
    //failwith "Sumtypes should never occur explicitly only in tpdec."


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
  | SumLit (cons, abstp_args_opt, exp_opt, p) ->
    let tp_args_opt = Option.map atps_to_tps abstp_args_opt
    let mono_exp_opt =
      match exp_opt with
      | Some exp -> Some (Mono exp)
      | None -> None
    SumLit (cons, tp_args_opt, mono_exp_opt, p)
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
  | Case (match_exp,  cases, p) ->
    let mono_match_exp = Mono match_exp
    let (cons_lst, abstp_args_opt_lst, v_opt_lst, case_exp_lst) = List.foldBack (fun (c, t, v, e) (cs, ts, vs, es) -> (c::cs, t::ts, v::vs, e::es)) cases ([], [], [], [])
    let tp_args_opt_lst = List.map (Option.map atps_to_tps) abstp_args_opt_lst
    let mono_case_exp_lst = List.map Mono case_exp_lst
    let mono_cases = List.map2 (fun (cons, tp_args_opt) (v_opt, mono_exp) -> (cons, tp_args_opt, v_opt, mono_exp)) (List.zip cons_lst tp_args_opt_lst) (List.zip v_opt_lst mono_case_exp_lst)
    Case (mono_match_exp, mono_cases, p)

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