	.text	0x00400000
	la	x3, d.heap
	jal	f.main
	jal	p.stop
# User functions
# Function write_nl
f.write_nl:
	sw	x1, -4(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -8
	addi	x2, x2, 8
# was:	addi	x2, x2, 8
# 	mv	_param_b_1_,x10
	addi	x2, x2, -8
# was:	addi	x2, x2, -8
# 	mv	_tmp_4_,_param_b_1_
	mv	x18, x10
# was:	mv	_let_res_3_, _tmp_4_
	la	x10, s.true
# was:	la	x10, s.true
	bne	x18, x0, l.wBoolF_5_
# was:	bne	_let_res_3_, x0, l.wBoolF_5_
	la	x10, s.false
# was:	la	x10, s.false
l.wBoolF_5_:
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x12, 1
# was:	li	_size_8_, 1
	mv	x10, x3
# was:	mv	_tmp_7_, x3
	addi	x11, x12, 3
# was:	addi	_tmp_11_, _size_8_, 3
	andi	x11, x11, -4
# was:	andi	_tmp_11_, _tmp_11_, -4
	addi	x11, x11, 4
# was:	addi	_tmp_11_, _tmp_11_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_11_
	sw	x12, 0(x10)
# was:	sw	_size_8_, 0(_tmp_7_)
	addi	x12, x10, 4
# was:	addi	_addr_9_, _tmp_7_, 4
	li	x11, 10
# was:	li	_tmp_10_, 10
	sb	x11, 0(x12)
# was:	sb	_tmp_10_, 0(_addr_9_)
	addi	x12, x12, 1
# was:	addi	_addr_9_, _addr_9_, 1
# 	mv	_let_tmp_6_,_tmp_7_
# 	mv	x10,_tmp_7_
	jal	p.putstring
# was:	jal	p.putstring, x10
	mv	x10, x18
# was:	mv	_write_nlres_2_, _let_res_3_
# 	mv	x10,_write_nlres_2_
	addi	x2, x2, 8
	lw	x18, -8(x2)
	lw	x1, -4(x2)
	jr	x1
# Function main
f.main:
	sw	x1, -4(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -16
	addi	x2, x2, 16
# was:	addi	x2, x2, 16
	addi	x2, x2, -16
# was:	addi	x2, x2, -16
	li	x11, 2
# was:	li	_divide_R_18_, 2
	bne	x11, x0, l.safe_19_
# was:	bne	_divide_R_18_, x0, l.safe_19_
	li	x10, 7
# was:	li	x10, 7
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_19_:
	li	x10, 3
# was:	li	_divide_L_17_, 3
	div	x10, x10, x11
# was:	div	_eq_L_15_, _divide_L_17_, _divide_R_18_
	li	x12, 1
# was:	li	_eq_R_16_, 1
	li	x11, 0
# was:	li	_arg_14_, 0
	bne	x10, x12, l.false_20_
# was:	bne	_eq_L_15_, _eq_R_16_, l.false_20_
	li	x11, 1
# was:	li	_arg_14_, 1
l.false_20_:
	mv	x10, x11
# was:	mv	x10, _arg_14_
	jal	f.write_nl
# was:	jal	f.write_nl, x10
	mv	x20, x10
# was:	mv	_let_x0_13_, x10
	li	x10, 2
# was:	li	_divide_R_26_, 2
	bne	x10, x0, l.safe_28_
# was:	bne	_divide_R_26_, x0, l.safe_28_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_28_:
	li	x11, 3
# was:	li	_negate_R_27_, 3
	sub	x11, x0, x11
# was:	sub	_divide_L_25_, x0, _negate_R_27_
	div	x10, x11, x10
# was:	div	_eq_L_23_, _divide_L_25_, _divide_R_26_
	li	x11, 2
# was:	li	_negate_R_29_, 2
	sub	x12, x0, x11
# was:	sub	_eq_R_24_, x0, _negate_R_29_
	li	x11, 0
# was:	li	_arg_22_, 0
	bne	x10, x12, l.false_30_
# was:	bne	_eq_L_23_, _eq_R_24_, l.false_30_
	li	x11, 1
# was:	li	_arg_22_, 1
l.false_30_:
	mv	x10, x11
# was:	mv	x10, _arg_22_
	jal	f.write_nl
# was:	jal	f.write_nl, x10
	mv	x19, x10
# was:	mv	_let_x1_21_, x10
	li	x10, 2
# was:	li	_negate_R_37_, 2
	sub	x11, x0, x10
# was:	sub	_divide_R_36_, x0, _negate_R_37_
	bne	x11, x0, l.safe_38_
# was:	bne	_divide_R_36_, x0, l.safe_38_
	li	x10, 9
# was:	li	x10, 9
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_38_:
	li	x10, 3
# was:	li	_divide_L_35_, 3
	div	x10, x10, x11
# was:	div	_eq_L_33_, _divide_L_35_, _divide_R_36_
	li	x11, 2
# was:	li	_negate_R_39_, 2
	sub	x12, x0, x11
# was:	sub	_eq_R_34_, x0, _negate_R_39_
	li	x11, 0
# was:	li	_arg_32_, 0
	bne	x10, x12, l.false_40_
# was:	bne	_eq_L_33_, _eq_R_34_, l.false_40_
	li	x11, 1
# was:	li	_arg_32_, 1
l.false_40_:
	mv	x10, x11
# was:	mv	x10, _arg_32_
	jal	f.write_nl
# was:	jal	f.write_nl, x10
	mv	x18, x10
# was:	mv	_let_x2_31_, x10
	li	x10, 2
# was:	li	_negate_R_48_, 2
	sub	x10, x0, x10
# was:	sub	_divide_R_46_, x0, _negate_R_48_
	bne	x10, x0, l.safe_49_
# was:	bne	_divide_R_46_, x0, l.safe_49_
	li	x10, 10
# was:	li	x10, 10
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_49_:
	li	x11, 3
# was:	li	_negate_R_47_, 3
	sub	x11, x0, x11
# was:	sub	_divide_L_45_, x0, _negate_R_47_
	div	x10, x11, x10
# was:	div	_eq_L_43_, _divide_L_45_, _divide_R_46_
	li	x12, 1
# was:	li	_eq_R_44_, 1
	li	x11, 0
# was:	li	_arg_42_, 0
	bne	x10, x12, l.false_50_
# was:	bne	_eq_L_43_, _eq_R_44_, l.false_50_
	li	x11, 1
# was:	li	_arg_42_, 1
l.false_50_:
	mv	x10, x11
# was:	mv	x10, _arg_42_
	jal	f.write_nl
# was:	jal	f.write_nl, x10
# 	mv	_let_x3_41_,x10
	li	x11, 0
# was:	li	_arg_51_, 0
	li	x12, 0
# was:	li	_and_L_53_, 0
	li	x13, 0
# was:	li	_and_L_55_, 0
# 	mv	_and_L_57_,_let_x0_13_
	beq	x20, x0, l.end_and_56_
# was:	beq	_and_L_57_, x0, l.end_and_56_
# 	mv	_not_R_58_,_let_x1_21_
	xori	x13, x19, 1
# was:	xori	_and_L_55_, _not_R_58_, 1
l.end_and_56_:
	beq	x13, x0, l.end_and_54_
# was:	beq	_and_L_55_, x0, l.end_and_54_
# 	mv	_not_R_59_,_let_x2_31_
	xori	x12, x18, 1
# was:	xori	_and_L_53_, _not_R_59_, 1
l.end_and_54_:
	beq	x12, x0, l.end_and_52_
# was:	beq	_and_L_53_, x0, l.end_and_52_
	mv	x11, x10
# was:	mv	_arg_51_, _let_x3_41_
l.end_and_52_:
	mv	x10, x11
# was:	mv	x10, _arg_51_
	jal	f.write_nl
# was:	jal	f.write_nl, x10
# 	mv	_mainres_12_,x10
# 	mv	x10,_mainres_12_
	addi	x2, x2, 16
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