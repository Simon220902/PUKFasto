	.text	0x00400000
	la	x3, d.heap
	jal	f.main
	jal	p.stop
# User functions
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
	li	x11, 8
# was:	li	_divide_R_7_, 8
	bne	x11, x0, l.safe_11_
# was:	bne	_divide_R_7_, x0, l.safe_11_
	li	x10, 2
# was:	li	x10, 2
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_11_:
	li	x10, 80
# was:	li	_divide_R_9_, 80
	bne	x10, x0, l.safe_10_
# was:	bne	_divide_R_9_, x0, l.safe_10_
	li	x10, 2
# was:	li	x10, 2
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_10_:
	li	x12, 800
# was:	li	_divide_L_8_, 800
	div	x10, x12, x10
# was:	div	_divide_L_6_, _divide_L_8_, _divide_R_9_
	div	x11, x10, x11
# was:	div	_eq_L_4_, _divide_L_6_, _divide_R_7_
	li	x12, 8
# was:	li	_divide_R_15_, 8
	bne	x12, x0, l.safe_16_
# was:	bne	_divide_R_15_, x0, l.safe_16_
	li	x10, 2
# was:	li	x10, 2
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_16_:
	li	x10, 80
# was:	li	_divide_L_14_, 80
	div	x12, x10, x12
# was:	div	_divide_R_13_, _divide_L_14_, _divide_R_15_
	bne	x12, x0, l.safe_17_
# was:	bne	_divide_R_13_, x0, l.safe_17_
	li	x10, 2
# was:	li	x10, 2
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_17_:
	li	x10, 800
# was:	li	_divide_L_12_, 800
	div	x12, x10, x12
# was:	div	_eq_R_5_, _divide_L_12_, _divide_R_13_
	li	x10, 0
# was:	li	_not_R_3_, 0
	bne	x11, x12, l.false_18_
# was:	bne	_eq_L_4_, _eq_R_5_, l.false_18_
	li	x10, 1
# was:	li	_not_R_3_, 1
l.false_18_:
	xori	x20, x10, 1
# was:	xori	_let_div_assoc_2_, _not_R_3_, 1
	li	x10, 10
# was:	li	_minus_L_25_, 10
	li	x11, 10
# was:	li	_minus_R_26_, 10
	sub	x10, x10, x11
# was:	sub	_minus_L_23_, _minus_L_25_, _minus_R_26_
	li	x11, 10
# was:	li	_minus_R_24_, 10
	sub	x10, x10, x11
# was:	sub	_eq_L_21_, _minus_L_23_, _minus_R_24_
	li	x11, 10
# was:	li	_minus_L_27_, 10
	li	x13, 10
# was:	li	_minus_L_29_, 10
	li	x12, 10
# was:	li	_minus_R_30_, 10
	sub	x12, x13, x12
# was:	sub	_minus_R_28_, _minus_L_29_, _minus_R_30_
	sub	x12, x11, x12
# was:	sub	_eq_R_22_, _minus_L_27_, _minus_R_28_
	li	x11, 0
# was:	li	_not_R_20_, 0
	bne	x10, x12, l.false_31_
# was:	bne	_eq_L_21_, _eq_R_22_, l.false_31_
	li	x11, 1
# was:	li	_not_R_20_, 1
l.false_31_:
	xori	x10, x11, 1
# was:	xori	_let_minus_assoc_19_, _not_R_20_, 1
	li	x11, 1
# was:	li	_not_R_33_, 1
	li	x12, 0
# was:	li	_or_L_35_, 0
	bne	x12, x0, l.end_or_34_
# was:	bne	_or_L_35_, x0, l.end_or_34_
	li	x11, 0
# was:	li	_not_R_33_, 0
	li	x12, 0
# was:	li	_not_R_38_, 0
	xori	x12, x12, 1
# was:	xori	_and_L_37_, _not_R_38_, 1
	beq	x12, x0, l.end_and_36_
# was:	beq	_and_L_37_, x0, l.end_and_36_
	li	x11, 0
# was:	li	_not_R_33_, 0
l.end_and_36_:
l.end_or_34_:
	xori	x11, x11, 1
# was:	xori	_let_not_or_and_precedence_32_, _not_R_33_, 1
	li	x12, 0
# was:	li	_let_deq_lth_precedence_39_, 0
	li	x14, 0
# was:	li	_eq_L_42_, 0
	li	x13, 0
# was:	li	_eq_R_43_, 0
	li	x15, 0
# was:	li	_and_L_41_, 0
	bne	x14, x13, l.false_44_
# was:	bne	_eq_L_42_, _eq_R_43_, l.false_44_
	li	x15, 1
# was:	li	_and_L_41_, 1
l.false_44_:
	beq	x15, x0, l.end_and_40_
# was:	beq	_and_L_41_, x0, l.end_and_40_
	li	x13, 0
# was:	li	_lt_L_45_, 0
	li	x12, 1
# was:	li	_lt_R_46_, 1
	slt	x12, x13, x12
# was:	slt	_let_deq_lth_precedence_39_, _lt_L_45_, _lt_R_46_
l.end_and_40_:
	li	x14, 4
# was:	li	_times_L_55_, 4
	li	x13, 4
# was:	li	_times_R_56_, 4
	mul	x14, x14, x13
# was:	mul	_minus_L_53_, _times_L_55_, _times_R_56_
	li	x15, 4
# was:	li	_divide_R_58_, 4
	bne	x15, x0, l.safe_59_
# was:	bne	_divide_R_58_, x0, l.safe_59_
	li	x10, 6
# was:	li	x10, 6
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_59_:
	li	x13, 4
# was:	li	_divide_L_57_, 4
	div	x13, x13, x15
# was:	div	_minus_R_54_, _divide_L_57_, _divide_R_58_
	sub	x14, x14, x13
# was:	sub	_plus_L_51_, _minus_L_53_, _minus_R_54_
	li	x13, 4
# was:	li	_plus_R_52_, 4
	add	x13, x14, x13
# was:	add	_eq_L_49_, _plus_L_51_, _plus_R_52_
	li	x14, 4
# was:	li	_plus_L_66_, 4
	li	x15, 4
# was:	li	_plus_R_67_, 4
	add	x14, x14, x15
# was:	add	_divide_R_61_, _plus_L_66_, _plus_R_67_
	bne	x14, x0, l.safe_68_
# was:	bne	_divide_R_61_, x0, l.safe_68_
	li	x10, 6
# was:	li	x10, 6
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_68_:
	li	x15, 4
# was:	li	_times_L_62_, 4
	li	x17, 4
# was:	li	_minus_L_64_, 4
	li	x16, 4
# was:	li	_minus_R_65_, 4
	sub	x16, x17, x16
# was:	sub	_times_R_63_, _minus_L_64_, _minus_R_65_
	mul	x15, x15, x16
# was:	mul	_divide_L_60_, _times_L_62_, _times_R_63_
	div	x14, x15, x14
# was:	div	_eq_R_50_, _divide_L_60_, _divide_R_61_
	li	x15, 0
# was:	li	_not_R_48_, 0
	bne	x13, x14, l.false_69_
# was:	bne	_eq_L_49_, _eq_R_50_, l.false_69_
	li	x15, 1
# was:	li	_not_R_48_, 1
l.false_69_:
	xori	x13, x15, 1
# was:	xori	_let_plus_minus_div_times_precedence_47_, _not_R_48_, 1
	li	x14, 4
# was:	li	_negate_R_76_, 4
	sub	x14, x0, x14
# was:	sub	_plus_L_74_, x0, _negate_R_76_
	li	x15, 4
# was:	li	_plus_R_75_, 4
	add	x14, x14, x15
# was:	add	_eq_L_72_, _plus_L_74_, _plus_R_75_
	li	x15, 4
# was:	li	_plus_L_78_, 4
	li	x16, 4
# was:	li	_plus_R_79_, 4
	add	x15, x15, x16
# was:	add	_negate_R_77_, _plus_L_78_, _plus_R_79_
	sub	x15, x0, x15
# was:	sub	_eq_R_73_, x0, _negate_R_77_
	li	x16, 0
# was:	li	_not_R_71_, 0
	bne	x14, x15, l.false_80_
# was:	bne	_eq_L_72_, _eq_R_73_, l.false_80_
	li	x16, 1
# was:	li	_not_R_71_, 1
l.false_80_:
	xori	x19, x16, 1
# was:	xori	_let_neg_precedence_70_, _not_R_71_, 1
	li	x14, 0
# was:	li	_tmp_81_, 0
	li	x18, 0
# was:	li	_and_L_83_, 0
	li	x17, 0
# was:	li	_and_L_85_, 0
	li	x16, 0
# was:	li	_and_L_87_, 0
	li	x15, 0
# was:	li	_and_L_89_, 0
# 	mv	_and_L_91_,_let_div_assoc_2_
	beq	x20, x0, l.end_and_90_
# was:	beq	_and_L_91_, x0, l.end_and_90_
	mv	x15, x10
# was:	mv	_and_L_89_, _let_minus_assoc_19_
l.end_and_90_:
	beq	x15, x0, l.end_and_88_
# was:	beq	_and_L_89_, x0, l.end_and_88_
	mv	x16, x11
# was:	mv	_and_L_87_, _let_not_or_and_precedence_32_
l.end_and_88_:
	beq	x16, x0, l.end_and_86_
# was:	beq	_and_L_87_, x0, l.end_and_86_
	mv	x17, x12
# was:	mv	_and_L_85_, _let_deq_lth_precedence_39_
l.end_and_86_:
	beq	x17, x0, l.end_and_84_
# was:	beq	_and_L_85_, x0, l.end_and_84_
	mv	x18, x13
# was:	mv	_and_L_83_, _let_plus_minus_div_times_precedence_47_
l.end_and_84_:
	beq	x18, x0, l.end_and_82_
# was:	beq	_and_L_83_, x0, l.end_and_82_
	mv	x14, x19
# was:	mv	_tmp_81_, _let_neg_precedence_70_
l.end_and_82_:
	mv	x18, x14
# was:	mv	_mainres_1_, _tmp_81_
	la	x10, s.true
# was:	la	x10, s.true
	bne	x18, x0, l.wBoolF_92_
# was:	bne	_mainres_1_, x0, l.wBoolF_92_
	la	x10, s.false
# was:	la	x10, s.false
l.wBoolF_92_:
	jal	p.putstring
# was:	jal	p.putstring, x10
	mv	x10, x18
# was:	mv	x10, _mainres_1_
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