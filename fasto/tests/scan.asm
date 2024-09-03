	.text	0x00400000
	la	x3, d.heap
	jal	f.main
	jal	p.stop
# User functions
# Function main
f.main:
	sw	x1, -4(x2)
	sw	x23, -28(x2)
	sw	x22, -24(x2)
	sw	x21, -20(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -28
	li	x11, 3
# was:	li	_size_11_, 3
	mv	x10, x3
# was:	mv	_arr_3_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_14_, _size_11_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_14_, _tmp_14_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_14_
	sw	x11, 0(x10)
# was:	sw	_size_11_, 0(_arr_3_)
	addi	x12, x10, 4
# was:	addi	_addr_12_, _arr_3_, 4
	li	x11, 1
# was:	li	_tmp_13_, 1
	sw	x11, 0(x12)
# was:	sw	_tmp_13_, 0(_addr_12_)
	addi	x12, x12, 4
# was:	addi	_addr_12_, _addr_12_, 4
	li	x11, 2
# was:	li	_tmp_13_, 2
	sw	x11, 0(x12)
# was:	sw	_tmp_13_, 0(_addr_12_)
	addi	x12, x12, 4
# was:	addi	_addr_12_, _addr_12_, 4
	li	x11, 3
# was:	li	_tmp_13_, 3
	sw	x11, 0(x12)
# was:	sw	_tmp_13_, 0(_addr_12_)
	addi	x12, x12, 4
# was:	addi	_addr_12_, _addr_12_, 4
	lw	x12, 0(x10)
# was:	lw	_size_5_, 0(_arr_3_)
	li	x16, 0
# was:	li	_tmp_8_, 0
	mv	x11, x3
# was:	mv	_let_b_2_, x3
	slli	x13, x12, 2
# was:	slli	_tmp_15_, _size_5_, 2
	addi	x13, x13, 4
# was:	addi	_tmp_15_, _tmp_15_, 4
	add	x3, x3, x13
# was:	add	x3, x3, _tmp_15_
	sw	x12, 0(x11)
# was:	sw	_size_5_, 0(_let_b_2_)
	addi	x10, x10, 4
# was:	addi	_arr_3_, _arr_3_, 4
	addi	x13, x11, 4
# was:	addi	_new_arr_4_, _let_b_2_, 4
	mv	x14, x0
# was:	mv	_i_6_, x0
l.loop_beg_9_:
	bge	x14, x12, l.loop_end_10_
# was:	bge	_i_6_, _size_5_, l.loop_end_10_
	lw	x15, 0(x10)
# was:	lw	_elem_7_, 0(_arr_3_)
	addi	x10, x10, 4
# was:	addi	_arr_3_, _arr_3_, 4
	addi	x14, x14, 1
# was:	addi	_i_6_, _i_6_, 1
# 	mv	_plus_L_17_,_tmp_8_
# 	mv	_plus_R_18_,_elem_7_
	add	x16, x16, x15
# was:	add	_fun_arg_res_16_, _plus_L_17_, _plus_R_18_
# 	mv	_tmp_8_,_fun_arg_res_16_
	sw	x16, 0(x13)
# was:	sw	_tmp_8_, 0(_new_arr_4_)
	addi	x13, x13, 4
# was:	addi	_new_arr_4_, _new_arr_4_, 4
	j	l.loop_beg_9_
l.loop_end_10_:
# 	mv	_arr_20_,_let_b_2_
	lw	x18, 0(x11)
# was:	lw	_size_19_, 0(_arr_20_)
	mv	x19, x3
# was:	mv	_mainres_1_, x3
	slli	x10, x18, 2
# was:	slli	_tmp_29_, _size_19_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_29_, _tmp_29_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_29_
	sw	x18, 0(x19)
# was:	sw	_size_19_, 0(_mainres_1_)
	addi	x20, x19, 4
# was:	addi	_addrg_23_, _mainres_1_, 4
	mv	x21, x0
# was:	mv	_i_24_, x0
	addi	x22, x11, 4
# was:	addi	_elem_21_, _arr_20_, 4
l.loop_beg_25_:
	bge	x21, x18, l.loop_end_26_
# was:	bge	_i_24_, _size_19_, l.loop_end_26_
	lw	x23, 0(x22)
# was:	lw	_res_22_, 0(_elem_21_)
	addi	x22, x22, 4
# was:	addi	_elem_21_, _elem_21_, 4
# 	mv	_tmp_28_,_res_22_
# 	mv	_fun_arg_res_27_,_tmp_28_
	mv	x10, x23
# was:	mv	x10, _fun_arg_res_27_
	jal	p.putint
# was:	jal	p.putint, x10
# 	mv	_res_22_,_fun_arg_res_27_
	sw	x23, 0(x20)
# was:	sw	_res_22_, 0(_addrg_23_)
	addi	x20, x20, 4
# was:	addi	_addrg_23_, _addrg_23_, 4
	addi	x21, x21, 1
# was:	addi	_i_24_, _i_24_, 1
	j	l.loop_beg_25_
l.loop_end_26_:
	mv	x10, x19
# was:	mv	x10, _mainres_1_
	addi	x2, x2, 28
	lw	x23, -28(x2)
	lw	x22, -24(x2)
	lw	x21, -20(x2)
	lw	x20, -16(x2)
	lw	x19, -12(x2)
	lw	x18, -8(x2)
	lw	x1, -4(x2)
	jr	x1
# Library functions in Fasto namespace
f.ord:
	mv	x10, x10
	jr	x1
f.chr:
	andi	x10, x10, 255
	jr	x1
# Internal procedures (for syscalls, etc.)
p.putint:
	li	x17, 1
	ecall
	li	x17, 4
	la	x10, m.space
	ecall
	jr	x1
p.getint:
	li	x17, 5
	ecall
	jr	x1
p.putchar:
	li	x17, 11
	ecall
	li	x17, 4
	la	x10, m.space
	ecall
	jr	x1
p.getchar:
	li	x17, 12
	ecall
	jr	x1
p.putstring:
	lw	x7, 0(x10)
	addi	x6, x10, 4
	add	x7, x6, x7
	li	x17, 11
l.ps_begin:
	bge	x6, x7, l.ps_done
	lbu	x10, 0(x6)
	ecall
	addi	x6, x6, 1
	j	l.ps_begin
l.ps_done:
	jr	x1
p.stop:
	li	x17, 93
	li	x10, 0
	ecall
p.RuntimeError:
	mv	x6, x10
	li	x17, 4
	la	x10, m.RunErr
	ecall
	li	x17, 1
	mv	x10, x6
	ecall
	li	x17, 4
	la	x10, m.colon_space
	ecall
	mv	x10, x11
	ecall
	la	x10, m.nl
	ecall
	jal	p.stop
	.data	
# Fixed strings for runtime I/O
m.RunErr:
	.asciz	"Runtime error at line "
m.colon_space:
	.asciz	": "
m.nl:
	.asciz	"\n"
m.space:
	.asciz	" "
# Message strings for specific errors
m.BadSize:
	.asciz	"negative array size"
m.BadIndex:
	.asciz	"array index out of bounds"
m.DivZero:
	.asciz	"division by zero"
# String literals (including lengths) from program
	.align	2
s.true:
	.word	4
	.ascii	"true"
	.align	2
s.false:
	.word	5
	.ascii	"false"
	.align	2
# Space for Fasto heap
d.heap:
	.space	100000