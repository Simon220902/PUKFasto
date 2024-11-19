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

type AbsType = GType<string>
type empty = Empty of empty
type Type = GType<empty>
type Untype = Unit | Type of AbsType

type TypeParam = string
type TypeDec<'T>  = string*((TypeParam list)*'T)
// =============== THE ABOVE IS FROM ABSYN ===============

type Instantiability =
    | Never
    | Always
    | Dependent of (TypeParam list) list

type TypeTable = Map<string, (TypeParam list)*AbsType*Instantiability>


let buildTtab (tdecs : TypeDec<AbsType> list) : TypeTable =
    let conj (inst1 : Instantiability) (inst2 : Instantiability) : Instantiability =
        match (inst1, inst2) with
        | (Never, _)
        | (_, Never) -> Never
        | (Dependent d1, Dependent d2) -> Dependent (minimum_dependencies d1 d2) // These dependencies needs to be translated before being conjucted?
        | (Dependent d, Always)
        | (Always, Dependent d) -> Dependent d
        | (Always, Always) -> Always

    let rec instantiability (ttab : TypeTable) (abstp : AbsType) : Instantiability =
        match abstp with // Probably need further checking that things that should not expect type parameters do not actually have type parameters.
        | Base btp -> Always
        | TypeVar s -> Dependent [[s]]
        | Array abstp -> Always // CHECK NUM TYPE PARAMETERS MATCH AND ARE USED IN "BODY" OF TYPE ...
        | Tuple abstps ->
            // We need to translate the TypeVariables in the dependencies somehow.
            // If all element types are instantiable then it is instantiable.
            List.fold (fun i elem -> conj (instantiability ttab elem) i) Always abstps
        | Sum (cons_tp_opt_lst) -> failwith "Sum Types not implemented yet."
        | TypeId (tpid, abstp_args) -> failwith "TypeIds not implemented yet."

    let instantiable (ttab : TypeTable) (tdec : TypeDec<AbsType>) : TypeTable =
        let (tp_id, (abstp_pars, abstp)) = tdec
        let b1 = checkTpPars abstp_pars abstp
        Map.add tp_id (abstp_pars, abstp, (instantiability ttab abstp)) ttab
        
    let first_ttab = List.fold instantiable Map.empty tdecs
    List.foldBack (fun tdec ttab -> instantiable ttab tdec) tdecs first_ttab