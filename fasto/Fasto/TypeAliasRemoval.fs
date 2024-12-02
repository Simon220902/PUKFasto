module TypeAliasRemoval
// (*
//   This step occurs after Monomorphization and before CodeGen.
//   The result is semantically equivalent code where TypeId's only point directly to a SumType.
//   All TypeAliases have been replaced with their "final" element in the transitive closure.
//   We also update the TypeDecs to only include those that poit directly to a SumType.
// *)

// open AbSyn
// open SymTab

// exception MyError of string * Position

// // COPIED FROM TypeChecker
// let rec substituteTypeVars tvtab abstp =
//   match abstp with
//   | Base btp -> Base btp
//   | Array abstp -> Array (substituteTypeVars tvtab abstp)
//   | Tuple asbtps -> Tuple (List.map (substituteTypeVars tvtab) asbtps)
//   | TypeVar s ->
//     match SymTab.lookup s tvtab with
//     | Some abstp -> abstp
//     | None -> failwith "Type variable not bound to type."
//   | TypeId (tp_id, tp_args) ->
//     TypeId (tp_id, List.map (substituteTypeVars tvtab) tp_args)
//   | Sum cons_abstp_opt_lst ->
//     let (cons_lst, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
//     Sum (List.zip cons_lst (List.map (Option.map (substituteTypeVars tvtab)) abstp_opt_lst))

// let rec removeAliasType (ttab : TypeTable<AbsType>) (tp : GType<'V>) : GType<'V> = 
//   let rem = removeAliasType ttab
//   match tp with
//   | Base btp -> Base btp
//   | Array arrtp -> Array (rem arrtp)
//   | Tuple tps -> Tuple (List.map rem tps)
//   | Sum cons_tp_opt_lst ->
//     let (cons_lst, tp_opt_lst) = List.unzip cons_tp_opt_lst
//     Sum (List.zip cons_lst (List.map (Option.map rem) tp_opt_lst))
//   | TypeId (tp_id, tp_args) ->
//     match SymTab.lookup tp_id ttab with
//     | Some (tp_pars, Sum (cons_abstp_opt_lst)) ->
//       TypeId (tp_id, List.map rem tp_args)
//     | Some (tp_pars, abstp) ->
//       let tvtab = SymTab.fromList (List.zip tp_pars tp_args)
//       rem (substituteTypeVars tvtab abstp)
//     | None -> failwith (sprintf "Type id %s not in ttab. This should not happen." tp_id)
//   | TypeVar v -> TypeVar v
  

// let rec removeAliasExp (ttab : TypeTable<AbsType>) (e : MonomorphizedExp) : MonomorphizedExp =
//   let recCall = removeAliasExp ttab
//   let recCalls = List.map recCall
//   let remTp = removeAliasType ttab
//   let remFArg = removeAliasFunArg ttab
//   let recCallsRemTps = List.map (fun (e, tp) -> (recCall e, remTp tp))
//   match e with
//   // Base cases
//   | Constant (v, p) -> Constant (v, p)
//   | StringLit (s, p) -> StringLit (s, p)
//   | Read (btp, p) -> Read (btp, p)
//   | Var (name, p) -> Var (name, p)
//   // Simple purely recursive cases
//   | Not    (e, p) -> Not (recCall e, p)
//   | Negate (e, p) -> Negate (recCall e, p)
//   | Iota   (e, p) -> Iota (recCall e, p)
//   | Plus   (e1, e2, p) -> Plus   (recCall e1, recCall e2, p)
//   | Minus  (e1, e2, p) -> Minus  (recCall e1, recCall e2, p)
//   | Less   (e1, e2, p) -> Less   (recCall e1, recCall e2, p)
//   | Times  (e1, e2, p) -> Times  (recCall e1, recCall e2, p)
//   | Divide (e1, e2, p) -> Divide (recCall e1, recCall e2, p)
//   | And    (e1, e2, p) -> And    (recCall e1, recCall e2, p)
//   | Or     (e1, e2, p) -> Or     (recCall e1, recCall e2, p)
//   | If (cond, e1, e2, p) -> If (recCall cond, recCall e1, recCall e2, p)
//   // Simple cases with types
//   | ArrayLit (es, t, p) -> ArrayLit (recCalls es, remTp t, p)
//   | TupleLit (es, t, p) -> TupleLit (recCalls es, remTp t, p)
//   | TupleEntry (e, t, i, p) -> TupleEntry (recCall e, remTp t, i, p)
//   | Length (e, t, p) -> Length (recCall e, remTp t, p)
//   | Equal  (e1, e2, t, p) -> Equal  (recCall e1, recCall e2, remTp t, p)
//   | Replicate (e1, e2, t, p) -> Replicate (recCall e1, recCall e2, remTp t, p)
//   | Index     (e1, e2, t, p) -> Index (recCall e1, recCall e2, remTp t, p)
//   | Filter (farg, e, t, p) ->  Filter (remFArg farg, recCall e, remTp t, p)
//   | Map    (farg, e, t1, t2, p) -> Map    (remFArg farg, recCall e, remTp t1, remTp t2, p)
//   | Reduce (farg, e1, e2, t, p) -> Reduce (remFArg farg, recCall e1, recCall e2, remTp t, p)
//   | Scan   (farg, e1, e2, t, p) ->  Scan (remFArg farg, recCall e1, recCall e2, remTp t, p)
//   | Write  (es_tps, p) -> Write  (recCallsRemTps es_tps, p)
//   // More complicated cases
//   | Apply (fname, Some _, es_tps, p) -> failwith "This should not happen because removal of Type Aliases happens after Monomorphization."
//   | Apply (fname, None, es_tps, p) -> Apply (fname, None, recCallsRemTps es_tps, p)
//   | Let (pat, e, tp, body, p) -> Let (pat, recCall e, remTp tp, recCall body, p)
//   | SumLit (cons, tp_args_opt, exp_opt, p) ->
//     let tp_args_opt' = Option.map (List.map remTp) tp_args_opt
//     let exp_opt' = Option.map recCall exp_opt
//     SumLit (cons, tp_args_opt', exp_opt', p)
//   | Case (match_exp,  cases, p) ->
//     let match_exp' = recCall match_exp
//     let (cons_lst, tp_args_opt_lst, v_opt_lst, case_exp_lst) = List.foldBack (fun (c, t, v, e) (cs, ts, vs, es) -> (c::cs, t::ts, v::vs, e::es)) cases ([], [], [], [])
//     let tp_args_opt_lst' = List.map (Option.map (List.map remTp)) tp_args_opt_lst
//     let case_exp_lst' = List.map recCall case_exp_lst
//     let cases' = List.map2 (fun (cons, tp_args_opt) (v_opt, exp') -> (cons, tp_args_opt, v_opt, exp')) (List.zip cons_lst tp_args_opt_lst) (List.zip v_opt_lst case_exp_lst')
//     Case (match_exp', cases', p)

// // FUNARG HAS ABSTYPE TPARGS!!! BUT SHOULD BE EMPTY!!!!
// and removeAliasFunArg (ttab : TypeTable<AbsType>)
//                       (farg  : MonomorphizedFunArg)
//                       : MonomorphizedFunArg =
//   match farg with
//   | FunName (fname, None) -> FunName (fname, None)
//   | FunName (fname, Some _) -> failwith "This should not happen because removal of Type Aliases happens after Monomorphization."
//   | Lambda (rettype, parms, body, p) ->
//     let rettype' = removeAliasType (ttab) rettype
//     let parms' =  List.map (fun (Param (pat, tp)) -> Param (pat, removeAliasType ttab tp)) parms
//     let body' = removeAliasExp ttab body
//     Lambda (rettype', parms', body', p)

// let removeAliasFunDec (ttab : TypeTable<AbsType>) (fdec : MonomorphizedFunDec) : MonomorphizedFunDec =
//   let (fname, rettype, parms, body, pos) =
//     match fdec with
//     | FunDec (fname, [], rettype, parms, body, pos) -> (fname, rettype, parms, body, pos)
//     | _ -> failwith "This should not happen because removal of Type Aliases happens after Monomorphization."
//   let rettype' =  removeAliasType ttab rettype
//   let parms' = List.map (fun (Param (pat, tp)) -> Param (pat, removeAliasType ttab tp)) parms
//   let body' = removeAliasExp ttab body
//   FunDec (fname, [], rettype', parms', body', pos)

// let removeAliasTypeDec (ttab : TypeTable<AbsType>) (tpdec : TypeDec<AbsType>) : TypeDec<AbsType> list =
//   let (tp_name, (tp_pars, tp)) = tpdec
//   match tp with
//   | Sum cons_abstp_opt_lst ->
//     let tp' = removeAliasType ttab tp
//     [(tp_name, (tp_pars, tp'))]
//   | _ -> []

// let removeAliasProg (prog : MonomorphizedProg) : MonomorphizedProg =
//   let (tdecs, fdecs) = prog
//   let ttab = buildTtab tdecs
//   let tdecs' = List.collect (removeAliasTypeDec ttab) tdecs
//   let fdecs' = List.map (removeAliasFunDec ttab) fdecs
//   (tdecs', fdecs')

