(* RISC-V Code generator for Fasto, adapted from MIPS *)

module CodeGen

(*
    compile : TypedProg -> Instruction list

    (* for debugging *)
    compileExp : MonomorphizedExp
              -> SymTab<reg>
              -> reg
              -> Instruction list
*)

open AbSyn
open RiscV

exception MyError of string * Position

type RegTree = TupleReg of (RegTree list) | Place of reg

type VarTable = SymTab.SymTab<RegTree>
type PureConsOffsetTable = SymTab.SymTab<int> // This saves the index into the pure constructor table for each pure constructor.
type ConstantTables = { ttab: TypeTable<AbsType>; ctab: ConsTable ; pcofftab : PureConsOffsetTable}

type WriteOrEqual = W | EQ
type OtherCodeSections = { jump_tables : Instruction list ; sum_type_write_equal_functions_code : Instruction list ; sum_type_write_equal_fun_table : Map<(TypeName*(Type list)*WriteOrEqual), addr> ; constructor_str_table : Map<TypeName, addr> ; constructor_strings_table : (addr*ConsName) list }
let mutable other_code_sections = { jump_tables = [] ; sum_type_write_equal_functions_code = [] ; sum_type_write_equal_fun_table = Map.empty ; constructor_str_table = Map.empty ; constructor_strings_table = [] }

// type TypeDec<'T>  = TypeName*((TypeParam list)*TypeInTypeDec<'T>)
let pureConsOffsetTable (tdecs : TypeDec<AbsType> list) : PureConsOffsetTable * (Instruction list) =
  let (num_pc, pc_offset_lst, pc_id_lst) =
    List.fold ( fun (num_pc, pc_offset_lst, pc_id_lst) (_, (_, tp_in_tp_dec)) ->
      match tp_in_tp_dec with
      | Alias _ -> failwith "There should be no Aliases after TypeCheck."
      | Sum cons_tp_opt_lst ->
        let (_, num_pc, pc_offset_lst, pc_id_lst) = 
          List.fold ( fun (cons_id, num_pc, pc_offset_lst, pc_id_lst) (cons, tp_opt) ->
            match tp_opt with
            | Some _ -> (cons_id+1, num_pc, pc_offset_lst, pc_id_lst)
            | None -> (cons_id+1, num_pc+1, (cons, num_pc)::pc_offset_lst, cons_id::pc_id_lst)
          ) (0, num_pc, pc_offset_lst, pc_id_lst) cons_tp_opt_lst
        (num_pc, pc_offset_lst, pc_id_lst)
    ) (0, [], []) tdecs
  if num_pc > 0 then
    if num_pc*4 > 2047 then raise (MyError(("Number of Constructors with no arguments is larger than that what we can save in a WORD data instruction."), (0,0)))
    else (SymTab.fromList pc_offset_lst, [LABEL "d.PureConsTable" ; WORD (List.rev pc_id_lst)])
  else (SymTab.empty(), [])

let loadPureConsAddress offset (place : reg)  : Instruction list =
  [LA (place, "d.PureConsTable") ; ADDI (place, place, 4*offset)]


// COPIED FROM TypeChecker:
let rec substituteTypeVars tvtab abstp =
  match abstp with
  | Base btp -> Base btp
  | Array abstp -> Array (substituteTypeVars tvtab abstp)
  | Tuple asbtps -> Tuple (List.map (substituteTypeVars tvtab) asbtps)
  | TypeVar s ->
    match SymTab.lookup s tvtab with
    | Some abstp -> abstp
    | None -> failwith "Type variable not bound to type. Should have been caught by above if-statement."
  | TypeId (tp_id, tp_args) ->
    TypeId (tp_id, List.map (substituteTypeVars tvtab) tp_args)


let predefinedFunctions = ["ord" ; "chr"]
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
  | Base Int | Base Bool | Base Char | Array _ | TypeId _ -> // Sum is also here since let-statement's "type" will be the SumType.
    Place (newReg name)
  | Tuple tps ->
    TupleReg (List.map (newRegTree name) tps)
  | TypeVar e -> impossible e

let rec copyRegTree (new_name : string) (reg_tree : RegTree) : RegTree =
  match reg_tree with
  | Place _ -> Place (newReg new_name)
  | TupleReg reg_trees -> TupleReg (List.map (copyRegTree new_name) reg_trees)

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

let paramToRegTree parm =
  let (pat, tp) = match parm with Param (pat, tp) -> (pat, tp)
  let rec patToRegTree pat tp =
    match (pat, tp) with
    | (Variable v, tp) -> newRegTree ("param_" + v) tp
    | (TuplePat pats, Tuple tps) -> TupleReg (List.map2 patToRegTree pats tps)
    | (_, tp) -> newRegTree "param_wildcard" tp
  patToRegTree pat tp

let rec bindRegTreeToPat pos vtable pat reg_tree : VarTable =
  match (pat, reg_tree) with
  | (Wildcard, _) -> vtable
  | (Variable pname, rt) -> (SymTab.bind pname rt vtable)
  | (TuplePat pats, TupleReg regs) ->
    List.fold2 (bindRegTreeToPat pos) vtable pats regs
  | _ -> raise (MyError ("Pattern does not match expected type of parameter." , pos))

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

let maxNumArgRetReg = (maxCaller-minReg)+1    (* highest number of arguments/return values that can be stored exclusively in registers *)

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
    | Base Char  -> ESByte
    | Base Bool  -> ESByte
    | _          -> ESWord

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

let storeRegsStack (symb_reg_list : reg list) (reg_stack_list : reg list) (real_reg_list : reg list) (address_reg : reg) (offset : int) : ((Instruction list)  * (Instruction list)) =
    (List.map MV (List.zip real_reg_list symb_reg_list), 
    List.mapi (fun i ret -> SW (ret, address_reg, (4*i-offset))) reg_stack_list)

let loadRegsStack (symb_reg_list : reg List) (reg_stack_list : reg List) (real_reg_list : reg List) (address_reg : reg) (offset : int) : ((Instruction list)  * (Instruction list)) =
    (List.map MV (List.zip symb_reg_list real_reg_list), 
    List.mapi (fun i ret -> LW (ret, address_reg, (4*i-offset))) reg_stack_list)

let moveCodeGen load_or_store_fun (cutoff : int) (reg_tree : RegTree) (address_reg : reg) (offset : int) : (Instruction list) * int * reg list =
  let reg_tree_list = regTreeTraversal reg_tree
  let len = List.length reg_tree_list
  let (symb_reg_list, reg_stack_list) = if len > cutoff then List.splitAt cutoff reg_tree_list else (reg_tree_list, [])
  
  let stack_offset = max (4 * (len - cutoff)) 0
  if stack_offset > 2047 then
    raise (MyError(("Number of arguments/return values in function exceeds the largest number available to be saved on stack"), (0,0)))
  
  let real_reg_list = List.mapi (fun i _ -> RN (i + minReg)) symb_reg_list

  let (move_args_code, load_or_store_args_code) = load_or_store_fun symb_reg_list reg_stack_list real_reg_list address_reg offset
  (move_args_code@load_or_store_args_code, stack_offset, real_reg_list)

let storeMoveCode = (moveCodeGen storeRegsStack)
let loadMoveCode = (moveCodeGen loadRegsStack)

let moveStackCode (stack_space : int) (fid : addr) (pos : Position) : Instruction list * Instruction list =
    if stack_space > 0 then ([ADDI (Rsp, Rsp, -stack_space)],[ADDI (Rsp, Rsp, stack_space)]) else ([],[])

let compileOffsetRegsCode (size_reg : reg) (byte_size_offset_reg : reg) (word_size_offset_reg: reg) (elem_sizes : ElemSize list) : Instruction list = 
  let byte_offset_code = [ ADDI (byte_size_offset_reg, size_reg, 3)
                         ; ANDI (byte_size_offset_reg, byte_size_offset_reg, -4)]
  let word_offset_code = [SLLI (word_size_offset_reg, size_reg, 2) ]
  let offsets_code = Set.fold (fun code es ->
                                match es with
                                | ESByte -> code@byte_offset_code
                                | ESWord -> code@word_offset_code
                              ) [] (Set.ofList elem_sizes)
  offsets_code

let compileArrayAddresses (addr_reg_list : reg list) (byte_size_offset_reg : reg) (word_size_offset_reg: reg) (elem_sizes : ElemSize list) (place : reg) : Instruction list =
  let addr_offset_code = 
    match addr_reg_list with
    | r::rs -> [ ADDI (r, place, 4) ]
    | [] -> [] //failwith "Arrays of the empty tuple not yet implemented."
  let choose_offset_reg = function
    | ESByte -> byte_size_offset_reg
    | ESWord -> word_size_offset_reg
      
  let rec compileStartAddressesHelper elem_sizes addr_reg_list code =
    match (elem_sizes, addr_reg_list) with
    | (esz1::eszs, a1::a2::ass) ->
      compileStartAddressesHelper (eszs) (a2::ass) (code @ [ADD (a2, a1, (choose_offset_reg esz1))])
    | _ -> code
  addr_offset_code @ compileStartAddressesHelper elem_sizes addr_reg_list []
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
            : Instruction list * reg List =
    let addr_reg_list = newRegTree "addr_reg_list" ty |> regTreeTraversal
    let elem_sizes = getElemSizes ty
    let offset_reg = newReg "offset" (* Register storing number of bytes to be allocated *)
    let tmp_reg = newReg "tmp"
    
    let byte_size_offset_reg = newReg "byte_size_offset"
    let word_size_offset_reg = newReg "word_size_offset"
    let init_offset_regs_code = compileOffsetRegsCode size_reg byte_size_offset_reg word_size_offset_reg elem_sizes
    let arr_addr_code = compileArrayAddresses addr_reg_list byte_size_offset_reg word_size_offset_reg elem_sizes place
    let elem_size_counts = List.countBy id (getElemSizes ty) |> Map.ofList
    
    (* Use current Rhp as allocation address. *)
    (* For char/bool: Align address to 4-byte boundary by rounding up. *)
    (*                (By adding 3 and clearing 2 LSBs *)
    (* For int and arrays: Multiply logical size by 4, no alignment. *)

    (* Make space for array size (+4). Increase Rhp. *)
    (* Save element count in header. *)
    let allocate_code = [ MV (place, Rhp) 
                        ; LI (offset_reg, 0) ]
                        @ match Map.tryFind ESByte elem_size_counts with
                          | Some n -> [ LI   (tmp_reg, n)
                                      ; MUL  (tmp_reg, tmp_reg, byte_size_offset_reg)
                                      ; ADD  (offset_reg, offset_reg, tmp_reg) ]
                          | None -> []
                        @ match Map.tryFind ESWord elem_size_counts with
                          | Some n -> [ LI   (tmp_reg, n)
                                      ; MUL  (tmp_reg, tmp_reg, word_size_offset_reg)
                                      ; ADD  (offset_reg, offset_reg, tmp_reg) ]
                          | None -> []
                        @
                        [ ADDI (offset_reg, offset_reg, 4)
                        ; ADD (Rhp, Rhp, offset_reg)
                        ; SW (size_reg, place, 0) ]

    (init_offset_regs_code @ allocate_code @ arr_addr_code, addr_reg_list)

let allocSumType (place : reg)
                 (sat_data_tp_opt : Type option) =
  // One word for cons_id
  // x words for sat_data_tp_opt
  // Calculate amount of data to be allocated.
  let words = 1 + (match sat_data_tp_opt with
                  | Some sat_data_tp ->
                    getElemSizes sat_data_tp
                    |> List.length // This is needed since all elements of a tuple must be word aligned.
                  | None -> 0)
  [ MV (place, Rhp)
  ; ADDI (Rhp, Rhp, 4*words)]

let compileAddIndexToAddresses (addr_reg_list : reg list) (byte_ind_reg : reg) (elem_sizes : ElemSize list) : Instruction list =
  let word_ind_reg = newReg "word_offset_index"
  let init_code = [SLLI (word_ind_reg, byte_ind_reg, 2)]
  let choose_index_reg = function
      | ESByte -> byte_ind_reg
      | ESWord -> word_ind_reg
  let addIndexToAddress elem_size addr_reg = ADD (addr_reg, addr_reg, (choose_index_reg elem_size))
  let index_code = List.map2 addIndexToAddress elem_sizes addr_reg_list
  init_code @ index_code

let compileStartArrayAddresses (addr_reg_list : reg list) (size_reg : reg) (elem_sizes : ElemSize list) (place : reg) : Instruction list = 
  let byte_size_offset_reg = newReg "byte_size_offset"
  let word_size_offset_reg = newReg "word_size_offset"
  let init_offset_regs_code = compileOffsetRegsCode size_reg byte_size_offset_reg word_size_offset_reg elem_sizes
  init_offset_regs_code @ compileArrayAddresses addr_reg_list byte_size_offset_reg word_size_offset_reg elem_sizes place

let compileIndexedArrayAddresses (addr_reg_list : reg list) (size_reg : reg) (elem_sizes : ElemSize list) (place : reg) (byte_ind_reg : reg) : Instruction list = 
  compileStartArrayAddresses addr_reg_list size_reg elem_sizes place
  @ compileAddIndexToAddresses addr_reg_list byte_ind_reg elem_sizes 

let storeLoadAtAddressesHelper (sources : reg list) (addresses : reg list) (sizes : ElemSize list) (f : ElemSize -> reg * reg * imm -> Instruction) : Instruction list =
  List.collect (fun (elem, addr, elem_size) ->
                     [ f elem_size (elem, addr, 0) ]
                   ) (List.zip3 sources addresses sizes) 

let storeRegsAtAddresses (sources : RegTree) (addresses : reg list) (sizes : ElemSize list) : Instruction list =
  storeLoadAtAddressesHelper (regTreeTraversal sources) addresses sizes Store

let loadRegsFromAddresses (destinations : RegTree) (addresses : reg list) (sizes : ElemSize list) : Instruction list =
  storeLoadAtAddressesHelper (regTreeTraversal destinations) addresses sizes Load
  
let incrementAddressesByElemSize (addresses : reg list) (sizes : ElemSize list) : Instruction list =
  List.collect (fun (addr, elem_size) ->
                     [ADDI (addr, addr, elemSizeToInt elem_size)]
                   ) (List.zip addresses sizes)

let compileLoopFooterHeaderSOAC (size_reg : reg) : list<Instruction> * list<Instruction> * reg =
  let i_reg    = newReg "i"
  let loop_beg = newLab "loop_beg"
  let loop_end = newLab "loop_end"
  let loop_header = [ MV (i_reg, Rzero)
                    ; LABEL (loop_beg)
                    ; BGE (i_reg, size_reg, loop_end)
                    ]

  let loop_footer = [ ADDI (i_reg, i_reg, 1)
                    ; J loop_beg
                    ; LABEL loop_end
                    ]
  (loop_header, loop_footer, i_reg)

let applyRegs  ( fid  : addr
               , args_reg_tree : RegTree list
               , reg_tree: RegTree
               , pos  : Position )
             : Instruction list =
    (* Generate code for moving arguments into registers and onto stack *)
    let arg_stack_offset    =  max (4 * ((TupleReg args_reg_tree |> regTreeTraversal |> List.length) - maxNumArgRetReg)) 0
    let return_stack_offset = max (4 * ((reg_tree |> regTreeTraversal |> List.length) - maxNumArgRetReg)) 0
    let stack_space = max arg_stack_offset return_stack_offset
    let (args_code, _, real_regs) = storeMoveCode maxNumArgRetReg (TupleReg args_reg_tree) Rsp stack_space

    (* Generate code for moving return values into registers and down from stack *)
    let (return_code, _, _) = loadMoveCode maxNumArgRetReg reg_tree Rsp stack_space

    (* Generate code for moving the stack pointer *)
    let (stack_move_code, stack_move_back_code) = moveStackCode stack_space fid pos

    args_code
    @ stack_move_code
    @ [ JAL ("f."+fid,real_regs) ]
    @ stack_move_back_code
    @ return_code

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


(* Compile 'e' under bindings 'vtable', putting the result in register tree 'reg_tree'. *)
let rec compileExp  (const_tabs : ConstantTables)
                    (e          : MonomorphizedExp)
                    (vtable    : VarTable)
                    (reg_tree  : RegTree)
                  : Instruction list =
  let (ttab, ctab, pcofftab) = (const_tabs.ttab, const_tabs.ctab, const_tabs.pcofftab)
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
  | Constant (TupleVal (vals), pos) -> failwith "Tuple constants should never appear in codegen"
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
    compileExp const_tabs arraylit vtable reg_tree
  | Constant (SumVal (cons, vopt, tp), pos) -> failwith "Sum value constants should never appear in codegen"
  | ArrayLit (elems, tp, pos) ->
    let elem_sizes = getElemSizes tp
    let size_reg  = newReg "size"
    let tmp_reg_tree   = newRegTree "tmp" tp
    let place = unpackRegTreeSingle reg_tree
    let (dynalloc_code, addr_regs) = dynalloc (size_reg, place, tp)
    (* Store size of literal in size_reg, dynamically allocate that. *)
    (* Let addr_reg contain the address for the first array element. *)
    let header  = [ LI (size_reg, List.length elems) ]  @
                  dynalloc_code

    let compileElem elem_exp =
      compileExp const_tabs elem_exp vtable tmp_reg_tree
      @ storeRegsAtAddresses tmp_reg_tree addr_regs elem_sizes
      @ incrementAddressesByElemSize addr_regs elem_sizes
    
    let elems_code = List.collect compileElem elems
    header @ elems_code
  
  | TupleLit (exps, tp, pos) ->
    let reg_tree = unpackRegTreeTuple reg_tree
    List.map2 (fun e p -> compileExp const_tabs e vtable p) exps reg_tree
    |> List.concat
  
  | SumLit (cons, tp_args_opt, exp_opt, pos) ->
    // Sum of (((ConsName * (GType<'V> option)) list))
    let tp_id =
      match SymTab.lookup cons ctab with
      | Some tp_id -> tp_id
      | None -> failwith "Constructor not in ctab."
    let (tp_pars, cons_abstp_opt_lst) =
      match SymTab.lookup tp_id ttab with
      | Some (tp_pars, (Sum cons_abstp_opt_lst)) -> (tp_pars, cons_abstp_opt_lst)
      | _ -> failwith "TypeId of constructor from ctab is not sum type in ttab."
    
    let place = unpackRegTreeSingle reg_tree

    let (_, sat_data_abstp_opt) = List.find (fun (cons', _) -> cons = cons') cons_abstp_opt_lst
    let sat_data_tp_opt = 
      match sat_data_abstp_opt with
      | Some sat_data_abstp ->
        let tvtab = SymTab.fromList (List.zip tp_pars (Option.defaultValue [] tp_args_opt))
        Some (substituteTypeVars tvtab sat_data_abstp)
      | None -> None 

    let cons_id_code =
      let (_, abstp_opt) = List.find (fun (cons', _) -> cons = cons') cons_abstp_opt_lst
      match abstp_opt with
      | None ->
        match SymTab.lookup cons pcofftab with
        | Some offset -> loadPureConsAddress offset place
        | None -> failwith "Constructor with no arguments was not in PureConsOffsetTab"
      | Some _ ->
        let cons_id = List.findIndex (fun (cons', _) -> cons = cons') cons_abstp_opt_lst
        let cons_id_reg = newReg "cons_id"
        let cons_id_save_code = [LI (cons_id_reg, cons_id) ; SW (cons_id_reg, place, 0)]
        allocSumType place sat_data_tp_opt
        @ cons_id_save_code


    let (eval_exp_opt_code, save_sat_data_code) =
      match (sat_data_tp_opt, exp_opt) with
      | (Some sat_data_tp, Some exp) ->
        let sat_data_reg_tree = newRegTree "sat_data" sat_data_tp
        let eval_exp_opt_code = compileExp const_tabs exp vtable sat_data_reg_tree
        let sat_data_regs = regTreeTraversal sat_data_reg_tree
        let save_sat_data_code = List.mapi (fun i r -> SW (r, place, 4*(i+1))) sat_data_regs
        (eval_exp_opt_code, save_sat_data_code)
      | (None, None) -> ([], [])
      | _ -> failwith "Constructors expression option did not match sumlits expression option. This should not happen."

    eval_exp_opt_code
    @ cons_id_code
    @ save_sat_data_code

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
      let code1 = compileExp const_tabs e1 vtable (Place t1)
      let code2 = compileExp const_tabs e2 vtable (Place t2)
      code1 @ code2 @ [ADD ((unpackRegTreeSingle reg_tree),t1,t2)]

  | Minus (e1, e2, pos) ->
      let t1 = newReg "minus_L"
      let t2 = newReg "minus_R"
      let code1 = compileExp const_tabs e1 vtable (Place t1)
      let code2 = compileExp const_tabs e2 vtable (Place t2)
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
      let code1 = compileExp const_tabs e1 vtable (Place t1)
      let code2 = compileExp const_tabs e2 vtable (Place t2)
      code1 @ code2 @ [MUL ((unpackRegTreeSingle reg_tree),t1,t2)]

  | Divide (e1, e2, (line, _)) ->
      let t1 = newReg "divide_L"
      let t2 = newReg "divide_R"
      let code1 = compileExp const_tabs e1 vtable (Place t1)
      let code2 = compileExp const_tabs e2 vtable (Place t2)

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
      let code = compileExp const_tabs e vtable (Place t)
      code @ [XORI ((unpackRegTreeSingle reg_tree),t,1)]

  | Negate (e, pos) ->
      let t = newReg "negate_R"
      let code = compileExp const_tabs e vtable (Place t)
      code @ [SUB ((unpackRegTreeSingle reg_tree),Rzero, t)]

  | Let (pat, e1, tp, e2, pos) ->
      let (code1, vtable1) = compilePat const_tabs pat e1 tp vtable
      let code2 = compileExp const_tabs e2 vtable1 reg_tree
      code1 @ code2

  | If (e1, e2, e3, pos) ->
      let thenLabel = newLab "then"
      let elseLabel = newLab "else"
      let endLabel = newLab "endif"
      let code1 = compileCond const_tabs e1 vtable thenLabel elseLabel
      let code2 = compileExp const_tabs e2 vtable reg_tree
      let code3 = compileExp const_tabs e3 vtable reg_tree
      code1 @ [LABEL thenLabel] @ code2  @
        [ J endLabel; LABEL elseLabel ] @
        code3 @ [LABEL endLabel]

  | Case (match_exp, match_tp, cases, pos) ->
    let (tp_pars, cons_abstp_opt_lst, tp_args) =
      match match_tp with
      | TypeId (tp_id, tp_args) ->
        match SymTab.lookup tp_id ttab with
        | Some (tp_pars, Sum cons_abstp_opt_lst) -> (tp_pars, cons_abstp_opt_lst, tp_args)
        | _ -> failwith (sprintf "No sum type with type id %s is in the type table." tp_id)
      | _ -> failwith "Expression in case-of was not a TypeId."
    let tvtab = SymTab.fromList (List.zip tp_pars tp_args)
    let (cons_lst, pat_opt_lst, case_exp_lst) = List.unzip3 cases
    let match_val_addr_reg = newReg "match_val"
    let match_code = compileExp const_tabs match_exp vtable (Place match_val_addr_reg)
    
    let cons_id_reg = newReg "cons_id"
    let cons_id_case_reg = newReg "cons_id_case"
    let case_end_label = newLab "case_end"

    let load_cons_id_code = [LW (cons_id_reg, match_val_addr_reg, 0)]
    
    let cons_exp_labels = List.map (fun cons -> newLab (sprintf "%s_eval_exp" cons)) cons_lst
    let cons_label_map = List.zip cons_lst cons_exp_labels |> Map.ofList
  
    let jmp_tab_label = newName (sprintf "d.jmp_tab_line_%i" (fst pos))
    other_code_sections <- {other_code_sections with jump_tables = other_code_sections.jump_tables @ [LABEL jmp_tab_label ; WORDLABELS cons_exp_labels]}
    let case_exp_addr_reg = newReg "case_exp_addr"
    let jmp_cons_exp_code = [ LA (case_exp_addr_reg, jmp_tab_label)           // Need to load address of jmp table.
                            ; SLLI (cons_id_reg, cons_id_reg, 2) // Add cons_id*4 to address of jmp_table to get address of the address of the case_exp_section.
                            ; ADD (case_exp_addr_reg, case_exp_addr_reg, cons_id_reg)
                            ; LW (case_exp_addr_reg, case_exp_addr_reg, 0)            // Load address of the case_exp_section.
                            ; JR (case_exp_addr_reg, [match_val_addr_reg], cons_exp_labels)//@(regTreeTraversal reg_tree))                              // Jump to case_exp_section.
                            ]
  
    let eval_case_exps_code =
      List.map2 (fun (_, abstp_opt) (cons, pat_opt, case_exp) ->
        let (vtable', load_sat_data_code) =
          match (abstp_opt, pat_opt) with
          | (Some abstp, Some pat) ->
            let sat_data_reg_tree =
              substituteTypeVars tvtab abstp
              |> newRegTree (sprintf "%s_sat_data" cons)
            let sat_data_regs = regTreeTraversal sat_data_reg_tree
            let load_sat_data_code =
              List.mapi (fun i sat_data_reg ->
                LW (sat_data_reg, match_val_addr_reg, (1+i)*4)
              ) sat_data_regs
            let vtable' = bindRegTreeToPat pos vtable pat sat_data_reg_tree
            (vtable', load_sat_data_code)
          | _ -> (vtable, [])
        [ LABEL (Map.find cons cons_label_map) ]
        @ load_sat_data_code
        @ compileExp const_tabs case_exp vtable' reg_tree
        @ [J case_end_label]
      ) cons_abstp_opt_lst cases
      |> List.concat
    
    match_code
    @ load_cons_id_code
    @ jmp_cons_exp_code
    @ eval_case_exps_code
    @ [LABEL case_end_label]

  | Apply (f, None, args_tps, pos) ->
      (* Convention: args in regs (minReg..maxCaller), result in Rrv *)
      let (args, tps) = List.unzip args_tps
      let compileArg arg tp =
            let arg_reg_tree = newRegTree "arg" tp
            (arg_reg_tree, compileExp const_tabs arg vtable arg_reg_tree)
      let (arg_reg_trees, argcode) = List.unzip (List.map2 compileArg args tps)
      let applyCode = applyRegs(f, arg_reg_trees, reg_tree, pos)
      List.concat argcode @  (* Evaluate args *)
                  applyCode  (* Jump to function and store result in reg_tree *)
  | Apply _ -> failwith "After monomorphization we do not expect any Type Arguments to apply."
  (* dirty I/O. Read and Write: supported for basic types: Int, Char,
     via system calls. Write of Bool and Array(Chars) is also
     supported. The others are the user's responsibility.
  *)
  | Read(btp, pos) ->
      let place = unpackRegTreeSingle reg_tree
      match btp with
      | Int  -> [ JAL ("p.getint", [])
                ; MV (place, Rrv)
                ]
      | Char -> [ JAL ("p.getchar", [])
                ; MV (place, Rrv)
                ]
      | _ -> raise (MyError("Read of an unsupported type: " + ppBaseType btp, pos))
  
  | Write(es_tps, pos) ->
    let (exps, tps) = List.unzip es_tps
    let exps_code =
      match exps with
      | [e] -> compileExp const_tabs e vtable reg_tree
      | _ ->
        let reg_trees = unpackRegTreeTuple reg_tree
        List.collect (fun (e, rt) -> compileExp const_tabs e vtable rt) (List.zip exps reg_trees)

    let rec genWriteCodeCompositeTypes rt tp =
      match tp with
      | TypeVar e -> impossible e
      | Base Int  -> [ MV(Ra0,(unpackRegTreeSingle rt)); JAL("p.putint", [Ra0]) ]
      | Base Char ->
          [ LA (Ra0, "m.quote")
          ; JAL ("p.message", [Ra0])
          ; MV(Ra0,(unpackRegTreeSingle rt))
          ; JAL("p.putchar",[Ra0])
          ; LA (Ra0, "m.quote")
          ; JAL ("p.message", [Ra0])]
      | Base Bool ->
          let tlab = newLab "wBoolF"
          [ LA (Ra0, "m.true")
          ; BNE ((unpackRegTreeSingle rt), Rzero, tlab)
          ; LA (Ra0, "m.false")
          ; LABEL tlab
          ; JAL ("p.message", [Ra0])
          ]
      | Array (Base Char) ->
          [ LA (Ra0, "m.citationmark")
          ; JAL ("p.message", [Ra0])
          ; MV (Ra0, (unpackRegTreeSingle rt))
          ; JAL("p.putstring", [Ra0])
          ; LA (Ra0, "m.citationmark")
          ; JAL ("p.message", [Ra0])]
      | Tuple tps ->
          [ LA (Ra0, "m.lparen")
          ; JAL ("p.message", [Ra0]) ]
        @ List.collect (fun (i, (rt, tp)) ->
                          (genWriteCodeCompositeTypes rt tp)
                          @ if i < (List.length tps)-1 then [ LA (Ra0, "m.comma_space") ; JAL ("p.message", [Ra0])]
                            else []
          ) (List.indexed (List.zip (unpackRegTreeTuple rt) tps))
        @ [ LA (Ra0, "m.rparen")
          ; JAL ("p.message", [Ra0])
          ]
      | Array elem_tp ->
        let src_sizes = getElemSizes elem_tp
        let size_reg = newReg "size" (* size of input/output array *)

        let src_arr_reg  = unpackRegTreeSingle rt //newReg "arr1"  (* address of array 1 *)
        let src_addr_reg_list = newRegTree "src_arr_addr" elem_tp |> regTreeTraversal
        let arg_reg_tree = newRegTree "arg" elem_tp
        let get_size_code = [ LW (size_reg, src_arr_reg, 0) ]
      
        let src_start_addr_code = compileStartArrayAddresses src_addr_reg_list size_reg src_sizes src_arr_reg

        let i_reg = newReg "i"
        let write_closing_bracket = newLab "write_closing_bracket"
        let init_regs_code = [ MV (i_reg, Rzero)
                              ; BEQ (size_reg, Rzero, write_closing_bracket)
                              ; ADDI (size_reg, size_reg, -1) ]
        let loop_beg = newLab "loop_beg"
        let loop_end = newLab "loop_end"
        let loop_header_code = [ LABEL (loop_beg)
                                ; BGE (i_reg, size_reg, loop_end) // checks if i_reg is 
                                ]
        let loop_write_code = loadRegsFromAddresses arg_reg_tree src_addr_reg_list src_sizes
                            @ incrementAddressesByElemSize src_addr_reg_list src_sizes
                            @ genWriteCodeCompositeTypes arg_reg_tree elem_tp
                            @ [ LA (Ra0, "m.comma_space")
                              ; JAL ("p.message", [Ra0]) ]

        let loop_footer_code =
                [ ADDI (i_reg, i_reg, 1)
                ; J loop_beg
                ; LABEL loop_end ]
                @ loadRegsFromAddresses arg_reg_tree src_addr_reg_list src_sizes
                @ genWriteCodeCompositeTypes arg_reg_tree elem_tp

        get_size_code
        @ src_start_addr_code
        @ [ LA (Ra0, "m.lcurly")
          ; JAL ("p.message", [Ra0]) ]
        @ init_regs_code
        @ loop_header_code
        @ loop_write_code
        @ loop_footer_code
        @ [ LABEL write_closing_bracket ]
        @ [ LA (Ra0, "m.rcurly")
          ; JAL ("p.message", [Ra0]) ]
      | TypeId (tpid, tp_args) -> // We write out the pointer for tests purposes.
        let arg_reg = RN minReg
        let generateSumTypeWriteFunction write_function_label =
          let (tppars, cons_abstp_opt_lst) = // Removed finding of type id.
                match SymTab.lookup tpid ttab with
                | Some (tp_pars, Sum cons_abstp_opt_lst) -> (tp_pars, cons_abstp_opt_lst)
                | _ -> failwith (sprintf "No sum type with type id %s is in the type table." tpid)
          let (cons_lst, _) = List.unzip cons_abstp_opt_lst
          let tvtab = SymTab.fromList (List.zip tppars tp_args)
          // If constructor has payload we put a space after the constructor directly in the string constant
          let updateConstructorStringTables cons_abstp_opt_lst =
            // The string constants
            let geneateConstructorString cons = 
              let normalChars =
                  String.map (fun c -> if System.Char.IsLetterOrDigit c then c else 'X') cons
              let str0  = normalChars.Substring(0, min 7 normalChars.Length)
              let label = newName ("s.constructor_"+str0)
              (label, cons)
            let constructor_label_strings =
              List.map (fun (cons, abstp_opt) ->
                let cons' =
                  match abstp_opt with
                  | Some _ -> cons+" "
                  | None -> cons
                geneateConstructorString cons'
              )cons_abstp_opt_lst
            let (constructor_str_labels, _) = List.unzip constructor_label_strings
            // Address table (We add them to the jump tables)
            let cons_str_addr_tab_label = newName (sprintf "d.constructor_str_tab_line_%s" tpid)
            // Updating different code_sections
            other_code_sections <- {other_code_sections with jump_tables = other_code_sections.jump_tables @ [LABEL cons_str_addr_tab_label ; WORDLABELS constructor_str_labels]
                                                          ; constructor_strings_table = other_code_sections.constructor_strings_table @ constructor_label_strings
                                                          ; constructor_str_table = Map.add tpid cons_str_addr_tab_label other_code_sections.constructor_str_table }
            // Return label of string address table
            cons_str_addr_tab_label
          
          let cons_str_addr_tab_label = updateConstructorStringTables cons_abstp_opt_lst
          // Write code for sum types
          let sum_val_addr_reg = newReg "sum_val"
          let cons_id_reg = newReg "cons_id"
          let cons_str_addr_reg =  newReg "cons_str_addr"

          let load_cons_id_code = [LW (cons_id_reg, sum_val_addr_reg, 0)]
          let load_cons_str_addr_code =
            [ LA (cons_str_addr_reg, cons_str_addr_tab_label )
            ; SLLI (cons_id_reg, cons_id_reg, 2)
            ; ADD (cons_str_addr_reg, cons_str_addr_reg, cons_id_reg)
            ; LW (cons_str_addr_reg, cons_str_addr_reg, 0)]
          let write_cons_str_code = [ MV (Ra0, cons_str_addr_reg)
                                    ; JAL("p.putstring", [Ra0]) ]
          
          // let match_cons_id_code = ...
          // let write_payload_code = ...  // This needs to be a match statement on the consid.
          //                               // Where each case (if it has payload we recursively call genWriteCodeCompositeTypes rt tp)
          // *sum_val
          // cons_id = sum_val[0]
          // cons_str = cons_strings[cons_id]
          // write cons_str
          // match cons_id with
          // | ... p1 -> write p1
          // | ... p2 -> write p2
          // matchend
          let case_end_label = newLab "case_end_write"
          let cons_write_labels = List.map (fun cons -> newLab (sprintf "%s_write" cons)) cons_lst
          let cons_label_map = List.zip cons_lst cons_write_labels |> Map.ofList
          let jmp_tab_label = newName (sprintf "d.jmp_tab_write_%s" tpid)
          other_code_sections <- {other_code_sections with jump_tables = other_code_sections.jump_tables @ [LABEL jmp_tab_label ; WORDLABELS cons_write_labels]}
          let case_addr_reg = newReg "case_addr_reg"
          let jmp_cons_write_code = [ LA (case_addr_reg, jmp_tab_label) // Need to load address of jmp table.
                                    // cons_id_reg has already been multiplied with 4 when finding the cons string
                                    ; ADD (case_addr_reg, case_addr_reg, cons_id_reg)
                                    ; LW (case_addr_reg, case_addr_reg, 0) // Load address of the case_exp_section.
                                    ; JR (case_addr_reg, [sum_val_addr_reg], cons_write_labels) // Jump to case_exp_section.
                                    ]
          let eval_case_write_code =
            List.collect (fun (cons, abstp_opt) ->
              match abstp_opt with
              | None -> [ LABEL (Map.find cons cons_label_map) ; J case_end_label ]
              | Some abstp ->
                let tp = substituteTypeVars tvtab abstp
                let rt = newRegTree (sprintf "%s_payload" cons) tp
                let load_payload_code =
                    List.mapi (fun i payload_reg ->
                      LW (payload_reg, sum_val_addr_reg, (1+i)*4)
                    ) (regTreeTraversal rt)
                let open_parenthesis_code =
                  match tp with
                  | TypeId _ -> 
                    [ LA (Ra0, "m.lparen")
                    ; JAL ("p.message", [Ra0]) ]
                  | _ -> []
                let close_parenthesis_code =
                  match tp with
                  | TypeId _ -> 
                    [ LA (Ra0, "m.rparen")
                    ; JAL ("p.message", [Ra0]) ]
                  | _ -> []
                
                [ LABEL (Map.find cons cons_label_map) ]
                @ load_payload_code
                @ open_parenthesis_code
                @ genWriteCodeCompositeTypes rt tp
                @ close_parenthesis_code
                @ [J case_end_label]
            ) cons_abstp_opt_lst
          
          // ONLY PRINTING CONSTRUCTOR AT THE MOMENT
          let body =
            [MV (sum_val_addr_reg, arg_reg)]
            @ load_cons_id_code
            @ load_cons_str_addr_code
            @ write_cons_str_code
            @ jmp_cons_write_code
            @ eval_case_write_code
            @ [ LABEL case_end_label ]
          
          let (write_body_reg_alloced, _, maxr, spilled) = RegAlloc.registerAlloc body (Set.singleton arg_reg) minReg maxCaller maxReg 0
          let (savecode, restorecode, offset) = stackSave (maxCaller+1) maxr [] [] (-4(*Rra*) )
          if spilled > 0 then printWarning (sprintf "%i Register(s) spilled during Code Generation for Write function for %s%s" spilled tpid (ppTpArgs ppType (Some tp_args)))
          // HAVE TO SAVE CALLER SAVES REGISTERS.... (use the functions stacksave... from compile fun.)
          [ COMMENT (sprintf "Write for %s%s " tpid (ppTpArgs ppType (Some tp_args)))
          ; LABEL write_function_label ]
          @ [ SW (Rra, Rsp, -4) ] // SAVE RA ON STACK
          @ savecode
          @ [ADDI (Rsp,Rsp,offset-4*spilled)]
          @ write_body_reg_alloced
          @ [ ADDI (Rsp,Rsp,-offset+4*spilled) ]
          @ restorecode           (* restore callee-saves registers *)
          @ [ LW (Rra, Rsp, -4)
            ; JR (Rra, [], []) ](* restore return addr *)

        // Check whether the write "function" already exists.
        let write_function_label =
          match Map.tryFind (tpid, tp_args, W) other_code_sections.sum_type_write_equal_fun_table with
          | Some write_function_label -> write_function_label
          | None ->
            let write_function_label = newLab (sprintf "w.%s" tpid)
            other_code_sections <- {other_code_sections with sum_type_write_equal_fun_table = Map.add (tpid, tp_args, W) write_function_label other_code_sections.sum_type_write_equal_fun_table}
            let write_function_code = generateSumTypeWriteFunction write_function_label
            other_code_sections <- {other_code_sections with sum_type_write_equal_functions_code = other_code_sections.sum_type_write_equal_functions_code@write_function_code}
            write_function_label

        [ MV (arg_reg, unpackRegTreeSingle rt)      // Move rt into argument register
        ; JAL (write_function_label, [arg_reg]) ]  // Call write_function
        //Map (Arr {1,2,3}, Lambda (Plus (Var 'a', Int 1))) in


    let genWriteCode rt tp =
      match tp with
      | Base Int  -> [ MV(Ra0,(unpackRegTreeSingle rt)); JAL("p.putint", [Ra0]);  LA (Ra0, "m.space"); JAL("p.message", [Ra0])]
      | Base Char -> [ MV(Ra0,(unpackRegTreeSingle rt)); JAL("p.putchar",[Ra0]); LA (Ra0, "m.space"); JAL("p.message", [Ra0])]
      | Base Bool ->
          let tlab = newLab "wBoolF"
          [ LA (Ra0, "m.true")
          ; BNE ((unpackRegTreeSingle rt), Rzero, tlab)
          ; LA (Ra0, "m.false")
          ; LABEL tlab
          ; JAL ("p.message", [Ra0])
          ; LA (Ra0, "m.space")
          ; JAL ("p.message", [Ra0])
          ]
      | Array (Base Char) ->
          [ MV (Ra0, (unpackRegTreeSingle rt))
          ; JAL("p.putstring", [Ra0]) ]
      | _ -> genWriteCodeCompositeTypes rt tp
    
    let write_code =
      match tps with
      | [tp] -> genWriteCode reg_tree tp
      | _ ->
        List.mapi (fun i (rt, tp) ->
                        match tp with
                        | Base Bool | Base Char | Base Int -> genWriteCode rt tp
                        | _ ->
                          genWriteCode rt tp
                          @  (if i < (List.length tps)-1 then
                                [ LA (Ra0, "m.space")
                                ; JAL ("p.message", [Ra0])]
                              else [])
                      ) (List.zip (unpackRegTreeTuple reg_tree) tps)
        |> List.concat
    
    exps_code
    @ write_code

  (* Comparison checking, later similar code for And and Or. *)
  | Equal (e1, e2, tp, pos) ->
      let t1 = newRegTree "eq_L" tp
      let t2 = newRegTree "eq_R" tp
      let code1 = compileExp const_tabs e1 vtable t1
      let code2 = compileExp const_tabs e2 vtable t2
      let falseLabel = newLab "false"

      let rec checkEquality rt1 rt2 tp false_label =
        match tp with
        | Base Bool | Base Int | Base Char ->
          [ BNE (unpackRegTreeSingle rt1, unpackRegTreeSingle rt2, false_label) ]
        | Tuple tps ->
          List.collect (fun (rt1, rt2, tp) -> checkEquality rt1 rt2 tp false_label) (List.zip3 (unpackRegTreeTuple rt1) (unpackRegTreeTuple rt2) tps)
        | Array elem_tp ->
          let src_sizes = getElemSizes elem_tp
          let size1_reg = newReg "size1" (* size of input/output array *)
          let size2_reg = newReg "size2" (* size of input/output array *)
          let src1_arr_reg  = unpackRegTreeSingle rt1 //newReg "arr1"  (* address of array 1 *)
          let src2_arr_reg  = unpackRegTreeSingle rt2 //newReg "arr2"  (* address of array 2 *)
          let src1_addr_reg_list = newRegTree "src_arr_addr1" elem_tp |> regTreeTraversal
          let src2_addr_reg_list = newRegTree "src_arr_addr2" elem_tp |> regTreeTraversal
          let arg1_reg_tree = newRegTree "arg1" elem_tp
          let arg2_reg_tree = newRegTree "arg2" elem_tp

          let get_sizes_code = [ LW (size1_reg, src1_arr_reg, 0) ; LW (size2_reg, src2_arr_reg, 0) ]
        
          let src1_start_addr_code = compileStartArrayAddresses src1_addr_reg_list size1_reg src_sizes src1_arr_reg
          let src2_start_addr_code = compileStartArrayAddresses src2_addr_reg_list size2_reg src_sizes src2_arr_reg

          let i_reg = newReg "i"
          let init_regs_code = [ MV (i_reg, Rzero) ]
          let loop_beg = newLab "loop_beg"
          let loop_end = newLab "loop_end"
          let loop_header_code = [ LABEL (loop_beg)
                                  ; BGE (i_reg, size1_reg, loop_end)
                                  ]
          let loop_equal_code = loadRegsFromAddresses arg1_reg_tree src1_addr_reg_list src_sizes
                              @ loadRegsFromAddresses arg2_reg_tree src2_addr_reg_list src_sizes
                              @ incrementAddressesByElemSize src1_addr_reg_list src_sizes
                              @ incrementAddressesByElemSize src2_addr_reg_list src_sizes
                              @ checkEquality arg1_reg_tree arg2_reg_tree elem_tp false_label

          let loop_footer_code =
                  [ ADDI (i_reg, i_reg, 1)
                  ; J loop_beg
                  ; LABEL loop_end
                  ]
          get_sizes_code
          @ [ BEQ (src1_arr_reg, src2_arr_reg, loop_end) // If the arrays are stored at the same address we do not want to check all their elements.
            ; BNE (size1_reg, size2_reg, false_label) ]
          @ src1_start_addr_code
          @ src2_start_addr_code
          @ init_regs_code
          @ loop_header_code
          @ loop_equal_code
          @ loop_footer_code
        | TypeVar e -> impossible e
        | TypeId (tpid, tpargs) -> // | TypeId of TypeName * GType<'V> list
          let arg1_reg = RN (minReg)
          let arg2_reg = RN (minReg+1)

          let generateSumTypeEqualityFunction (equality_function_label : addr) : Instruction list =
            let equality_return_label = newLab (sprintf "return_%s" tpid)
            let sum_false_label = newLab (sprintf "%s_false" tpid)

            let sum_val1_addr_reg = newReg "sum_val1" // ARGUMENTS NEED TO BE PUT IN THESE!
            let sum_val2_addr_reg = newReg "sum_val2"
            let cons1_id_reg = newReg "cons1_id"
            let cons2_id_reg = newReg "cons2_id"
            let load_cons_id_code = [ LW (cons1_id_reg, sum_val1_addr_reg, 0) ; LW (cons2_id_reg, sum_val2_addr_reg, 0) ]
            let compare_cons_code = [ BNE (cons1_id_reg, cons2_id_reg, sum_false_label) ]
            // ==================== START OF SECTION COPIED FROM CASES ====================
            let (tppars, cons_abstp_opt_lst) = // Removed finding of type id.
              match SymTab.lookup tpid ttab with
              | Some (tp_pars, Sum cons_abstp_opt_lst) -> (tp_pars, cons_abstp_opt_lst)
              | _ -> failwith (sprintf "No sum type with type id %s is in the type table." tpid)
            let (cons_lst, abstp_opt_lst) = List.unzip cons_abstp_opt_lst
            let tvtab = SymTab.fromList (List.zip tppars tpargs)
            let cons_id_case_reg = newReg "cons_id_case_equality"
            let case_end_label = newLab "case_end_equality"
            
            let cons_equal_labels = List.map (fun cons -> newLab (sprintf "%s_equal" cons)) cons_lst
            let cons_label_map = List.zip cons_lst cons_equal_labels |> Map.ofList
          
            let jmp_tab_label = newName (sprintf "d.jmp_tab_equality_%s" tpid)
            other_code_sections <- {other_code_sections with jump_tables = other_code_sections.jump_tables @ [LABEL jmp_tab_label ; WORDLABELS cons_equal_labels]}
            let case_addr_reg = newReg "case_addr_reg"
            let jmp_cons_exp_code = [ LA (case_addr_reg, jmp_tab_label) // Need to load address of jmp table.
                                    ; SLLI (cons1_id_reg, cons1_id_reg, 2) // Add cons_id*4 to address of jmp_table to get address of the address of the case_exp_section.
                                    ; ADD (case_addr_reg, case_addr_reg, cons1_id_reg)
                                    ; LW (case_addr_reg, case_addr_reg, 0) // Load address of the case_exp_section.
                                    ; JR (case_addr_reg, [sum_val1_addr_reg ; sum_val2_addr_reg], cons_equal_labels) // Jump to case_exp_section.
                                    ]
            let eval_case_equality_code =
              List.collect (fun (cons, abstp_opt) ->
                match abstp_opt with
                | None -> [ LABEL (Map.find cons cons_label_map) ; J case_end_label ]
                | Some abstp ->
                  let tp = substituteTypeVars tvtab abstp
                  let rt1' = newRegTree (sprintf "%s_payload1" cons) tp
                  let rt2' = newRegTree (sprintf "%s_payload2" cons) tp
                  let (load_payload_code1, load_payload_code2) =
                      List.mapi2 (fun i payload_reg1 payload_reg2 ->
                        (LW (payload_reg1, sum_val1_addr_reg, (1+i)*4), LW (payload_reg2, sum_val2_addr_reg, (1+i)*4))
                      ) (regTreeTraversal rt1') (regTreeTraversal rt2')
                      |> List.unzip
                  [ LABEL (Map.find cons cons_label_map) ]
                  @ load_payload_code1
                  @ load_payload_code2
                  @ checkEquality rt1' rt2' tp sum_false_label
                  @ [J case_end_label]
              ) cons_abstp_opt_lst
            // ==================== END OF SECTION COPIED FROM CASES ====================
            let collected_code =
              let equal_body =
                [ MV (sum_val1_addr_reg, arg1_reg)
                ; MV (sum_val2_addr_reg, arg2_reg)]
                @ load_cons_id_code
                @ compare_cons_code
                @ jmp_cons_exp_code
                @ eval_case_equality_code
                @ [LABEL case_end_label]
              // does the number of registered spilled here make any difference?
              let (equal_body_reg_alloced, _, maxr, spilled) = RegAlloc.registerAlloc equal_body (Set.singleton arg1_reg) minReg maxCaller maxReg 0
              let (savecode, restorecode, offset) = stackSave (maxCaller+1) maxr [] [] (-4(*Rra*) )
              if spilled > 0 then printWarning (sprintf "%i Register(s) spilled during Code Generation for Equal function for %s%s" spilled tpid (ppTpArgs ppType (Some tpargs)))
              // HAVE TO SAVE CALLER SAVES REGISTERS.... (use the functions stacksave... from compile fun.)
              [ COMMENT (sprintf "EQUALITY check for %s%s " tpid (ppTpArgs ppType (Some tpargs)))
              ; LABEL equality_function_label ]
              @ [ SW (Rra, Rsp, -4) ] // SAVE RA ON STACK
              @ savecode
              @ [ADDI (Rsp,Rsp,offset-4*spilled)]
              @ equal_body_reg_alloced
              @ [ LI (arg1_reg, 1) 
                ; J equality_return_label ] // SET RETURN VALUE TO TRUE AND JUMP DOWN TO RETURN LABEL
              @ [ LABEL sum_false_label ]
              @ [ LI (arg1_reg, 0)
                ; J equality_return_label ] // SET RETURN VALUE TO FALSE AND JUMP DOWN TO RETURN LABEL
              @ [ LABEL equality_return_label]
              @ [ ADDI (Rsp,Rsp,-offset+4*spilled) ]
              @ restorecode           (* restore callee-saves registers *)
              @ [ LW (Rra, Rsp, -4)
                ; JR (Rra, [], []) ](* restore return addr *)
                 
              // @ [ LW (Rra, Rsp, 4) // LOAD RA FROM STACK
              //   ; ADDI (Rsp, Rsp, 4)
              //   ; JR (Rra, [], [])] // RETURN TO CALL? (GET RA FROM STACK)
            collected_code
          
          let equality_function_label =
            match Map.tryFind (tpid, tpargs, EQ) other_code_sections.sum_type_write_equal_fun_table with
            | Some equality_function_label -> equality_function_label
            | None ->
              let equality_function_label = newLab (sprintf "e.%s" tpid)
              other_code_sections <- {other_code_sections with sum_type_write_equal_fun_table = Map.add (tpid, tpargs, EQ) equality_function_label other_code_sections.sum_type_write_equal_fun_table}
              let equality_function_code = generateSumTypeEqualityFunction equality_function_label
              other_code_sections <- {other_code_sections with sum_type_write_equal_functions_code = other_code_sections.sum_type_write_equal_functions_code@equality_function_code}
              equality_function_label

          [ MV (arg1_reg, unpackRegTreeSingle rt1)  // Move rt1 and rt2 into argument registers
          ; MV (arg2_reg, unpackRegTreeSingle rt2)
          ; JAL (equality_function_label, [arg1_reg ; arg2_reg])              // Call equality_function
          ; BEQ (arg1_reg, Rzero, false_label) ]       // If return value == 0 then jump to falseLabel

      let place = unpackRegTreeSingle reg_tree
      code1
      @ code2
      @ [ LI (place, 0) ]
      @ checkEquality t1 t2 tp falseLabel
      @ [ LI (place, 1)
        ; LABEL falseLabel
        ]

  | Less (e1, e2, pos) ->
      let t1 = newReg "lt_L"
      let t2 = newReg "lt_R"
      let code1 = compileExp const_tabs e1 vtable (Place t1)
      let code2 = compileExp const_tabs e2 vtable (Place t2)
      code1 @ code2 @ [SLT ((unpackRegTreeSingle reg_tree),t1,t2)]

  | And (e1, e2, pos) ->
      let end_and = newLab "end_and"
      let t1 = newReg "and_L"
      let code1 = compileExp const_tabs e1 vtable (Place t1)
      let code2 = compileExp const_tabs e2 vtable reg_tree
      [LI ((unpackRegTreeSingle reg_tree), 0)]@code1@[BEQ (t1, Rzero, end_and)]@code2@[LABEL end_and]

  | Or (e1, e2, pos) ->
      let end_or = newLab "end_or"
      let t1 = newReg "or_L"
      let code1 = compileExp const_tabs e1 vtable (Place t1)
      let code2 = compileExp const_tabs e2 vtable reg_tree
      [LI ((unpackRegTreeSingle reg_tree), 1)]@code1@[BNE (t1, Rzero, end_or)]@code2@[LABEL end_or]

  (* Indexing:
     1. generate code to compute the index
     2. check index within bounds
     3. add the start address with the index
     4. get the element at that address
   *)
  | Index (a_exp, i_exp, ty, pos) ->
      let arr_reg = newReg "arr"
      let arr_code = compileExp const_tabs a_exp vtable (Place arr_reg)

      let ind_reg  = newReg "arr_ind"
      let ind_code = compileExp const_tabs i_exp vtable (Place ind_reg)

      let (check_code, size_reg) = checkBounds(arr_reg, ind_reg, pos)
      let addr_reg_tree  = newRegTree "addr" ty

      let elem_sizes = getElemSizes ty
      let addr_regs = regTreeTraversal addr_reg_tree
      let reg_list = regTreeTraversal reg_tree

      let indexed_addresses_code = compileIndexedArrayAddresses addr_regs size_reg elem_sizes arr_reg ind_reg
      let load_code = List.collect (fun (tmp, addr, elem_size) -> [ Load elem_size (tmp, addr, 0) ]) (List.zip3 reg_list addr_regs elem_sizes) 
      arr_code @ ind_code @ check_code @ indexed_addresses_code @ load_code

  | TupleEntry (t_exp, t_tp, i, pos) ->
      let tuple_reg_tree = TupleReg (match newRegTree "tuple_default" t_tp with
                                      | TupleReg lst ->
                                        List.mapi (fun idx elem -> if idx <> i then elem else reg_tree) lst
                                      | _ -> failwith "Type checker should have ensured that a tuple entry only could be made on tuple expression.")
      compileExp const_tabs t_exp vtable tuple_reg_tree

  (* Second-Order Array Combinators (SOACs):
     iota, map, reduce
  *)
  | Iota (n_exp, (line, _)) ->
      let size_reg = newReg "size"
      let n_code = compileExp const_tabs n_exp vtable (Place size_reg)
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

      let place = (unpackRegTreeSingle reg_tree)
      let (dynalloc_code, addr_regs) = dynalloc (size_reg, place, Base Int)
      if List.length addr_regs <> 1 then
        failwith (sprintf "reg list from dynalloc in iota has length %i but length 1 was expected." (List.length addr_regs))
      let addr_reg = addr_regs[0]

      (* Run a loop.  Keep jumping back to loop_beg until it is not the
         case that i_reg < size_reg, and then jump to loop_end. *)
      let (loop_header, loop_footer, i_reg) = compileLoopFooterHeaderSOAC size_reg
      (* iota is just 'arr[i] = i'.  arr[i] is addr_reg. *)
      let loop_iota   = [ SW (i_reg, addr_reg, 0)
                        ; ADDI (addr_reg, addr_reg, 4) ]

      n_code
       @ checksize
       @ dynalloc_code
       @ loop_header
       @ loop_iota
       @ loop_footer

  | Length(arr, _, pos) ->
      let arr_addr = newReg "len_arr"
      let code1    = compileExp const_tabs arr vtable (Place arr_addr)
      code1 @ [ LW((unpackRegTreeSingle reg_tree), arr_addr, 0) ]

  | Map (farg, arr_exp, elem_type, ret_type, pos) ->
      let src_sizes = getElemSizes elem_type
      let dst_sizes = getElemSizes ret_type
      let size_reg = newReg "size" (* size of input/output array *)
      let src_arr_reg  = newReg "arr"  (* address of array *)
      let src_addr_reg_list = newRegTree "src_arr_addr" elem_type |> regTreeTraversal
      let arg_reg_tree = newRegTree "arg" elem_type
      let res_reg_tree = newRegTree "res" ret_type
      let arr_code = compileExp const_tabs arr_exp vtable (Place src_arr_reg)
      let place = unpackRegTreeSingle reg_tree

      let get_size_code = [ LW (size_reg, src_arr_reg, 0) ]
      let (dynalloc_code, dst_addr_reg_list) = dynalloc (size_reg, place, ret_type)
      let src_start_addr_code = compileStartArrayAddresses src_addr_reg_list size_reg src_sizes src_arr_reg
      //let dst_start_addr_code = compileStartArrayAddresses dst_addr_reg_list size_reg dst_sizes place

      let (loop_header_code, loop_footer_code, _) = compileLoopFooterHeaderSOAC size_reg
      (* map is 'arr[i] = f(old_arr[i])'. *)

      let loop_map_code = loadRegsFromAddresses arg_reg_tree src_addr_reg_list src_sizes
                        @ incrementAddressesByElemSize src_addr_reg_list src_sizes
                        @ applyFunArg const_tabs (farg, [arg_reg_tree], vtable, res_reg_tree, pos)
                        @ storeRegsAtAddresses res_reg_tree dst_addr_reg_list dst_sizes
                        @ incrementAddressesByElemSize dst_addr_reg_list dst_sizes

      arr_code
       @ get_size_code
       @ dynalloc_code
       @ src_start_addr_code
       @ loop_header_code
       @ loop_map_code
       @ loop_footer_code

  (* reduce(f, acc, {x1, x2, ...xn}) = f(f(f(acc,x1),x2),...xn) *)
  | Reduce (binop, acc_exp, arr_exp, tp, pos) ->
      let src_sizes = getElemSizes tp
      let src_arr_reg  = newReg "arr"   (* address of array *)
      let size_reg = newReg "size"  (* size of input array *)
      let src_addr_reg_list = newRegTree "src_arr_addr" tp |> regTreeTraversal
      let arg_reg_tree = newRegTree "arg" tp
      
      let arr_code = compileExp const_tabs arr_exp vtable (Place src_arr_reg)
      let get_size_code = [ LW(size_reg, src_arr_reg, 0) ]

      let acc_code = compileExp const_tabs acc_exp vtable reg_tree

      let src_start_addr_code = compileStartArrayAddresses src_addr_reg_list size_reg src_sizes src_arr_reg
      
      let (loop_header_code, loop_footer_code, _) = compileLoopFooterHeaderSOAC size_reg
      let loop_reduce_code   = loadRegsFromAddresses arg_reg_tree src_addr_reg_list src_sizes
                             @ incrementAddressesByElemSize src_addr_reg_list src_sizes
                             @ applyFunArg const_tabs (binop, [reg_tree; arg_reg_tree], vtable, reg_tree, pos)
  
      arr_code
      @ get_size_code
      @ acc_code
      @ src_start_addr_code
      @ loop_header_code
      @ loop_reduce_code
      @ loop_footer_code

  | Replicate (n_exp, a_exp, a_type, (line, _)) ->
      let a_sizes = getElemSizes a_type
      let size_reg = newReg "size"
      let n_code = compileExp const_tabs n_exp vtable (Place size_reg)
      let safe_lab = newLab "safe"
      let checksize_code = [ BGE (size_reg, Rzero, safe_lab)
                      ; LI (Ra0, line)
                      ; LA (Ra1, "m.BadSize")
                      ; J "p.RuntimeError"
                      ; LABEL (safe_lab)
                      ]
      let place = unpackRegTreeSingle reg_tree

      let a_reg_tree = newRegTree "elem" a_type
      let a_code = compileExp const_tabs a_exp vtable a_reg_tree

      let (dynalloc_code, dst_addr_reg_list) = dynalloc (size_reg, place, a_type)

      (* Run a loop.  Keep jumping back to loop_beg until it is not the
         case that i_reg < size_reg, and then jump to loop_end. *)
      let (loop_header_code, loop_footer_code, _) = compileLoopFooterHeaderSOAC size_reg
      
      (* iota is just 'arr[i] = i'.  arr[i] is addr_reg. *)
      (* replicate is just 'arr[i] = a' arr[i] is addr_reg *)
      let loop_replicate_code   = storeRegsAtAddresses a_reg_tree dst_addr_reg_list a_sizes
                                  @ incrementAddressesByElemSize dst_addr_reg_list a_sizes

      n_code
       @ checksize_code
       @ dynalloc_code
       @ a_code
       @ loop_header_code
       @ loop_replicate_code
       @ loop_footer_code

  | Filter (farg, arr_exp, elem_type, pos) ->
      let sizes = getElemSizes elem_type
      let size_reg = newReg "size" (* size of input/output array *)
      let src_arr_reg  = newReg "arr"  (* address of array *)
      let bool_arr_reg = newReg "bool_arr" (* boolean array mask *)
      let src_addr_reg_list = newRegTree "src_arr_addr" elem_type |> regTreeTraversal
      let arg_reg_tree = newRegTree "arg" elem_type
      let cond_reg = newReg "cond"
      let one_const_reg = newReg "one_const"
      let bool_tmp_reg = newReg "bool_tmp"
      let place = unpackRegTreeSingle reg_tree

      let arr_code = compileExp const_tabs arr_exp vtable (Place src_arr_reg)
      let get_size_code = [ LW (size_reg, src_arr_reg, 0) ]

      let j_reg = newReg "j"

      let src_start_addr_code = compileStartArrayAddresses src_addr_reg_list size_reg sizes src_arr_reg
      let (dynalloc_bool_code, bool_addr_reg_list) = dynalloc (size_reg, bool_arr_reg, Base Bool)
      if List.length bool_addr_reg_list <> 1 then
        failwith (sprintf "reg list from dynalloc in filter for bool array has length %i but length 1 was expected." (List.length bool_addr_reg_list))
      let bool_addr_reg = bool_addr_reg_list[0]
      let (dynalloc_filter_code, dst_addr_reg_list) = dynalloc (j_reg, place, elem_type)
      
      let init_regs_code = [ MV (j_reg, Rzero)
                           ; LI (one_const_reg, 1)
                           ]

      let (loop_filter_mask_header_code, loop_filter_mask_footer_code, _) = compileLoopFooterHeaderSOAC size_reg

      let loop_filter_mask_body_code  = loadRegsFromAddresses arg_reg_tree src_addr_reg_list sizes
                                      @ incrementAddressesByElemSize src_addr_reg_list sizes
                                      @ applyFunArg const_tabs (farg, [arg_reg_tree], vtable, (Place cond_reg), pos)
                                      @ [ SB (cond_reg, bool_addr_reg, 0)
                                        ; ADD (j_reg, j_reg, cond_reg)
                                        ; ADDI (bool_addr_reg, bool_addr_reg, (elemSizeToInt ESByte))]

      let init_bool_addr_reg_code = [ ADDI (bool_addr_reg, bool_arr_reg, (elemSizeToInt ESWord)) ]
      
      let (loop_copy_header_code, loop_copy_footer_code, _) = compileLoopFooterHeaderSOAC size_reg

      let bool_false = newLab "bool_false"
      let loop_copy_body_code =   [ LB  (bool_tmp_reg, bool_addr_reg, 0)
                                  ; BNE (bool_tmp_reg, one_const_reg, bool_false) ]
                                @ loadRegsFromAddresses arg_reg_tree src_addr_reg_list sizes
                                @ storeRegsAtAddresses arg_reg_tree dst_addr_reg_list sizes
                                @ incrementAddressesByElemSize dst_addr_reg_list sizes
                                @ [ LABEL bool_false]
                                @ incrementAddressesByElemSize src_addr_reg_list sizes
                                @ [ADDI (bool_addr_reg, bool_addr_reg, (elemSizeToInt ESByte))]
                                
      arr_code
       @ get_size_code
       @ dynalloc_bool_code
       @ src_start_addr_code
       @ init_regs_code
       @ loop_filter_mask_header_code
       @ loop_filter_mask_body_code
       @ loop_filter_mask_footer_code
       @ dynalloc_filter_code
       @ src_start_addr_code
       @ init_bool_addr_reg_code
       @ loop_copy_header_code
       @ loop_copy_body_code
       @ loop_copy_footer_code

  | Scan (binop, e_exp, arr_exp, tp, pos) ->
      let sizes = getElemSizes tp
      let size_reg = newReg "size" (* size of input (and output) array *)
      let src_arr_reg  = newReg "arr"  (* address of input array *)
      let src_addr_reg_list = newRegTree "src_arr_addr" tp |> regTreeTraversal (* address of output subarrays *)
      let arg_reg_tree = newRegTree "arg" tp
      let res_reg_tree = newRegTree "res" tp
      let place = unpackRegTreeSingle reg_tree
      
      let (dynalloc_code, dst_addr_reg_list) = dynalloc (size_reg, place, tp)
      let src_start_addr_code = compileStartArrayAddresses src_addr_reg_list size_reg sizes src_arr_reg

      let arr_code = compileExp const_tabs arr_exp vtable (Place src_arr_reg)
      let get_size_code = [ LW (size_reg, src_arr_reg, 0) ]
      let e_code = compileExp const_tabs e_exp vtable res_reg_tree

      let (loop_header, loop_footer, _) = compileLoopFooterHeaderSOAC size_reg

      let loop_scan = loadRegsFromAddresses arg_reg_tree src_addr_reg_list sizes
                     @ incrementAddressesByElemSize src_addr_reg_list sizes
                     @ applyFunArg const_tabs (binop, [res_reg_tree; arg_reg_tree], vtable, res_reg_tree, pos)
                     @ storeRegsAtAddresses res_reg_tree dst_addr_reg_list sizes
                     @ incrementAddressesByElemSize dst_addr_reg_list sizes
                    
      arr_code
      @ get_size_code
      @ e_code
      @ dynalloc_code
      @ src_start_addr_code
      @ loop_header
      @ loop_scan
      @ loop_footer

and applyFunArg (const_tabs : ConstantTables)
                ( ff     : MonomorphizedFunArg
                , args   : RegTree list
                , vtable : VarTable
                , reg_tree  : RegTree
                , pos    : Position
                ) : Instruction list =
  match ff with
    | FunName (s, var_tps) ->
      if var_tps <> None then failwith "After monomorphization we expect no Type arguments when calling functions."
      let tmp_reg_tree = copyRegTree "fun_arg_res" reg_tree
      // applyRegs(s, args, reg_tree, pos)
      applyRegs(s, args, tmp_reg_tree, pos)
      @ List.map MV (List.zip (regTreeTraversal reg_tree) (regTreeTraversal tmp_reg_tree)) // Copy from tmp regs to place.
    | Lambda (ret_tp, parms, body, lampos) ->
      let pats = List.map (fun (Param (pat, ty)) -> pat) parms
      let vtable' = List.fold2 (bindRegTreeToPat pos) vtable pats args
      let tmp_reg_tree = newRegTree "fun_arg_res" ret_tp // This is needed when we have arrays as input
      // compileExp const_tabs body vtable' reg_tree
      compileExp const_tabs body vtable' tmp_reg_tree
      @ List.map MV (List.zip (regTreeTraversal reg_tree) (regTreeTraversal tmp_reg_tree)) // Copy from tmp regs to place.

(* compile condition *)
and compileCond  (const_tabs : ConstantTables)
                 (c      : MonomorphizedExp)
                 (vtable : VarTable)
                 (tlab   : addr)
                 (flab   : addr)
               : Instruction list =
  let t1 = newReg "cond"
  let code1 = compileExp const_tabs c vtable (Place t1)
  code1 @ [BNE (t1, Rzero, tlab); J flab]

(* compile let declaration *)
and compilePat  (const_tabs : ConstantTables)
                (pat : Pat)
                (e : MonomorphizedExp)
                (tp : Type)
                (vtable : VarTable)
              : (Instruction list * VarTable) =
  let reg_tree = newRegTree "let_tmp" tp
  let code = compileExp const_tabs e vtable reg_tree
  
  (code, (bindRegTreeToPat (0,0) vtable pat reg_tree))
        

(* add function arguments to symbol table *)
and getArgs  (parms   : Param<Type> list)
             (vtable  : VarTable)
             (argsp   : reg)
           : (Instruction list * VarTable) =
  (* Makes a list of register trees from the param list*)
  let reg_tree_list = List.map paramToRegTree parms

  let bindParams vtable parm reg_tree =
    let pat = match parm with Param (pat, _) -> pat
    bindRegTreeToPat (0,0) vtable pat reg_tree
  (* Make a vtable from bound formal parameters  *)
  let vtable' = List.fold2 bindParams vtable parms reg_tree_list
  (* Generate the code for getting args from registers and stack. *)
  let (args_code, _, _) = loadMoveCode maxNumArgRetReg (TupleReg reg_tree_list) argsp 0
  (args_code, vtable')
  
(* compile function declaration *)
and compileFun (const_tabs : ConstantTables) (fundec : MonomorphizedFunDec) : Instruction list =
    let (FunDec (fname, tp_vars, resty, args, exp, (line,col))) = fundec
    if tp_vars <> [] then failwith "FunDec not yet implemented for TypeVars in compileFun."
    (* make a vtable from bound formal parameters,
         then evaluate expression in this context, return it *)
    (* arguments passed in registers and on stack, "move" into local vars. *)
    let (argcode, vtable_local) = getArgs args (SymTab.empty ()) Rt1

    let stack_return_location = newReg ("return_location")
    
    (* function return value *)
    let rtmps = newRegTree (fname + "_res") resty
    let body = compileExp const_tabs exp vtable_local rtmps (* target expr *)

    (* Generator code for moving return value into registers and possibly onto stack.  *)
    let (return_code, _, real_reg_return_list) = storeMoveCode maxNumArgRetReg rtmps stack_return_location 0
    
    let num_return_vars = List.length (regTreeTraversal rtmps)
    let num_arg_vars = List.map paramToRegTree args |> List.collect regTreeTraversal |> List.length
    let set_Rt1_code = if maxNumArgRetReg < (max num_return_vars num_arg_vars) then [MV (Rt1, Rsp)] else []
    let set_stack_return_code = if maxNumArgRetReg < num_return_vars then [MV (stack_return_location, Rt1)] else []
    let (body, _, maxr, spilled) =
            RegAlloc.registerAlloc   (* call register allocator *)
                       (set_stack_return_code @ argcode @ body @ return_code)
                       (Set.ofList real_reg_return_list) minReg maxCaller maxReg 0
    if spilled > 0 then printWarning (sprintf "%i Register(s) spilled during Code Generation" spilled)
    let (savecode, restorecode, offset) = (* save/restore callee-saves *)
            stackSave (maxCaller+1) maxr [] [] (-4(*Rra*) )
    
    [COMMENT ("Function " + fname);
     LABEL ("f."+fname);  (* function label, prevent clashes with internals *)
     SW (Rra, Rsp, -4)]   (* save return address *)
  @ set_Rt1_code
  @ savecode              (* save callee-saves registers *)
  @ [ADDI (Rsp,Rsp,offset-4*spilled)]   (* Rsp adjustment *)
  @ body                 (* code for function body *)
  @ [ADDI (Rsp,Rsp,-offset+4*spilled)]  (* move Rsp up *)
  @ restorecode           (* restore callee-saves registers *)
  @ [LW (Rra, Rsp, -4);   (* restore return addr *)
     JR (Rra, [], [])]        (* return *)


(* compile program *)
let compile (prog : MonomorphizedProg) : Instruction list =
  stringTable := []
  let (tdecs, fdecs) = prog
  let (pcofftab, pc_id_word_table) = pureConsOffsetTable tdecs
  let const_tabs = {ttab = buildTtab tdecs; ctab = buildCtab tdecs; pcofftab = pcofftab }
  let funsCode = List.concat (List.map (compileFun const_tabs) fdecs)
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
    @ [COMMENT "Sum type equality functions"]
    @ other_code_sections.sum_type_write_equal_functions_code
      (* pre-defined ord: char -> int and chr: int -> char *)
    @ [COMMENT "Library functions in Fasto namespace"]
    @ [LABEL "f.ord"; (* char returned unmodified, interpreted as int *)
       MV (Rrv, RN minReg);
       JR (Rra, [Rrv], []);
       LABEL "f.chr"; (* int values are truncated to 8 LSBs *)
       ANDI (Rrv, RN minReg, 255);
       JR (Rra, [Rrv], [])]
      (* built-in read and write procedures *)
    @ [COMMENT "Internal procedures (for syscalls, etc.)"]
    @ [LABEL "p.message";
       LI (Rsn, sysPrintString);
       ECALL;
       JR (Rra, [Rrv], [])]
    @ [LABEL "p.putint";
       LI (Rsn, sysPrintInt);
       ECALL;              (* int to print is already in a0 *)
       JR (Rra,[], [])]
    @ [LABEL "p.getint";
       LI (Rsn,sysReadInt);
       ECALL;
       JR (Rra,[Rrv], [])]
    @ [LABEL "p.putchar";
       LI (Rsn, sysPrintChar);
       ECALL;              (* char to print is already in a0 *)
       JR (Rra,[],[])
      ]
    @ [LABEL "p.getchar";
       LI (Rsn, sysReadChar);
       ECALL;
       JR (Rra,[Rrv],[])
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
       JR (Rra,[],[])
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
        ASCIIZ " "; 
        LABEL "m.lparen";
        ASCIIZ "(";
        LABEL "m.rparen";
        ASCIIZ ")";
        LABEL "m.lcurly";
        ASCIIZ "{";
        LABEL "m.rcurly";
        ASCIIZ "}";
        LABEL "m.comma_space";
        ASCIIZ ", ";
        LABEL "m.citationmark";
        ASCIIZ "\"";
        LABEL "m.quote";
        ASCIIZ "'";
        LABEL "m.true";
        ASCIIZ "true";
        LABEL "m.false";
        ASCIIZ "false";
        LABEL "m.typeid_write_test_msg";
        ASCIIZ "Sum types are written as pointers for test purposes: "]
    @ [COMMENT "Pure constructor table"]
    @  pc_id_word_table
    @ [COMMENT "Jump tables for case expressions"]
    @  other_code_sections.jump_tables
    @
       [COMMENT "Message strings for specific errors";
        LABEL "m.BadSize";
        ASCIIZ "negative array size";
        LABEL "m.BadIndex";
        ASCIIZ "array index out of bounds"
        LABEL "m.DivZero";
        ASCIIZ "division by zero"
       ]
    @ (* Collected constructor string literals for Write *)
       (COMMENT "Collected constructor string literals for Write (including lengths)" ::
        List.collect buildString other_code_sections.constructor_strings_table)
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
