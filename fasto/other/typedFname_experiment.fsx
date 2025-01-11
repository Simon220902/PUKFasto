type TypeName = string
type ConsName = string
type VarName = string
type FunName = string
type TypeVar = string
type TypeParam = string

type BaseType =
    Int
  | Char
  | Bool

type GType<'V> =
  | Base of BaseType
  | Tuple of (GType<'V> list)
  | Array of GType<'V>
  | TypeVar of 'V
  | TypeId of TypeName * GType<'V> list // Type Arguments (For sum-type)

type AbsType = GType<TypeVar>
type empty = Empty of empty
type Type = GType<empty>
type Untype = Unit | Type of AbsType

let rec impossible ((Empty e) : empty) : 'a = impossible e
// let typedFname (name : FunName) (tps : Type list) : FunName = //Make sure generated name does not collide with any name already in ftable.
//   let rec typedFnameHelper (tp: Type) : string =
//     match tp with
//     | Base Int  -> "I"
//     | Base Char -> "C"
//     | Base Bool -> "B"
//     | Array tp  -> "A" + typedFnameHelper tp
//     | Tuple tps -> (sprintf "T%i_" tps.Length) + List.fold (fun s tp -> s + typedFnameHelper tp) "" tps
//     | TypeVar e -> failwith "OH NO!"
//     | TypeId (tp_id, tp_args) ->
//       sprintf "%i_%s%i_%s" (tp_id.Length) tp_id (tp_args.Length) (List.fold (fun s tp -> s + typedFnameHelper tp) "" tp_args)
//   sprintf "%i_%s%s" (name.Length) name (List.fold (fun s tp -> s + typedFnameHelper tp) "" tps)

// let typedFnameToFnameTpArgs (typed_fname : FunName) : (FunName*(Type list)) =
//   let rec extractTypesFromTpArgStr (l : Type list) (s : char list) : Type list =
//     let chompNumUntilUnderscore s : int * (char list) =
//       let rec chompNumUntilUnderscoreHelper (num_s : char list) (s : char list) : (char list) * (char list) = 
//         match s with
//         | c :: cs when System.Char.IsDigit c -> chompNumUntilUnderscoreHelper (c::num_s) cs
//         | '_'::cs -> (List.rev num_s, cs)
//         | _ -> failwith "Chomping numbers were not formatted correctly."
//       let (num_cs, cs') = chompNumUntilUnderscoreHelper [] s
//       let num = num_cs |> Seq.toArray |> System.String |> int
//       (num, cs')
//     match s with
//     | 'I'::cs -> extractTypesFromTpArgStr ((Base Int)::l) cs
//     | 'C'::cs -> extractTypesFromTpArgStr ((Base Char)::l) cs
//     | 'B'::cs -> extractTypesFromTpArgStr ((Base Bool)::l) cs
//     | 'A'::cs ->
//       let l' = extractTypesFromTpArgStr [] cs |> List.rev
//       match l' with
//       | t::ts -> (List.rev ts)@((Array t)::l)
//       | [] -> failwith "Array type name was not followed by type"
//     | 'T'::cs ->
//       let (num, cs') = chompNumUntilUnderscore cs
//       let (tuple_tps, rest_of_tps) = extractTypesFromTpArgStr [] cs' |> List.rev |> List.splitAt num
//       (List.rev rest_of_tps)@((Tuple tuple_tps)::l)
//     | c::cs when System.Char.IsDigit c -> // TypeId case
//       let (len_type_id, cs') = chompNumUntilUnderscore (c::cs)
//       let (type_id_cs, cs'') = List.splitAt len_type_id cs'
//       let type_id = type_id_cs |> Seq.toArray |> System.String
//       let (num_tp_args, type_cs) = chompNumUntilUnderscore (cs'')
//       let (tp_args, rest_of_tps) = extractTypesFromTpArgStr [] type_cs |> List.rev |> List.splitAt num_tp_args
//       (List.rev rest_of_tps)@((TypeId (type_id, tp_args))::l)
//     | c::cs -> failwithf "Char %c does not match what we expect in a type argument list." c
//     | [] -> l

//   let first_underscore_index = typed_fname.IndexOf '_'
//   let fname_num_chars = typed_fname.Substring(0, first_underscore_index) |> int
//   let fname = typed_fname.Substring(first_underscore_index + 1, fname_num_chars)
//   let tp_args_str = typed_fname.Substring(first_underscore_index + fname_num_chars + 1)
//   let tps = extractTypesFromTpArgStr [] (Seq.toList tp_args_str) |>  List.rev
//   (fname, tps)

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

// let tp_args = [Base Int; TypeId("option", [Array (Base Char)]); Array (TypeId("either", [Base Bool; TypeId("option", [Array (Base Char)])]))]
let tp_args = [Base Int; TypeId("option", [Tuple [Array (Base Char); Array (TypeId("either", [Base Bool; TypeId("option", [Array (Base Char)])]))]])]
let fname = "some_f_"
let tp_fname = typedFname fname tp_args
printfn "TYPED FNAME: %s" tp_fname
let (fname', tp_args') = typedFnameToFnameTpArgs tp_fname
printfn "Was fname correct? %b Was tp_args correct? %b" (fname = fname') (tp_args = tp_args')