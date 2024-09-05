	.text	0x00400000
	la	x3, d.heap
	jal	f.main
	jal	p.stop
# User functions
# Function eight_parameter_func
f.eight_parameter_func:
	sw	x1, -4(x2)
	addi	x2, x2, -4
	addi	x2, x2, 4
# was:	addi	x2, x2, 4
# 	mv	_param_a1_1_,x10
# 	mv	_param_a2_2_,x11
# 	mv	_param_a3_3_,x12
# 	mv	_param_a4_4_,x13
# 	mv	_param_a5_5_,x14
# 	mv	_param_a6_6_,x15
# 	mv	_param_a7_7_,x16
# 	mv	_param_a8_8_,x17
	addi	x2, x2, -4
# was:	addi	x2, x2, -4
# 	mv	_plus_L_22_,_param_a1_1_
# 	mv	_plus_R_23_,_param_a2_2_
	add	x10, x10, x11
# was:	add	_plus_L_20_, _plus_L_22_, _plus_R_23_
# 	mv	_plus_R_21_,_param_a3_3_
	add	x10, x10, x12
# was:	add	_plus_L_18_, _plus_L_20_, _plus_R_21_
# 	mv	_plus_R_19_,_param_a4_4_
	add	x10, x10, x13
# was:	add	_plus_L_16_, _plus_L_18_, _plus_R_19_
# 	mv	_plus_R_17_,_param_a5_5_
	add	x10, x10, x14
# was:	add	_plus_L_14_, _plus_L_16_, _plus_R_17_
# 	mv	_plus_R_15_,_param_a6_6_
	add	x10, x10, x15
# was:	add	_plus_L_12_, _plus_L_14_, _plus_R_15_
# 	mv	_plus_R_13_,_param_a7_7_
	add	x10, x10, x16
# was:	add	_plus_L_10_, _plus_L_12_, _plus_R_13_
# 	mv	_plus_R_11_,_param_a8_8_
	add	x10, x10, x17
# was:	add	_eight_parameter_funcres_9_, _plus_L_10_, _plus_R_11_
# 	mv	x10,_eight_parameter_funcres_9_
	addi	x2, x2, 4
	lw	x1, -4(x2)
	jr	x1
# Function main
f.main:
	sw	x1, -4(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -8
	addi	x2, x2, 8
# was:	addi	x2, x2, 8
	addi	x2, x2, -8
# was:	addi	x2, x2, -8
	li	x10, 1
# was:	li	_arg_26_, 1
	li	x11, 2
# was:	li	_arg_27_, 2
	li	x12, 3
# was:	li	_arg_28_, 3
	li	x13, 4
# was:	li	_arg_29_, 4
	li	x14, 5
# was:	li	_arg_30_, 5
	li	x15, 6
# was:	li	_arg_31_, 6
	li	x16, 7
# was:	li	_arg_32_, 7
	li	x17, 8
# was:	li	_arg_33_, 8
# 	mv	x10,_arg_26_
# 	mv	x11,_arg_27_
# 	mv	x12,_arg_28_
# 	mv	x13,_arg_29_
# 	mv	x14,_arg_30_
# 	mv	x15,_arg_31_
# 	mv	x16,_arg_32_
# 	mv	x17,_arg_33_
	jal	f.eight_parameter_func
# was:	jal	f.eight_parameter_func, x10 x11 x12 x13 x14 x15 x16 x17
# 	mv	_tmp_25_,x10
	mv	x18, x10
# was:	mv	_mainres_24_, _tmp_25_
	mv	x10, x18
# was:	mv	x10, _mainres_24_
	jal	p.putint
# was:	jal	p.putint, x10
	mv	x10, x18
# was:	mv	x10, _mainres_24_
	addi	x2, x2, 8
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