	.text	0x00400000
	la	x3, d.heap
	jal	f.main
	jal	p.stop
# User functions
# Function main
f.main:
	sw	x1, -4(x2)
	sw	x21, -20(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -20
	li	x18, 1
# was:	li	_tmp_3_, 1
# 	mv	_let_res_2_,_tmp_3_
	la	x10, s.true
# was:	la	x10, s.true
	bne	x18, x0, l.wBoolF_4_
# was:	bne	_let_res_2_, x0, l.wBoolF_4_
	la	x10, s.false
# was:	la	x10, s.false
l.wBoolF_4_:
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x12, 1
# was:	li	_size_7_, 1
	mv	x10, x3
# was:	mv	_tmp_6_, x3
	addi	x11, x12, 3
# was:	addi	_tmp_10_, _size_7_, 3
	andi	x11, x11, -4
# was:	andi	_tmp_10_, _tmp_10_, -4
	addi	x11, x11, 4
# was:	addi	_tmp_10_, _tmp_10_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_10_
	sw	x12, 0(x10)
# was:	sw	_size_7_, 0(_tmp_6_)
	addi	x11, x10, 4
# was:	addi	_addr_8_, _tmp_6_, 4
	li	x12, 10
# was:	li	_tmp_9_, 10
	sb	x12, 0(x11)
# was:	sb	_tmp_9_, 0(_addr_8_)
	addi	x11, x11, 1
# was:	addi	_addr_8_, _addr_8_, 1
# 	mv	_let_tmp_5_,_tmp_6_
# 	mv	x10,_tmp_6_
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x19, 0
# was:	li	_tmp_12_, 0
# 	mv	_let_res__11_,_tmp_12_
	la	x10, s.true
# was:	la	x10, s.true
	bne	x19, x0, l.wBoolF_13_
# was:	bne	_let_res__11_, x0, l.wBoolF_13_
	la	x10, s.false
# was:	la	x10, s.false
l.wBoolF_13_:
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x12, 1
# was:	li	_size_16_, 1
	mv	x10, x3
# was:	mv	_tmp_15_, x3
	addi	x11, x12, 3
# was:	addi	_tmp_19_, _size_16_, 3
	andi	x11, x11, -4
# was:	andi	_tmp_19_, _tmp_19_, -4
	addi	x11, x11, 4
# was:	addi	_tmp_19_, _tmp_19_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_19_
	sw	x12, 0(x10)
# was:	sw	_size_16_, 0(_tmp_15_)
	addi	x12, x10, 4
# was:	addi	_addr_17_, _tmp_15_, 4
	li	x11, 10
# was:	li	_tmp_18_, 10
	sb	x11, 0(x12)
# was:	sb	_tmp_18_, 0(_addr_17_)
	addi	x12, x12, 1
# was:	addi	_addr_17_, _addr_17_, 1
# 	mv	_let_tmp__14_,_tmp_15_
# 	mv	x10,_tmp_15_
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x20, 0
# was:	li	_tmp_21_, 0
# 	mv	_let_res___20_,_tmp_21_
	la	x10, s.true
# was:	la	x10, s.true
	bne	x20, x0, l.wBoolF_22_
# was:	bne	_let_res___20_, x0, l.wBoolF_22_
	la	x10, s.false
# was:	la	x10, s.false
l.wBoolF_22_:
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x12, 1
# was:	li	_size_25_, 1
	mv	x10, x3
# was:	mv	_tmp_24_, x3
	addi	x11, x12, 3
# was:	addi	_tmp_28_, _size_25_, 3
	andi	x11, x11, -4
# was:	andi	_tmp_28_, _tmp_28_, -4
	addi	x11, x11, 4
# was:	addi	_tmp_28_, _tmp_28_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_28_
	sw	x12, 0(x10)
# was:	sw	_size_25_, 0(_tmp_24_)
	addi	x12, x10, 4
# was:	addi	_addr_26_, _tmp_24_, 4
	li	x11, 10
# was:	li	_tmp_27_, 10
	sb	x11, 0(x12)
# was:	sb	_tmp_27_, 0(_addr_26_)
	addi	x12, x12, 1
# was:	addi	_addr_26_, _addr_26_, 1
# 	mv	_let_tmp___23_,_tmp_24_
# 	mv	x10,_tmp_24_
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x21, 1
# was:	li	_tmp_30_, 1
# 	mv	_let_res____29_,_tmp_30_
	la	x10, s.true
# was:	la	x10, s.true
	bne	x21, x0, l.wBoolF_31_
# was:	bne	_let_res____29_, x0, l.wBoolF_31_
	la	x10, s.false
# was:	la	x10, s.false
l.wBoolF_31_:
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x12, 1
# was:	li	_size_34_, 1
	mv	x10, x3
# was:	mv	_tmp_33_, x3
	addi	x11, x12, 3
# was:	addi	_tmp_37_, _size_34_, 3
	andi	x11, x11, -4
# was:	andi	_tmp_37_, _tmp_37_, -4
	addi	x11, x11, 4
# was:	addi	_tmp_37_, _tmp_37_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_37_
	sw	x12, 0(x10)
# was:	sw	_size_34_, 0(_tmp_33_)
	addi	x12, x10, 4
# was:	addi	_addr_35_, _tmp_33_, 4
	li	x11, 10
# was:	li	_tmp_36_, 10
	sb	x11, 0(x12)
# was:	sb	_tmp_36_, 0(_addr_35_)
	addi	x12, x12, 1
# was:	addi	_addr_35_, _addr_35_, 1
# 	mv	_let_tmp____32_,_tmp_33_
# 	mv	x10,_tmp_33_
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x10, 0
# was:	li	_let_b_I5_38_, 0
	li	x11, 0
# was:	li	_and_L_40_, 0
	li	x12, 0
# was:	li	_and_L_42_, 0
# 	mv	_and_L_44_,_let_res_2_
	beq	x18, x0, l.end_and_43_
# was:	beq	_and_L_44_, x0, l.end_and_43_
# 	mv	_not_R_45_,_let_res__11_
	xori	x12, x19, 1
# was:	xori	_and_L_42_, _not_R_45_, 1
l.end_and_43_:
	beq	x12, x0, l.end_and_41_
# was:	beq	_and_L_42_, x0, l.end_and_41_
# 	mv	_not_R_46_,_let_res___20_
	xori	x11, x20, 1
# was:	xori	_and_L_40_, _not_R_46_, 1
l.end_and_41_:
	beq	x11, x0, l.end_and_39_
# was:	beq	_and_L_40_, x0, l.end_and_39_
	mv	x10, x21
# was:	mv	_let_b_I5_38_, _let_res____29_
l.end_and_39_:
# 	mv	_tmp_48_,_let_b_I5_38_
	mv	x18, x10
# was:	mv	_let_res_____47_, _tmp_48_
	la	x10, s.true
# was:	la	x10, s.true
	bne	x18, x0, l.wBoolF_49_
# was:	bne	_let_res_____47_, x0, l.wBoolF_49_
	la	x10, s.false
# was:	la	x10, s.false
l.wBoolF_49_:
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x11, 1
# was:	li	_size_52_, 1
	mv	x10, x3
# was:	mv	_tmp_51_, x3
	addi	x12, x11, 3
# was:	addi	_tmp_55_, _size_52_, 3
	andi	x12, x12, -4
# was:	andi	_tmp_55_, _tmp_55_, -4
	addi	x12, x12, 4
# was:	addi	_tmp_55_, _tmp_55_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_55_
	sw	x11, 0(x10)
# was:	sw	_size_52_, 0(_tmp_51_)
	addi	x12, x10, 4
# was:	addi	_addr_53_, _tmp_51_, 4
	li	x11, 10
# was:	li	_tmp_54_, 10
	sb	x11, 0(x12)
# was:	sb	_tmp_54_, 0(_addr_53_)
	addi	x12, x12, 1
# was:	addi	_addr_53_, _addr_53_, 1
# 	mv	_let_tmp_____50_,_tmp_51_
# 	mv	x10,_tmp_51_
	jal	p.putstring
# was:	jal	p.putstring, x10
	mv	x10, x18
# was:	mv	_mainres_1_, _let_res_____47_
# 	mv	x10,_mainres_1_
	addi	x2, x2, 20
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