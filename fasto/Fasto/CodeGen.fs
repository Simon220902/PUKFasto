(* RISC-V Code generator for Fasto, adapted from MIPS *)

module CodeGen

(*
    compile : TypedProg -> Instruction list

    (* for debugging *)
    compileExp : TypedExp
              -> SymTab<reg>
              -> reg
              -> Instruction list
*)

open AbSyn
open RiscV

exception MyError of string * Position

type RegTree = TupleReg of (RegTree list) | Place of reg

type VarTable = SymTab.SymTab<RegTree>

(* Name generator for labels and temporary symbolic registers *)
(* Example usage: val tmp = newName "tmp"  (* might produce "tmp_5_" *) *)

let mutable counter = 0

let newName base_name =
    counter <- counter + 1
    base_name + "_" + string counter + "_"

(* Symbolic register names will never make it to the assember *)
(* (except as comments), so no particular lexical restrictions. *)
let newReg reg_name = RS (newName ("_" + reg_name))

let rec newRegTree (name : string) (tp : Type) : RegTree =
  match tp with
    | Int | Bool | Char | Array _ ->
      Place (newReg name)
    | Tuple tps ->
      TupleReg (List.map (newRegTree name) tps)

let unpackRegTreeSingle (rt: RegTree) : reg =   
  match rt with
    | Place reg -> reg
    | _ -> failwith "RegTree expected to be single register but wasn't"

let unpackRegTreeTuple (pr: RegTree) : RegTree list =
  match pr with
    | TupleReg list -> list
    | _ -> failwith "RegTree expected to be tuple but wasn't"

let regTreeTraversal regTree =
      let rec regTreeTraversalHelper lst = function
        | TupleReg regTrees -> List.fold regTreeTraversalHelper lst regTrees
        | Place r -> r::lst
      regTreeTraversalHelper [] regTree |> List.rev    

(* Must generate a lexically valid assembler label *)
let newLab lab_name = newName ("l." + lab_name)

(* Table storing all string literals from source program, with labels *)
(* given to them *)
let stringTable : ((addr*string) list) ref = ref []

(* Building a string constant, including length word *)
let buildString  ( label : addr
                 , str   : string
                 ) : Instruction list =
    [ ALIGN 2     (* means: word-align *)
    ; LABEL label (* pointer *)
    ; WORD [String.length str]
    ; ASCII str]  (* don't need a NUL terminator; have explicit length *)

(* Register division. Note that this doesn't quite follow the
   standard RISC-V conventions. *)
let minReg = 10      (* lowest allocatable register *)
let maxCaller = 17   (* highest caller-saves/argument register *)
let maxReg = 31      (* highest allocatable register *)

let maxNumArgRetReg = 8    (* highest number of arguments/return values that can be stored exclusively in registers *)

let Rhp = Rgp        (* register dedicated to heap pointer *)

(* Syscall numbers for MARS/RARS, to be put in Rsn *)
let sysPrintInt =     1  (* print integer in Ra0 *)
let sysPrintString =  4  (* print NUL-terminated string starting at Ra0 *)
let sysReadInt =      5  (* read integer into Rrv *)
let sysPrintChar =   11  (* print character in Ra0 *)
let sysReadChar =    12  (* read character into Rrv *)
let sysExit2 =       93  (* terminate execution (w/ exit number) *)
                         (* RARS docs say NOT to use sysExit = 10 *)

(* Determine the size of an element in an array based on its type *)
type ElemSize = ESByte | ESWord

let getElemSize (tp : Type) : ElemSize =
    match tp with
      | Char  -> ESByte
      | Bool  -> ESByte
      | _     -> ESWord

let rec getElemSizes (tp : Type) : ElemSize list =
  match tp with
    | Tuple tps -> List.collect getElemSizes tps
    | _ -> [getElemSize tp]

let elemSizeToInt (elmsz : ElemSize) : int =
    match elmsz with
      | ESByte -> 1
      | ESWord -> 4

(* Pick the correct instruction from the element size. *)
let Load elem_size = match elem_size with
                            | ESByte -> LBU
                            | ESWord -> LW

let Store elem_size = match elem_size with
                            | ESByte -> SB
                            | ESWord -> SW

(* Generates the code to check that the array index is within bounds *)
let checkBounds  ( arr_beg : reg
                 , ind_reg : reg
                 , (line : int, c : int)
                 ) : (Instruction list)*reg =
    let size_reg = newReg "size"
    let err_lab  = newLab "error"
    let safe_lab = newLab "nonneg"
    let code =  [ BGE (ind_reg, Rzero, safe_lab)  (* check that ind_reg >= 0 *)
                ; LABEL err_lab
                ; LI (Ra0, line)
                ; LA (Ra1, "m.BadIndex")
                ; J "p.RuntimeError"
                ; LABEL safe_lab
                ; LW (size_reg, arr_beg, 0)
                ; BGE (ind_reg, size_reg, err_lab) (* check that ind_reg < size_reg *)
                ]
    (code, size_reg)

(* dynalloc(size_reg, reg_tree, ty) generates code for allocating arrays of heap
   memory by incrementing the Rhp register (heap pointer) by a number of words.
   The arguments for this function are as follows:

     size_reg: contains the logical array size (number of array elements)
     place: will contain the address of new allocation (old Rhp)
     ty: char/bool elements take 1 byte, int/array elements take 4 bytes
 *)
let dynalloc (size_reg : reg,
              place    : reg,
              ty       : Type     )
            : Instruction list =
    let offset_reg = newReg "offset" (* Register storing number of bytes to be allocated *)
    let tmp_reg = newReg "tmp"
    let byte_size_offset_reg = newReg "byte_size_offset"
    let word_size_offset_reg = newReg "word_size_offset"


    (* Use current Rhp as allocation address. *)
    let code1 = [ MV (place, Rhp) 
                ; LI (offset_reg, 0)
                ; ADDI (byte_size_offset_reg, size_reg, 3)
                ; ANDI (byte_size_offset_reg, byte_size_offset_reg, -4)
                ; SLLI (word_size_offset_reg, size_reg, 2) ]

    (* For char/bool: Align address to 4-byte boundary by rounding up. *)
    (*                (By adding 3 and clearing 2 LSBs *)
    (* For int and arrays: Multiply logical size by 4, no alignment. *)
    let addSizeToOffset size = match size with
                                | ESByte -> [ ADD  (offset_reg, offset_reg, byte_size_offset_reg) ]
                                | ESWord -> [ ADD  (offset_reg, offset_reg, word_size_offset_reg) ]

    let code2 = List.collect addSizeToOffset (getElemSizes ty)

    (* Make space for array size (+4). Increase Rhp. *)
    (* Save element count in header. *)
    let code3 =
        [ ADDI (offset_reg, offset_reg, 4)
        ; ADD (Rhp, Rhp, offset_reg)
        ; SW (size_reg, place, 0) ]

    code1 @ code2 @ code3

let splitRegList (cutoff : int) (reg_tree_list : reg list) : reg list * reg list * int = 
    let regOrStack (return_reg, return_stack, i) reg = 
      if i < cutoff then (return_reg@[reg], return_stack, i+1)
      else               (return_reg, return_stack@[reg], i+1)
    List.fold (regOrStack) ([], [], 0) reg_tree_list
let storeRegsStack (symb_reg_list : reg list) (reg_stack_list : reg list) (real_reg_list : reg list) (address_reg : reg) : ((Instruction list)  * (Instruction list)) =
    (List.map MV (List.zip real_reg_list symb_reg_list), 
    List.mapi (fun i ret -> SW (ret, address_reg, (4*i))) reg_stack_list)

let loadRegsStack (symb_reg_list : reg List) (reg_stack_list : reg List) (real_reg_list : reg List) (address_reg : reg) : ((Instruction list)  * (Instruction list)) =
    (List.map MV (List.zip symb_reg_list real_reg_list), 
    List.mapi (fun i ret -> LW (ret, address_reg, (4*i))) reg_stack_list)

let moveCodeGen (sw_or_lw : bool) (cutoff : int) (reg_tree : RegTree) (address_reg : reg) : (Instruction list) * int * reg list =
  let reg_tree_list = regTreeTraversal reg_tree
  let (symb_reg_list, reg_stack_list, len) = splitRegList cutoff reg_tree_list
 
  let stack_offset = 4 * (len - cutoff)
  if stack_offset > 2047 then
    raise (MyError(("Number of arguments/return values in function exceeds the largest number available to be saved on stack"), (0,0)))
  
  let real_reg_list = List.mapi (fun i _ -> RN (i + minReg)) symb_reg_list
  
  if sw_or_lw then
    let (move_args_code, store_args_code) = storeRegsStack symb_reg_list reg_stack_list real_reg_list address_reg
    (move_args_code@store_args_code, stack_offset, real_reg_list)
  else
    let (move_args_code, load_args_code) = loadRegsStack symb_reg_list reg_stack_list real_reg_list address_reg
    (move_args_code@load_args_code, stack_offset, real_reg_list)
let storeMoveCode = (moveCodeGen true)
let loadMoveCode = (moveCodeGen false)

let moveStackCode (stack_space : int) (fid : addr) (pos : Position) : Instruction list * Instruction list =
    if stack_space > 0 then ([ADDI (Rsp, Rsp, -stack_space)],[ADDI (Rsp, Rsp, stack_space)]) else ([],[])

(* Passing arguments to called function *)
(* For each register 'r' in 'args', copy them to registers from
   'minReg' and counting up. Assumes that all args will fit into
   caller-saves registers for simplicity *)
let applyRegs  ( fid  : addr
               , args_reg_tree : RegTree list
               , reg_tree: RegTree
               , pos  : Position )
             : Instruction list =
    (* Generate code for moving arguments into registers and onto stack *)
    let (args_code, arg_stack_offset, real_regs) = storeMoveCode maxNumArgRetReg (TupleReg args_reg_tree) Rsp

    (* Generate code for moving return values into registers and down from stack *)
    let (return_code, return_stack_offset, _) = loadMoveCode maxNumArgRetReg reg_tree Rsp

    (* Generate code for moving the stack pointer *)
    let stack_space = max arg_stack_offset return_stack_offset
    let (stack_move_code, stack_move_back_code) = moveStackCode stack_space fid pos

    stack_move_code
    @ args_code
    @ [ JAL ("f."+fid,real_regs) ]
    @ return_code
    @ stack_move_back_code

(* Compile 'e' under bindings 'vtable', putting the result in register tree 'reg_tree'. *)
let rec compileExp  (e      : TypedExp)
                    (vtable : VarTable)
                    (reg_tree  : RegTree)
                  : Instruction list =
  match e with
  | Constant (IntVal n, pos) ->
      [ LI ((unpackRegTreeSingle reg_tree), n) ] (* assembler will generate appropriate
                           instruction sequence for any value n *)
  | Constant (BoolVal p, _) ->
      (* TODO project task 1: represent `true`/`false` values as `1`/`0` *)
      //failwith "Unimplemented code generation for boolean constants"
      match p with
        | true -> [ LI ((unpackRegTreeSingle reg_tree), 1)]
        | false -> [ LI ((unpackRegTreeSingle reg_tree), 0)]
  | Constant (CharVal c, pos) ->
      [ LI ((unpackRegTreeSingle reg_tree), int c) ]
  | Constant (TupleVal (_), _) -> failwith "Tuple constants not yet implemented."
  (* Create/return a label here, collect all string literals of the program
     (in stringTable), and create them in the data section before the heap *)

  | StringLit (strLit, pos) ->
    (* Convert string literal into label; only use valid characters. *)
    let normalChars =
        String.map (fun c -> if System.Char.IsLetterOrDigit c then c else 'X') strLit
    let str0  = normalChars.Substring(0, min 7 normalChars.Length)
    let label = newName ("s."+str0)
    stringTable := (label, strLit) :: !stringTable
    [ LA ((unpackRegTreeSingle reg_tree), label)
    ; COMMENT (label + ": string \"" + toCString strLit + "\"") ]

  | Constant (ArrayVal (vs, tp), pos) ->
    (* Create corresponding ArrayLit expression to re-use code. *)
    let arraylit = ArrayLit (List.map (fun v -> Constant (v, pos)) vs, tp, pos)
    compileExp arraylit vtable reg_tree

  | ArrayLit (elems, tp, pos) ->
    let elem_sizes = getElemSizes tp
    let size_reg  = newReg "size"
    let addr_reg_tree  = newRegTree "addr" tp
    let tmp_reg_tree   = newRegTree "tmp" tp
    let place = unpackRegTreeSingle reg_tree
    let byte_size_offset_reg = newReg "byte_size_offset"
    let word_size_offset_reg = newReg "word_size_offset"

    (* Store size of literal in size_reg, dynamically allocate that. *)
    (* Let addr_reg contain the address for the first array element. *)
    let header  = [ LI (size_reg, List.length elems) ]  @
                  dynalloc (size_reg, place, tp)
    
    (* Start addresses of each of the "sub"-arrays are stored in addr_reg *)
    let offsets_code = [ ADDI (byte_size_offset_reg, size_reg, 3)
                       ; ANDI (byte_size_offset_reg, byte_size_offset_reg, -4)
                       ; SLLI (word_size_offset_reg, size_reg, 2) ] // size * 4

    let start_addresses_code =
      let addr_regs = regTreeTraversal addr_reg_tree
      let addr_offset_code = 
        match addr_regs with
          | r::rs -> [ ADDI (r, place, 4) ]
          | [] -> [] //failwith "Arrays of the empty tuple not yet implemented."
      let choose_offset_reg = function
          | ESByte -> byte_size_offset_reg
          | ESWord -> word_size_offset_reg
      let rec compileStartAddressesHelper elem_sizes addr_regs code =
        match (elem_sizes, addr_regs) with
          | (esz1::eszs, a1::a2::ass) ->
            compileStartAddressesHelper (eszs) (a2::ass) (code @ [ADD (a2, a1, (choose_offset_reg esz1))])
          | _ -> code
      addr_offset_code @ compileStartAddressesHelper elem_sizes addr_regs []

    let compileElem elem_exp =
      let elem_code = compileExp elem_exp vtable tmp_reg_tree
      let tmp_regs  = regTreeTraversal tmp_reg_tree
      let addr_regs = regTreeTraversal addr_reg_tree
      elem_code @
      List.collect (fun (tmp, addr, elem_size) ->
                     [ Store elem_size (tmp, addr, 0)
                     ; ADDI (addr, addr, elemSizeToInt elem_size)]
                   ) (List.zip3 tmp_regs addr_regs elem_sizes) 
    
    let elems_code = List.collect compileElem elems
    header @ offsets_code @ start_addresses_code @ elems_code
  
  | TupleLit (exps, tp, pos) ->
    let reg_tree = unpackRegTreeTuple reg_tree
    List.map2 (fun e p -> compileExp e vtable p) exps reg_tree
    |> List.concat
  
  | Var (vname, pos) ->
    let rec mvRegTrees code from_reg_tree to_reg_tree =
      match (from_reg_tree, to_reg_tree) with
        | (TupleReg from_reg_tree, TupleReg to_reg_tree) -> 
          List.fold2 mvRegTrees code from_reg_tree to_reg_tree
        | (Place fromReg, Place toReg) -> 
          code@[MV (toReg, fromReg)]
        | _ -> raise (MyError ("Mismatch of placeReg structures " + vname, pos))
    match SymTab.lookup vname vtable with
      | None -> raise (MyError ("Name " + vname + " not found", pos))
      | Some from ->
        mvRegTrees [] from reg_tree

  | Plus (e1, e2, pos) ->
      let t1 = newReg "plus_L"
      let t2 = newReg "plus_R"
      let code1 = compileExp e1 vtable (Place t1)
      let code2 = compileExp e2 vtable (Place t2)
      code1 @ code2 @ [ADD ((unpackRegTreeSingle reg_tree),t1,t2)]

  | Minus (e1, e2, pos) ->
      let t1 = newReg "minus_L"
      let t2 = newReg "minus_R"
      let code1 = compileExp e1 vtable (Place t1)
      let code2 = compileExp e2 vtable (Place t2)
      code1 @ code2 @ [SUB ((unpackRegTreeSingle reg_tree),t1,t2)]

  (* TODO project task 1:
     Look in `AbSyn.fs` for the expression constructors `Times`, ...
     `Times` is very similar to `Plus`/`Minus`.
     For `Divide`, you may ignore division by zero for a quick first
     version, but remember to come back and clean it up later.
     `Not` and `Negate` are simpler; you can use `XORI` for `Not`
  *)
  | Times (e1, e2, pos) ->
      let t1 = newReg "times_L"
      let t2 = newReg "times_R"
      let code1 = compileExp e1 vtable (Place t1)
      let code2 = compileExp e2 vtable (Place t2)
      code1 @ code2 @ [MUL ((unpackRegTreeSingle reg_tree),t1,t2)]

  | Divide (e1, e2, (line, _)) ->
      let t1 = newReg "divide_L"
      let t2 = newReg "divide_R"
      let code1 = compileExp e1 vtable (Place t1)
      let code2 = compileExp e2 vtable (Place t2)

      let safe_lab = newLab "safe"
      let check_not_zero = [ BNE (t2, Rzero, safe_lab)
                      ; LI (Ra0, line)
                      ; LA (Ra1, "m.DivZero")
                      ; J "p.RuntimeError"
                      ; LABEL (safe_lab)
                      ]
      code2@check_not_zero@code1@[DIV ((unpackRegTreeSingle reg_tree), t1, t2)]

  | Not (e, pos) ->
      let t = newReg "not_R"
      let code = compileExp e vtable (Place t)
      code @ [XORI ((unpackRegTreeSingle reg_tree),t,1)]

  | Negate (e, pos) ->
      let t = newReg "negate_R"
      let code = compileExp e vtable (Place t)
      code @ [SUB ((unpackRegTreeSingle reg_tree),Rzero, t)]

  | Let (pat, e1, tp, e2, pos) ->
      let (code1, vtable1) = compilePat pat e1 tp vtable
      let code2 = compileExp e2 vtable1 reg_tree
      code1 @ code2

  | If (e1, e2, e3, pos) ->
      let thenLabel = newLab "then"
      let elseLabel = newLab "else"
      let endLabel = newLab "endif"
      let code1 = compileCond e1 vtable thenLabel elseLabel
      let code2 = compileExp e2 vtable reg_tree
      let code3 = compileExp e3 vtable reg_tree
      code1 @ [LABEL thenLabel] @ code2  @
        [ J endLabel; LABEL elseLabel ] @
        code3 @ [LABEL endLabel]

  | Apply (f, args_tps, pos) ->
      (* Convention: args in regs (minReg..maxCaller), result in Rrv *)
      let (args, tps) = List.unzip args_tps
      let compileArg arg tp =
            let arg_reg_tree = newRegTree "arg" tp
            (arg_reg_tree, compileExp arg vtable arg_reg_tree)
      let (arg_reg_trees, argcode) = List.unzip (List.map2 compileArg args tps)
      let applyCode = applyRegs(f, arg_reg_trees, reg_tree, pos)
      List.concat argcode @  (* Evaluate args *)
                  applyCode  (* Jump to function and store result in reg_tree *)

  (* dirty I/O. Read and Write: supported for basic types: Int, Char,
     via system calls. Write of Bool and Array(Chars) is also
     supported. The others are the user's responsibility.
  *)
  | Read(tp, pos) ->
      let place = unpackRegTreeSingle reg_tree
      match tp with
        | Int  -> [ JAL ("p.getint", [])
                  ; MV (place, Rrv)
                  ]
        | Char -> [ JAL ("p.getchar", [])
                  ; MV (place, Rrv)
                  ]
        | _ -> raise (MyError("Read of an unsupported type: " + ppType tp, pos))

  | Write(e, tp, pos) ->
    let tmp = newRegTree "tmp" tp
    let tmp_reg = unpackRegTreeSingle tmp
    let codeexp = compileExp e vtable tmp @ [ MV ((unpackRegTreeSingle reg_tree), tmp_reg) ]
    match tp with
      | Int  -> codeexp @ [ MV(Ra0,(unpackRegTreeSingle reg_tree)); JAL("p.putint", [Ra0]) ]
      | Char -> codeexp @ [ MV(Ra0,(unpackRegTreeSingle reg_tree)); JAL("p.putchar",[Ra0]) ]
      | Bool ->
          let tlab = newLab "wBoolF"
          codeexp @
           [ LA (Ra0, "s.true")
           ; BNE ((unpackRegTreeSingle reg_tree), Rzero, tlab)
           ; LA (Ra0, "s.false")
           ; LABEL tlab
           ; JAL ("p.putstring", [Ra0])
           ]

      | Array Char ->
           codeexp @ [ MV (Ra0, tmp_reg)
                     ; JAL("p.putstring", [Ra0]) ]
      | _ -> raise (MyError("Write of an unsupported type: " + ppType tp, pos))

  (* Comparison checking, later similar code for And and Or. *)
  | Equal (e1, e2, pos) ->
      let t1 = newReg "eq_L"
      let t2 = newReg "eq_R"
      let code1 = compileExp e1 vtable (Place t1)
      let code2 = compileExp e2 vtable (Place t2)
      let falseLabel = newLab "false"
      let place = unpackRegTreeSingle reg_tree
      code1 @ code2 @
       [ LI (place, 0)
       ; BNE (t1,t2,falseLabel)
       ; LI (place, 1)
       ; LABEL falseLabel
       ]

  | Less (e1, e2, pos) ->
      let t1 = newReg "lt_L"
      let t2 = newReg "lt_R"
      let code1 = compileExp e1 vtable (Place t1)
      let code2 = compileExp e2 vtable (Place t2)
      code1 @ code2 @ [SLT ((unpackRegTreeSingle reg_tree),t1,t2)]

  (* TODO project task 1:
        Look in `AbSyn.fs` for the expression constructors of `And` and `Or`.
        The implementation of `And` and `Or` is more complicated than `Plus`
        because you need to ensure the short-circuit semantics, e.g.,
        in `e1 || e2` if the execution of `e1` will evaluate to `true` then
        the code of `e2` must not be executed. Similarly for `And` (&&).
  *)
  | And (e1, e2, pos) ->
      let end_and = newLab "end_and"
      let t1 = newReg "and_L"
      let code1 = compileExp e1 vtable (Place t1)
      let code2 = compileExp e2 vtable reg_tree
      [LI ((unpackRegTreeSingle reg_tree), 0)]@code1@[BEQ (t1, Rzero, end_and)]@code2@[LABEL end_and]

  | Or (e1, e2, pos) ->
      let end_or = newLab "end_or"
      let t1 = newReg "or_L"
      let code1 = compileExp e1 vtable (Place t1)
      let code2 = compileExp e2 vtable reg_tree
      [LI ((unpackRegTreeSingle reg_tree), 1)]@code1@[BNE (t1, Rzero, end_or)]@code2@[LABEL end_or]

  (* Indexing:
     1. generate code to compute the index
     2. check index within bounds
     3. add the start address with the index
     4. get the element at that address
   *)
  | Index (arr_name, i_exp, ty, pos) ->
      // STEPS:
      // 1: Calculate index.
      // 2: Get original address
      // 2.x: For each tuple element load what is on address and then offset to next
      // 2.x...: Maybe we both need the word_size_offset and byte_size_offset as well as word_index_offset and byte_index_offset
      
      let ind_reg  = newReg "arr_ind"
      let ind_code = compileExp i_exp vtable (Place ind_reg)
      let word_ind_offset_reg = newReg "word_offset_index"
      let byte_size_offset_reg = newReg "byte_size_offset"
      let word_size_offset_reg = newReg "word_size_offset"
      let subarray_addr_reg = newReg "subarray_addr_reg"
      let arr_reg  = newReg "arr_data"

      (* Let arr_reg be the start of the data segment *)
      let arr_beg =
            match SymTab.lookup arr_name vtable with
              | Some (Place reg_name) -> reg_name
              | None | _ -> raise (MyError ("Name " + arr_name + " not found", pos))
      let init_code = [ ADDI (subarray_addr_reg, arr_beg, 4) ]

      (* code to check bounds *)
      let (check_code, size_reg) = checkBounds(arr_beg, ind_reg, pos)
      let offset_code = [ SLLI (word_ind_offset_reg, ind_reg, 2)
                        ; ADDI (byte_size_offset_reg, size_reg, 3)
                        ; ANDI (byte_size_offset_reg, byte_size_offset_reg, -4)
                        ; SLLI (word_size_offset_reg, size_reg, 2) ]
      
      let load_code =
        let load_code_helper (elem_size, reg) =
          match elem_size with
            | ESByte ->
              [ ADD (arr_reg, subarray_addr_reg, ind_reg)
              ; LBU (reg, arr_reg, 0)
              ; ADD (subarray_addr_reg, subarray_addr_reg, byte_size_offset_reg)
              ]
            | ESWord ->
              [ ADD (arr_reg, subarray_addr_reg, word_ind_offset_reg)
              ; LW (reg, arr_reg, 0)
              ; ADD (subarray_addr_reg, subarray_addr_reg, word_size_offset_reg)
              ]
              
        let elem_sizes = getElemSizes ty
        let reg_list   = regTreeTraversal reg_tree   
        List.collect load_code_helper (List.zip elem_sizes reg_list)

      ind_code @ init_code @ check_code @ offset_code @ load_code

  (* Second-Order Array Combinators (SOACs):
     iota, map, reduce
  *)
  | Iota (n_exp, (line, _)) ->
      let size_reg = newReg "size"
      let n_code = compileExp n_exp vtable (Place size_reg)
      (* size_reg is now the integer n. *)

      (* Check that array size N >= 0:
         if N >= 0 then jumpto safe_lab
         jumpto "_IllegalArrSizeError_"
         safe_lab: ...
      *)
      let safe_lab = newLab "safe"
      let checksize = [ BGE (size_reg, Rzero, safe_lab)
                      ; LI (Ra0, line)
                      ; LA (Ra1, "m.BadSize")
                      ; J "p.RuntimeError"
                      ; LABEL (safe_lab)
                      ]

      let addr_reg = newReg "addr"
      let i_reg = newReg "i"
      let init_regs = [ ADDI (addr_reg, (unpackRegTreeSingle reg_tree), 4)
                      ; MV (i_reg, Rzero) ]
      (* addr_reg is now the position of the first array element. *)

      (* Run a loop.  Keep jumping back to loop_beg until it is not the
         case that i_reg < size_reg, and then jump to loop_end. *)
      let loop_beg = newLab "loop_beg"
      let loop_end = newLab "loop_end"
      let loop_header = [ LABEL (loop_beg)
                        ; BGE (i_reg, size_reg, loop_end)
                        ]
      (* iota is just 'arr[i] = i'.  arr[i] is addr_reg. *)
      let loop_iota   = [ SW (i_reg, addr_reg, 0) ]
      let loop_footer = [ ADDI (addr_reg, addr_reg, 4)
                        ; ADDI (i_reg, i_reg, 1)
                        ; J loop_beg
                        ; LABEL loop_end
                        ]
      n_code
       @ checksize
       @ dynalloc (size_reg, (unpackRegTreeSingle reg_tree), Int)
       @ init_regs
       @ loop_header
       @ loop_iota
       @ loop_footer

  | Length(arr, _, pos) ->
      let arr_addr = newReg "len_arr"
      let code1    = compileExp arr vtable (Place arr_addr)
      code1 @ [ LW((unpackRegTreeSingle reg_tree), arr_addr, 0) ]

  | Map (farg, arr_exp, elem_type, ret_type, pos) ->
      let src_sizes = getElemSizes elem_type
      let dst_sizes = getElemSizes ret_type
      let size_reg = newReg "size" (* size of input/output array *)
      let arr_reg  = newReg "arr"  (* address of array *)
      let addr_reg_tree = newRegTree "sub_arr_addr" ret_type
      let elem_reg = newReg "elem" (* address of current element *)
      let elem_addr_reg_tree = newRegTree "sub_elem" elem_type
      let arg_reg_tree = newRegTree "arg" elem_type
      let res_reg_tree = newRegTree "res" ret_type
      let arr_code = compileExp arr_exp vtable (Place arr_reg)
      let place = unpackRegTreeSingle reg_tree

      let byte_size_offset_reg = newReg "byte_size_offset"
      let word_size_offset_reg = newReg "word_size_offset"
      let offsets_code =  [ ADDI (byte_size_offset_reg, size_reg, 3)
                          ; ANDI (byte_size_offset_reg, byte_size_offset_reg, -4)
                          ; SLLI (word_size_offset_reg, size_reg, 2) ] // size * 4

      let get_size = [ LW (size_reg, arr_reg, 0) ]

      let start_arr_addresses_code =
        let addr_regs = regTreeTraversal addr_reg_tree
        let addr_offset_code = 
          match addr_regs with
            | r::rs -> [ ADDI (r, place, 4) ]
            | [] -> [] //failwith "Arrays of the empty tuple not yet implemented."
        let choose_offset_reg = function
            | ESByte -> byte_size_offset_reg
            | ESWord -> word_size_offset_reg
        let rec compileStartAddressesHelper elem_sizes addr_regs code =
          match (elem_sizes, addr_regs) with
            | (esz1::eszs, a1::a2::ass) ->
              compileStartAddressesHelper (eszs) (a2::ass) (code @ [ADD (a2, a1, (choose_offset_reg esz1))])
            | _ -> code
        addr_offset_code @ compileStartAddressesHelper dst_sizes addr_regs []
      
      let start_elem_addresses_code =
        let addr_regs = regTreeTraversal elem_addr_reg_tree
        let addr_offset_code = 
          match addr_regs with
            | r::rs -> [ ADDI (r, arr_reg, 4) ]
            | [] -> [] //failwith "Arrays of the empty tuple not yet implemented."
        let choose_offset_reg = function
            | ESByte -> byte_size_offset_reg
            | ESWord -> word_size_offset_reg
        let rec compileStartAddressesHelper elem_sizes addr_regs code =
          match (elem_sizes, addr_regs) with
            | (esz1::eszs, a1::a2::ass) ->
              compileStartAddressesHelper (eszs) (a2::ass) (code @ [ADD (a2, a1, (choose_offset_reg esz1))])
            | _ -> code
        addr_offset_code @ compileStartAddressesHelper src_sizes addr_regs []
      

      let i_reg = newReg "i"
      let init_regs = [ MV (i_reg, Rzero) ]
      let loop_beg = newLab "loop_beg"
      let loop_end = newLab "loop_end"
      let loop_header = [ LABEL (loop_beg)
                        ; BGE (i_reg, size_reg, loop_end)
                        ]
      (* map is 'arr[i] = f(old_arr[i])'. *)
      // let src_size = getElemSize elem_type
      // let dst_size = getElemSize ret_type
      let loop_map =
            //  [ Load src_size (res_reg, elem_reg, 0)
            //  ; ADDI (elem_reg, elem_reg, elemSizeToInt src_size)
            //  ]
            List.collect (fun (elem, addr, elem_size) ->
                     [ Load elem_size (elem, addr, 0)
                     ; ADDI (addr, addr, elemSizeToInt elem_size)]
                   ) (List.zip3 (regTreeTraversal arg_reg_tree) (regTreeTraversal elem_addr_reg_tree) src_sizes)
             @ applyFunArg(farg, [arg_reg_tree], vtable, res_reg_tree, pos)
             @ List.collect (fun (res, addr, elem_size) ->
                     [ Store elem_size (res, addr, 0)
                     ; ADDI (addr, addr, elemSizeToInt elem_size)]
                   ) (List.zip3 (regTreeTraversal res_reg_tree) (regTreeTraversal addr_reg_tree) dst_sizes) 
            //  [ Store dst_size (res_reg, addr_reg, 0)
            //  ; ADDI (addr_reg, addr_reg, elemSizeToInt dst_size)
            //  ]

      let loop_footer =
              [ ADDI (i_reg, i_reg, 1)
              ; J loop_beg
              ; LABEL loop_end
              ]
      arr_code
       @ get_size
       @ dynalloc (size_reg, place, ret_type)
       @ offsets_code
       @ start_arr_addresses_code
       @ start_elem_addresses_code
       @ init_regs
       @ loop_header
       @ loop_map
       @ loop_footer


      // let size_reg = newReg "size" (* size of input/output array *)
      // let arr_reg  = newReg "arr"  (* address of array *)
      // let elem_reg = newReg "elem" (* address of current element *)
      // let res_reg = newReg "res"
      // let arr_code = compileExp arr_exp vtable (Place arr_reg)
      // let place = unpackRegTreeSingle reg_tree

      // let get_size = [ LW (size_reg, arr_reg, 0) ]

      // let addr_reg = newReg "addrg" (* address of element in new array *)
      // let i_reg = newReg "i"
      // let init_regs = [ ADDI (addr_reg, place, 4)
      //                 ; MV (i_reg, Rzero)
      //                 ; ADDI (elem_reg, arr_reg, 4)
      //                 ]
      // let loop_beg = newLab "loop_beg"
      // let loop_end = newLab "loop_end"
      // let loop_header = [ LABEL (loop_beg)
      //                   ; BGE (i_reg, size_reg, loop_end)
      //                   ]
      // (* map is 'arr[i] = f(old_arr[i])'. *)
      // let src_size = getElemSize elem_type
      // let dst_size = getElemSize ret_type
      // let loop_map =
      //        [ Load src_size (res_reg, elem_reg, 0)
      //        ; ADDI (elem_reg, elem_reg, elemSizeToInt src_size)
      //        ]
      //        @ applyFunArg(farg, [Place res_reg], vtable, (Place res_reg), pos)
      //        @
      //        [ Store dst_size (res_reg, addr_reg, 0)
      //        ; ADDI (addr_reg, addr_reg, elemSizeToInt dst_size)
      //        ]

      // let loop_footer =
      //         [ ADDI (i_reg, i_reg, 1)
      //         ; J loop_beg
      //         ; LABEL loop_end
      //         ]
      // arr_code
      //  @ get_size
      //  @ dynalloc (size_reg, place, ret_type)
      //  @ init_regs
      //  @ loop_header
      //  @ loop_map
      //  @ loop_footer

  (* reduce(f, acc, {x1, x2, ...xn}) = f(f(f(acc,x1),x2),...xn) *)
  | Reduce (binop, acc_exp, arr_exp, tp, pos) ->
      let arr_reg  = newReg "arr"   (* address of array *)
      let size_reg = newReg "size"  (* size of input array *)
      let i_reg    = newReg "ind_var"   (* loop counter *)
      let tmp_reg  = newReg "tmp"   (* several purposes *)
      let loop_beg = newLab "loop_beg"
      let loop_end = newLab "loop_end"

      let arr_code = compileExp arr_exp vtable (Place arr_reg)
      let header1 = [ LW(size_reg, arr_reg, 0) ]

      (* Compile initial value into place (will be updated below) *)
      let acc_code = compileExp acc_exp vtable reg_tree

      (* Set arr_reg to address of first element instead. *)
      (* Set i_reg to 0. While i < size_reg, loop. *)
      let loop_code =
              [ ADDI (arr_reg, arr_reg, 4)
              ; MV (i_reg, Rzero)
              ; LABEL (loop_beg)
              ; BGE (i_reg, size_reg, loop_end)
              ]
      (* Load arr[i] into tmp_reg *)
      let elem_size = getElemSize tp
      let load_code =
        [ Load elem_size (tmp_reg, arr_reg, 0)
        ; ADDI (arr_reg, arr_reg, elemSizeToInt elem_size)
        ]
      (* place := binop(place, tmp_reg) *)
      let apply_code =
            applyFunArg(binop, [reg_tree; (Place tmp_reg)], vtable, reg_tree, pos)

      arr_code @ header1 @ acc_code @ loop_code @ load_code @ apply_code @
         [ ADDI(i_reg, i_reg, 1)
         ; J loop_beg
         ; LABEL loop_end
         ]

  (* TODO project task 2:
        `replicate (n, a)`
        `filter (f, arr)`
        `scan (f, ne, arr)`
     Look in `AbSyn.fs` for the shape of expression constructors
        `Replicate`, `Filter`, `Scan`.
     General Hint: write down on a piece of paper the C-like pseudocode
        for implementing them, then translate that to RiscV pseudocode.
     To allocate heap space for an array you may use `dynalloc` defined
        above. For example, if `sz_reg` is a register containing an integer `n`,
        and `ret_type` is the element-type of the to-be-allocated array, then
        `dynalloc (sz_reg, arr_reg, ret_type)` will alocate enough space for
        an n-element array of element-type `ret_type` (including the first
        word that holds the length, and the necessary allignment padding), and
        will place in register `arr_reg` the start address of the new array.
        Since you need to allocate space for the result arrays of `Replicate`,
        `Map` and `Scan`, then `arr_reg` should probably be `place` ...

     `replicate(n,a)`: You should allocate a new (result) array, and execute a
        loop of count `n`, in which you store the value hold into the register
        corresponding to `a` into each memory location corresponding to an
        element of the result array.
        If `n` is less than `0` then remember to terminate the program with
        an error -- see implementation of `iota`.
  *)
  | Replicate (n_exp, a_exp, a_type, (line, _)) ->
      let size_reg = newReg "size"
      let n_code = compileExp n_exp vtable (Place size_reg)
      let safe_lab = newLab "safe"
      let checksize = [ BGE (size_reg, Rzero, safe_lab)
                      ; LI (Ra0, line)
                      ; LA (Ra1, "m.BadSize")
                      ; J "p.RuntimeError"
                      ; LABEL (safe_lab)
                      ]
      let place = unpackRegTreeSingle reg_tree

      let a_reg = newReg "elem"
      let a_code = compileExp a_exp vtable (Place a_reg)

      let addr_reg = newReg "addr"
      let i_reg = newReg "i"
      let init_regs = [ ADDI (addr_reg, place, 4)
                      ; MV (i_reg, Rzero) ] (* addr_reg is now the position of the first array element. *)

      (* Run a loop.  Keep jumping back to loop_beg until it is not the
         case that i_reg < size_reg, and then jump to loop_end. *)
      let loop_beg = newLab "loop_beg"
      let loop_end = newLab "loop_end"
      let loop_header = [ LABEL (loop_beg)
                        ; BGE (i_reg, size_reg, loop_end)
                        ]
      (* iota is just 'arr[i] = i'.  arr[i] is addr_reg. *)
      (* replicate is just 'arr[i] = a' arr[i] is addr_reg *)
      let a_size = getElemSize a_type
      let loop_replicate   = [ Store a_size (a_reg, addr_reg, 0) ]
      let loop_footer = [ ADDI (addr_reg, addr_reg, elemSizeToInt a_size)
                        ; ADDI (i_reg, i_reg, 1)
                        ; J loop_beg
                        ; LABEL loop_end
                        ]
      n_code
       @ checksize
       @ dynalloc (size_reg, place, a_type)
       @ a_code
       @ init_regs
       @ loop_header
       @ loop_replicate
       @ loop_footer

  (* TODO project task 2: see also the comment to replicate.
     (a) `filter(f, arr)`:  has some similarity with the implementation of map.
     (b) Use `applyFunArg` to call `f(a)` in a loop, for every element `a` of `arr`.
     (c) If `f(a)` succeeds (result in the `true` value) then (and only then):
          - set the next element of the result array to `a`, and
          - increment a counter (initialized before the loop)
     (d) It is useful to maintain two array iterators: one for the input array `arr`
         and one for the result array. (The latter increases slower because
         some of the elements of the input array are skipped because they fail
         under the predicate).
     (e) The last step (after the loop writing the elments of the result array)
         is to update the logical size of the result array to the value of the
         counter computed in step (c). You do this of course with a
         `SW(counter_reg, place, 0)` instruction.
  *)
  | Filter (farg, arr_exp, elem_type, pos) ->
      let size_reg = newReg "size" (* size of input/output array *)
      let arr_reg  = newReg "arr"  (* address of array *)
      let elem_addr_reg = newReg "elem_addrg" (* address of current element *)
      let elem_reg = newReg "elem" (* current element *)
      let cond_reg = newReg "cond"
      let arr_code = compileExp arr_exp vtable (Place arr_reg)
      let place = unpackRegTreeSingle reg_tree

      let get_size = [ LW (size_reg, arr_reg, 0) ]

      let new_addr_reg = newReg "addrg" (* address of element in new array *)
      let i_reg = newReg "i"
      let j_reg = newReg "j"
      let init_regs = [ ADDI (new_addr_reg, place, 4)
                      ; MV (i_reg, Rzero)
                      ; MV (j_reg, Rzero)
                      ; ADDI (elem_addr_reg, arr_reg, 4)
                      ]
      let loop_beg = newLab "loop_beg"
      let loop_end = newLab "loop_end"
      let loop_header = [ LABEL (loop_beg)
                        ; BGE (i_reg, size_reg, loop_end)
                        ]
      let elem_size = getElemSize elem_type
      let cond_false = newLab "cond_false"
      let filter_include_elem = [ BEQ (cond_reg, Rzero, cond_false)
                                ; Store elem_size (elem_reg, new_addr_reg, 0)
                                ; ADDI (new_addr_reg, new_addr_reg, elemSizeToInt elem_size)
                                ; ADDI (j_reg, j_reg, 1)
                                ; LABEL cond_false]
      let loop_filter =
             [ Load elem_size (elem_reg, elem_addr_reg, 0)
             ; ADDI (elem_addr_reg, elem_addr_reg, elemSizeToInt elem_size)
             ]
             @ applyFunArg(farg, [Place elem_reg], vtable, (Place cond_reg), pos)
             @ filter_include_elem

      let loop_footer =
              [ ADDI (i_reg, i_reg, 1)
              ; J loop_beg
              ; LABEL loop_end
              ]
      let set_new_array_length_code = [ SW (j_reg, place, 0)]
      arr_code
       @ get_size
       @ dynalloc (size_reg, place, elem_type)
       @ init_regs
       @ loop_header
       @ loop_filter
       @ loop_footer
       @ set_new_array_length_code


  (* TODO project task 2: see also the comment to replicate.
     `scan(f, ne, arr)`: you can inspire yourself from the implementation of
        `reduce`, but in the case of `scan` you will need to also maintain
        an iterator through the result array, and write the accumulator in
        the current location of the result iterator at every iteration of
        the loop.
  *)
  | Scan (binop, e_exp, arr_exp, tp, pos) ->
      let arr_reg = newReg "arr" (* address of input array *)
      let new_arr_reg = newReg "new_arr" (* address of output array *)
      let size_reg = newReg "size" (* size of input (and output) array *)
      let i_reg = newReg "i" (* loop counter *)
      let elem_reg = newReg "elem"
      let new_elem_reg = newReg "tmp" (* to keep the last occurence of e' = f(e, a_i) *) 
      let loop_beg = newLab "loop_beg"
      let loop_end = newLab "loop_end"
      let place = unpackRegTreeSingle reg_tree

      let arr_code = compileExp arr_exp vtable (Place arr_reg)
      let get_size_code = [ LW (size_reg, arr_reg, 0) ]
      let e_code = compileExp e_exp vtable (Place new_elem_reg)
      let init_reg = [ ADDI (arr_reg, arr_reg, 4)
                     ; ADDI (new_arr_reg, place, 4)
                     ; MV (i_reg, Rzero)
                     ]
      let loop_code = [ LABEL loop_beg
                      ; BGE (i_reg, size_reg, loop_end)
                      ]

      let elem_size = getElemSize tp

      let load_code = [ Load elem_size (elem_reg, arr_reg, 0)
                      ; ADDI (arr_reg, arr_reg, elemSizeToInt elem_size)
                      ; ADDI (i_reg, i_reg, 1)
                      ]
      let store_new_elem_code = [ Store elem_size (new_elem_reg, new_arr_reg, 0)
                                ; ADDI (new_arr_reg, new_arr_reg, elemSizeToInt elem_size)
                                ]
      arr_code
      @ get_size_code
      @ e_code
      @ dynalloc (size_reg, place, tp)
      @ init_reg
      @ loop_code
      @ load_code
      @ applyFunArg (binop, [(Place new_elem_reg); (Place elem_reg)], vtable, (Place new_elem_reg), pos)
      @ store_new_elem_code
      @ [ J loop_beg
        ; LABEL loop_end
        ]

and applyFunArg ( ff     : TypedFunArg
                , args   : RegTree list
                , vtable : VarTable
                , reg_tree  : RegTree
                , pos    : Position
                ) : Instruction list =
  match ff with
    | FunName s -> // THESE NEED TO BE ABLE TO HANDLE TUPLES ALSO
          // let tmp_reg = newReg "tmp" 
          // applyRegs(s, args, (Place tmp_reg), pos) @ [MV((unpackRegTreeSingle place), tmp_reg)]
          
          applyRegs(s, args, reg_tree, pos) //@ [MV((unpackRegTreeSingle place), tmp_reg)]

    | Lambda (_, parms, body, lampos) ->
          let rec bindParams parms args vtable' =
              match (parms, args) with
                | (Param (pname,_)::parms', arg::args') ->
                      bindParams parms' args' (SymTab.bind pname arg vtable')
                | _ -> vtable'
          let vtable' = bindParams parms args vtable
          let t = newReg "fun_arg_res"
          compileExp body vtable' reg_tree //(Place t) @ [ MV((unpackRegTreeSingle place), t) ]

(* compile condition *)
and compileCond  (c      : TypedExp)
                 (vtable : VarTable)
                 (tlab   : addr)
                 (flab   : addr)
               : Instruction list =
  let t1 = newReg "cond"
  let code1 = compileExp c vtable (Place t1)
  code1 @ [BNE (t1, Rzero, tlab); J flab]

(* compile let declaration *)
and compilePat  (pat : Pat)
                (e : TypedExp)
                (tp : Type)
                (vtable : VarTable)
              : (Instruction list * VarTable) =
  let reg_tree = newRegTree "let_tmp" tp
  let code = compileExp e vtable reg_tree

  let rec bindRegTree vtable pat reg_tree =
    match (pat, reg_tree) with
      | (Wildcard, _) -> vtable
      | (Variable name, _) -> SymTab.bind name reg_tree vtable
      | (TuplePat pats, TupleReg reg_trees) -> List.fold2 bindRegTree vtable pats reg_trees
      | _ -> failwith "Pattern and type of expression did not match."
  
  (code, (bindRegTree vtable pat reg_tree))
        
(* code for saving and restoring callee-saves registers *)
let rec stackSave (currentReg  : int)
                  (maxReg      : int)
                  (savecode    : Instruction list)
                  (restorecode : Instruction list)
                  (offset      : int)
                : (Instruction list * Instruction list * int) =
    if currentReg > maxReg
    then (savecode, restorecode, offset)  (* done *)
    else let noffset = offset-4 (* adjust offset *)
         stackSave (currentReg+1)
                   maxReg
                   (SW (RN currentReg, Rsp, noffset)
                    :: savecode) (* save register *)
                   (LW (RN currentReg, Rsp, noffset)
                    :: restorecode) (* restore register *)
                   noffset (* next offset *)

(* add function arguments to symbol table *)
and getArgs  (parms   : Param list)
             (vtable  : VarTable)
             (argsp   : reg)
           : (Instruction list * VarTable) =
  (* Makes a list of register trees from the param list*)
  let reg_tree_list = List.map (fun (Param (v,tp)) -> newRegTree ("param_" + v) tp) parms
  (* Make a vtable from bound formal parameters  *)
  let vtable' = List.fold2 (fun vtable (Param (v,tp)) reg_tree -> (SymTab.bind v reg_tree vtable)) vtable parms reg_tree_list
  (* Generate the code for getting args from registers and stack. *)
  let (args_code, _, _) = loadMoveCode maxNumArgRetReg (TupleReg reg_tree_list) argsp
  (args_code, vtable')
  

(* compile function declaration *)
and compileFun (fundec : TypedFunDec) : Prog =
    let (FunDec (fname, resty, args, exp, (line,col))) = fundec
    (* make a vtable from bound formal parameters,
         then evaluate expression in this context, return it *)
    (* arguments passed in registers and on stack, "move" into local vars. *)
    let (argcode, vtable_local) = getArgs args (SymTab.empty ()) Rt1

    let stack_return_location = newReg ("return_location")
    
    (* function return value *)
    let rtmps = newRegTree (fname + "_res") resty
    let body = compileExp exp vtable_local rtmps (* target expr *)

    (* Generator code for moving return value into registers and possibly onto stack.  *)
    let (return_code, _, real_reg_return_list) = storeMoveCode maxNumArgRetReg rtmps stack_return_location

    let (body, _, maxr, spilled) =
            RegAlloc.registerAlloc   (* call register allocator *)
                       ([MV (stack_return_location, Rt1)] @ argcode @ body @ return_code)
                       (Set.ofList real_reg_return_list) minReg maxCaller maxReg 0
    let (savecode, restorecode, offset) = (* save/restore callee-saves *)
            stackSave (maxCaller+1) maxr [] [] (-4(*Rra*) )
    
    [COMMENT ("Function " + fname);
     LABEL ("f."+fname);  (* function label, prevent clashes with internals *)
     SW (Rra, Rsp, -4)]   (* save return address *)
  @ [MV (Rt1, Rsp)]
  @ savecode              (* save callee-saves registers *)
  @ [ADDI (Rsp,Rsp,offset-4*spilled)]   (* Rsp adjustment *)
  @ body                 (* code for function body *)
  @ [ADDI (Rsp,Rsp,-offset+4*spilled)]  (* move Rsp up *)
  @ restorecode           (* restore callee-saves registers *)
  @ [LW (Rra, Rsp, -4);   (* restore return addr *)
     JR (Rra, [])]        (* return *)

(* compile program *)
let compile (funs : TypedProg) : Instruction list =
  stringTable := [("s.true","true"); ("s.false","false")]
  let funsCode = List.concat (List.map compileFun funs)
  let stringdata = List.map buildString (!stringTable)
  let main_prog =
      [TEXT "0x00400000"]
      (* initialize heap pointer *)
    @ [LA (Rhp, "d.heap")]
      (* call main function *)
    @ [JAL ("f.main",[])]
    @ (* terminate execution *)
      [JAL ("p.stop", [])]
      (* code for user functions *)
    @ [COMMENT "User functions"]
    @ funsCode
      (* pre-defined ord: char -> int and chr: int -> char *)
    @ [COMMENT "Library functions in Fasto namespace"]
    @ [LABEL "f.ord"; (* char returned unmodified, interpreted as int *)
       MV (Rrv, RN minReg);
       JR (Rra, [Rrv]);
       LABEL "f.chr"; (* int values are truncated to 8 LSBs *)
       ANDI (Rrv, RN minReg, 255);
       JR (Rra, [Rrv])]
      (* built-in read and write procedures *)
    @ [COMMENT "Internal procedures (for syscalls, etc.)"]
    @ [LABEL "p.putint";
       LI (Rsn, sysPrintInt);
       ECALL;              (* int to print is already in a0 *)
       LI (Rsn, sysPrintString);
       LA (Ra0,"m.space");
       ECALL;              (* follow with a space *)
       JR (Rra,[])]
    @ [LABEL "p.getint";
       LI (Rsn,sysReadInt);
       ECALL;
       JR (Rra,[Rrv])]
    @ [LABEL "p.putchar";
       LI (Rsn, sysPrintChar);
       ECALL;              (* char to print is already in a0 *)
       LI (Rsn, sysPrintString);
       LA (Ra0, "m.space"); (* follow with a space *)
       ECALL;
       JR (Rra,[])
      ]
    @ [LABEL "p.getchar";
       LI (Rsn, sysReadChar);
       ECALL;
       JR (Rra,[Rrv])
      ]
    @ [LABEL "p.putstring";
       LW  (Rt2, Ra0, 0);           (* t2 := M[a0], size of string *)
       ADDI(Rt1, Ra0, 4);           (* t1 := a0 + 4, addr of 1st char      *)
       ADD (Rt2, Rt1, Rt2);         (* t2 := t1 + t2, addr after last char *)
       LI  (Rsn, sysPrintChar);     (* set up syscall # *)
       LABEL "l.ps_begin";
       BGE (Rt1, Rt2, "l.ps_done"); (* while (t1 < t2) { *)
       LBU (Ra0, Rt1, 0);           (*   a0 := M[t1]     *)
       ECALL;                       (*   printchar(a0)   *)
       ADDI(Rt1, Rt1, 1);           (*   t1 = t1 + 1     *)
       J "l.ps_begin";              (* }                 *)
       LABEL "l.ps_done";
       JR (Rra,[])
      ]
    (* Stop execution (normally or due to an error *)
    @ [LABEL "p.stop"
       LI (Rsn, sysExit2);
       LI (Ra0, 0);                 (* successful exit *)
       ECALL                        (* does not return! *)
      ]
    @ (* Fixed code for reporting runtime errors.
         expects source line number in Ra0, pointer to error message in Ra1 *)
      [LABEL "p.RuntimeError";
       MV (Rt1, Ra0); // stash a0 for later
       LI (Rsn, sysPrintString);
       LA (Ra0, "m.RunErr"); (* intro text *)
       ECALL;
       LI (Rsn, sysPrintInt);
       MV (Ra0, Rt1); (* line number *)
       ECALL;
       LI (Rsn, sysPrintString);
       LA (Ra0, "m.colon_space");
       ECALL;
       MV (Ra0, Ra1); (* message string *)
       ECALL;
       LA (Ra0, "m.nl");
       ECALL;
       JAL ("p.stop", [])] (* doesn't return *)
    @
       [DATA "";
        COMMENT "Fixed strings for runtime I/O";
        LABEL "m.RunErr";
        ASCIIZ "Runtime error at line ";
        LABEL "m.colon_space";
        ASCIIZ ": ";
        LABEL "m.nl";
        ASCIIZ "\n";
        LABEL "m.space";
        ASCIIZ " "]
    @
       [COMMENT "Message strings for specific errors";
        LABEL "m.BadSize";
        ASCIIZ "negative array size";
        LABEL "m.BadIndex";
        ASCIIZ "array index out of bounds"
        LABEL "m.DivZero";
        ASCIIZ "division by zero"
       ]
    @ (* Collected string literals from Fasto program *)
       (COMMENT "String literals (including lengths) from program" ::
        List.concat stringdata)
      (* Heap (to allocate arrays in, word-aligned) *)
      (* Note: no overflow checks... *)
    @ [ALIGN 2;
       COMMENT "Space for Fasto heap";
       LABEL "d.heap";
       SPACE 100000]
  main_prog
