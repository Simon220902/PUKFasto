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

type AbsFunTable = SymTab.SymTab<TypedFunDec>
type VarTable = SymTab.SymTab<AbsType>
type TypeVarTable = SymTab.SymTab<Type>

type FunToNewFun = Dictionary<(FunName*(Type list)), (FunName*TypeVarTable)>

let getFunDec fname ftab =
  match SymTab.lookup fname ftab with 
  | Some f -> f 
  | None -> 
    failwith ("ftab should contain all functions declared. Non-declared functions " + 
      sprintf "(%s) called should have been caught in Type Checker." fname)

let typedFname (name : FunName) (tps : Type list) : FunName = //Make sure generated name does not collide with any name already in ftable.
  let makeDoubleUnderscore (name : FunName) : FunName = name.Replace("_", "__")
  let rec typedFnameHelper (tp: Type) : string =
    match tp with
    | Base Int  -> "I"
    | Base Char -> "C"
    | Base Bool -> "B"
    | Array tp  -> "A" + typedFnameHelper tp
    | Tuple tps -> (sprintf "T%i" tps.Length) + List.fold (fun s tp -> s + typedFnameHelper tp) "" tps
    | TypeVar e -> impossible e
    | TypeId (tp_id, tp_args) ->
      sprintf "_%s_%i%s" (makeDoubleUnderscore tp_id) (tp_args.Length) (List.fold (fun s tp -> s + typedFnameHelper tp) "" tp_args)
  sprintf "%s_%s" (makeDoubleUnderscore name) (List.fold (fun s tp -> s + typedFnameHelper tp) "" tps)

let typedFnameToFnameTpArgs (typed_fname : FunName) : (FunName*(Type list)) =
  let chompDoubleUnderscoreName s : string * (char list) =
    let rec chompDoubleUnderscoreNameHelper (name : char list) (s : char list) : (char list) * (char list) = 
      match s with
      | '_'::'_'::cs -> chompDoubleUnderscoreNameHelper ('_'::name) cs //REPLACE WITH SINGLE '_'
      | '_'::cs -> (List.rev name, cs)
      | c::cs -> chompDoubleUnderscoreNameHelper (c::name) cs
      | _ -> failwithf "FunName was not formatted correctly: %s" typed_fname
    let (name_cl, cs') = chompDoubleUnderscoreNameHelper [] s
    let name = name_cl |> Seq.toArray |> System.String
    (name, cs')
  let chompWhileDigit s : int * (char list) =
      let rec chompWhileDigit (num_s : char list) (s : char list) : (char list) * (char list) = 
        match s with
        | c :: cs when System.Char.IsDigit c -> chompWhileDigit (c::num_s) cs
        | cs -> (List.rev num_s, cs)
      let (num_cs, cs') = chompWhileDigit [] s
      let num = num_cs |> Seq.toArray |> System.String |> int
      (num, cs')
  let rec extractTypesFromTpArgStr (l : Type list) (s : char list) : Type list =
    match s with
    | 'I'::cs -> extractTypesFromTpArgStr ((Base Int)::l) cs
    | 'C'::cs -> extractTypesFromTpArgStr ((Base Char)::l) cs
    | 'B'::cs -> extractTypesFromTpArgStr ((Base Bool)::l) cs
    | 'A'::cs ->
      let l' = extractTypesFromTpArgStr [] cs |> List.rev
      match l' with
      | t::ts -> (List.rev ts)@((Array t)::l)
      | [] -> failwith "Array type name was not followed by type"
    | 'T'::cs ->
      let (num, cs') = chompWhileDigit cs
      let (tuple_tps, rest_of_tps) = extractTypesFromTpArgStr [] cs' |> List.rev |> List.splitAt num
      (List.rev rest_of_tps)@((Tuple tuple_tps)::l)
    | '_'::cs -> // TypeId case
      let (typeid, cs') = chompDoubleUnderscoreName cs
      let (num_tp_args, cs'') = chompWhileDigit cs'
      let (tp_args, rest_of_tps) = extractTypesFromTpArgStr [] cs'' |> List.rev |> List.splitAt num_tp_args
      (List.rev rest_of_tps)@((TypeId (typeid, tp_args))::l)
    | c::cs -> failwithf "Char %c does not match what we expect in a type argument list." c
    | [] -> l
  let (fname, tp_args_char_lst) = chompDoubleUnderscoreName (Seq.toList typed_fname)
  let tps = extractTypesFromTpArgStr [] tp_args_char_lst |>  List.rev
  (fname, tps)

let rec absTypeToType tvtab abstp : Type = // We know they will be bound since we checked it in the type checker.
  match abstp with
  | Base btp -> Base btp
  | Tuple abstps -> Tuple (List.map (absTypeToType tvtab) abstps)
  | Array abstp -> Array (absTypeToType tvtab abstp)
  | TypeVar s -> 
    match SymTab.lookup s tvtab with
    | Some tp -> tp
    | None -> failwith (sprintf "TYPEVAR '%s NOT PRESENT IN tvtab." s)
  | TypeId (tp_id, abstp_args) -> TypeId (tp_id, List.map (absTypeToType tvtab) abstp_args)

let rec absTypeParamToTypeParam tvtab (Param (pat, abstp)) = Param (pat, absTypeToType tvtab abstp)

let rec monomorphizeExp (ftab : AbsFunTable)
                        (tvtab : TypeVarTable)
                        (calls : FunToNewFun)
                        (e : TypedExp) =
  let atp_to_tp = absTypeToType tvtab
  let Mono = monomorphizeExp ftab tvtab calls
  let Monos = List.map Mono 
  let Monos_tps = List.map (fun (e, tp) -> (Mono e, atp_to_tp tp))
  let MonoFArg = monomorphizeFunArg calls ftab tvtab
  let atps_to_tps =  List.map atp_to_tp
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
  | Equal  (e1, e2, t, p) -> Equal  (Mono e1, Mono e2, atp_to_tp t, p)
  | If (cond, e1, e2, p) -> If (Mono cond, Mono e1, Mono e2, p)
  | Case (match_exp, t, cases, p) ->
    let t' = absTypeToType tvtab t  
    let mono_match_exp = Mono match_exp
    let (cons_lst, v_opt_lst, case_exp_lst) = List.unzip3 cases
    let mono_case_exp_lst = List.map Mono case_exp_lst
    let mono_cases = List.zip3 cons_lst v_opt_lst mono_case_exp_lst
    Case (mono_match_exp, t', mono_cases, p)

  | Apply (fname, var_tps_opt, es_tps, p) ->
    match fname with
    | "chr" | "ord" -> Apply (fname, None, Monos_tps es_tps, p)
    | _ ->
      let (FunDec (fname, tpvars, _, _, _, _)) = getFunDec fname ftab
      let var_tps' =
        match var_tps_opt with
        | Some var_tps -> atps_to_tps var_tps
        | None -> []
      if calls.ContainsKey((fname, var_tps')) then
        let (fname', _) = calls.[(fname, var_tps')]
        Apply (fname', None, Monos_tps es_tps, p)
      else 
        let typed_fname = typedFname fname var_tps'
          // if tpvars = [] then fname
          // else typedFname fname var_tps'
        let ftvtab = SymTab.fromList (List.zip tpvars var_tps') 
        calls.Add((fname, var_tps'),(typed_fname, ftvtab))
        Apply (typed_fname, None, Monos_tps es_tps, p)

  | TupleEntry (e, t, i, p) -> TupleEntry (Mono e, atp_to_tp t, i, p)
  | Replicate (e1, e2, t, p) -> Replicate (Mono e1, Mono e2, atp_to_tp t, p)
  | Index     (e1, e2, t, p) -> Index (Mono e1, Mono e2, atp_to_tp t, p)
  | Filter (farg, e, t, p) ->  Filter (MonoFArg farg, Mono e, atp_to_tp t, p)
  | Map    (farg, e, t1, t2, p) -> Map    (MonoFArg farg, Mono e, atp_to_tp t1, atp_to_tp t2, p)
  | Reduce (farg, e1, e2, t, p) -> Reduce (MonoFArg farg, Mono e1, Mono e2, atp_to_tp t, p)
  | Scan   (farg, e1, e2, t, p) ->  Scan (MonoFArg farg, Mono e1, Mono e2, atp_to_tp t, p)
  | Let (pat, e, tp, body, p) -> Let (pat, Mono e, atp_to_tp tp, Mono body, p)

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
      let (FunDec (fname, tpvars, _, _, _, _)) = getFunDec fname ftab
      let var_tps' = Option.defaultValue [] var_tps_opt |> List.map (absTypeToType tvtab)
      if calls.ContainsKey((fname, var_tps')) then
        let fname' = fst calls.[(fname, var_tps')]
        FunName (fname', None)
      else 
        let fname' = typedFname fname var_tps'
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
                       (var_tps' : Type list) // UNUSED!!!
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

let monomorphizeProg ((tdecs, fdecs) : TypedProg) : MonomorphizedProg =
  // HERE WE SHOULD CALL FunDecCheck!
  let absftab = SymTab.fromList (List.map2 (fun (FunDec (fname, _, _, _, _, _)) f -> (fname, f)) fdecs fdecs)
  
  let (mainf, calls) = 
    match SymTab.lookup "main" absftab with
    | None   -> raise (MyError("Could not find the main function", (0,0)))
    | Some (FunDec (fname, tpvars, rettype, parms, body, fpos)) ->
      let calls = FunToNewFun()
      let body' = monomorphizeExp absftab (SymTab.empty()) calls body
      let rettype' = absTypeToType (SymTab.empty()) rettype
      let parms' = List.map (absTypeParamToTypeParam (SymTab.empty())) parms
      (FunDec (fname, [], rettype', parms', body', fpos), calls)

  let rec monomorphizeFunCalls mono_fundecs (calls: FunToNewFun) : MonomorphizedFunDec list =
    let calls_newfunc_names_set = calls.Values |> Seq.map fst |> Set.ofSeq
    let mono_fundecs_names_set = Set.ofList (List.map getFunName mono_fundecs)
    let calls_mono_fundecs_diff = Set.difference calls_newfunc_names_set mono_fundecs_names_set |> Set.toList
    match calls_mono_fundecs_diff with
    | [] -> mono_fundecs
    | fname'::fns ->
      let calls_as_list = calls |> Seq.map (fun kvp -> (kvp.Key, kvp.Value)) |> Seq.toList
      let ((fname, tp_args'), (fname', tvtab)) = List.find (fun ((_, _), (f', _)) -> f' = fname') calls_as_list
      let (mono_fundec, calls') = monomorphizeFunDec absftab calls fname tp_args' fname' tvtab
      monomorphizeFunCalls (mono_fundecs@[mono_fundec]) calls'

  (tdecs, monomorphizeFunCalls [mainf] calls)