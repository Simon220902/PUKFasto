	.text	0x00400000
	la	x3, d.heap
	jal	f.main
	jal	p.stop
# User functions
# Function mul
f.mul:
	sw	x1, -4(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -8
# 	mv	_param_x_1_,x10
# 	mv	_param_y_2_,x11
# 	mv	_eq_L_8_,_param_x_1_
	li	x13, 0
# was:	li	_eq_R_9_, 0
	li	x12, 0
# was:	li	_cond_7_, 0
	bne	x10, x13, l.false_10_
# was:	bne	_eq_L_8_, _eq_R_9_, l.false_10_
	li	x12, 1
# was:	li	_cond_7_, 1
l.false_10_:
	bne	x12, x0, l.then_4_
# was:	bne	_cond_7_, x0, l.then_4_
	j	l.else_5_
l.then_4_:
	li	x10, 0
# was:	li	_mulres_3_, 0
	j	l.endif_6_
l.else_5_:
# 	mv	_lt_L_15_,_param_x_1_
	li	x12, 0
# was:	li	_lt_R_16_, 0
	slt	x12, x10, x12
# was:	slt	_cond_14_, _lt_L_15_, _lt_R_16_
	bne	x12, x0, l.then_11_
# was:	bne	_cond_14_, x0, l.then_11_
	j	l.else_12_
l.then_11_:
	li	x18, 0
# was:	li	_minus_L_17_, 0
	li	x12, 0
# was:	li	_minus_L_20_, 0
# 	mv	_minus_R_21_,_param_x_1_
	sub	x10, x12, x10
# was:	sub	_arg_19_, _minus_L_20_, _minus_R_21_
# 	mv	_arg_22_,_param_y_2_
# 	mv	x10,_arg_19_
# 	mv	x11,_arg_22_
	jal	f.mul
# was:	jal	f.mul, x10 x11
# 	mv	_minus_R_18_,x10
	sub	x10, x18, x10
# was:	sub	_mulres_3_, _minus_L_17_, _minus_R_18_
	j	l.endif_13_
l.else_12_:
	mv	x18, x11
# was:	mv	_plus_L_23_, _param_y_2_
# 	mv	_minus_L_26_,_param_x_1_
	li	x12, 1
# was:	li	_minus_R_27_, 1
	sub	x10, x10, x12
# was:	sub	_arg_25_, _minus_L_26_, _minus_R_27_
# 	mv	_arg_28_,_param_y_2_
# 	mv	x10,_arg_25_
# 	mv	x11,_arg_28_
	jal	f.mul
# was:	jal	f.mul, x10 x11
# 	mv	_plus_R_24_,x10
	add	x10, x18, x10
# was:	add	_mulres_3_, _plus_L_23_, _plus_R_24_
l.endif_13_:
l.endif_6_:
# 	mv	x10,_mulres_3_
	addi	x2, x2, 8
	lw	x18, -8(x2)
	lw	x1, -4(x2)
	jr	x1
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
	jal	p.getint
# was:	jal	p.getint, 
	mv	x19, x10
# was:	mv	_let_n_30_, x10
# 	mv	_lt_L_35_,_let_n_30_
	li	x10, 1
# was:	li	_lt_R_36_, 1
	slt	x10, x19, x10
# was:	slt	_cond_34_, _lt_L_35_, _lt_R_36_
	bne	x10, x0, l.then_31_
# was:	bne	_cond_34_, x0, l.then_31_
	j	l.else_32_
l.then_31_:
	la	x10, s.Incorre_39_
# was:	la	_tmp_38_, s.Incorre_39_
# s.Incorre_39_: string "Incorrect Input!"
# 	mv	_let_trash_37_,_tmp_38_
# 	mv	x10,_tmp_38_
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x18, 0
# was:	li	_mainres_29_, 0
	j	l.endif_33_
l.else_32_:
# 	mv	_size_45_,_let_n_30_
	bge	x19, x0, l.safe_46_
# was:	bge	_size_45_, x0, l.safe_46_
	li	x10, 17
# was:	li	x10, 17
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_46_:
	mv	x10, x3
# was:	mv	_arr_42_, x3
	slli	x11, x19, 2
# was:	slli	_tmp_51_, _size_45_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_51_, _tmp_51_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_51_
	sw	x19, 0(x10)
# was:	sw	_size_45_, 0(_arr_42_)
	addi	x11, x10, 4
# was:	addi	_addr_47_, _arr_42_, 4
	mv	x12, x0
# was:	mv	_i_48_, x0
l.loop_beg_49_:
	bge	x12, x19, l.loop_end_50_
# was:	bge	_i_48_, _size_45_, l.loop_end_50_
	sw	x12, 0(x11)
# was:	sw	_i_48_, 0(_addr_47_)
	addi	x11, x11, 4
# was:	addi	_addr_47_, _addr_47_, 4
	addi	x12, x12, 1
# was:	addi	_i_48_, _i_48_, 1
	j	l.loop_beg_49_
l.loop_end_50_:
	lw	x20, 0(x10)
# was:	lw	_size_41_, 0(_arr_42_)
	mv	x18, x3
# was:	mv	_let_arr_40_, x3
	slli	x11, x20, 2
# was:	slli	_tmp_57_, _size_41_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_57_, _tmp_57_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_57_
	sw	x20, 0(x18)
# was:	sw	_size_41_, 0(_let_arr_40_)
	addi	x21, x18, 4
# was:	addi	_addrg_52_, _let_arr_40_, 4
	mv	x22, x0
# was:	mv	_i_53_, x0
	addi	x23, x10, 4
# was:	addi	_elem_43_, _arr_42_, 4
l.loop_beg_54_:
	bge	x22, x20, l.loop_end_55_
# was:	bge	_i_53_, _size_41_, l.loop_end_55_
	lw	x10, 0(x23)
# was:	lw	_res_44_, 0(_elem_43_)
	addi	x23, x23, 4
# was:	addi	_elem_43_, _elem_43_, 4
	jal	p.getint
# was:	jal	p.getint, 
# 	mv	_fun_arg_res_56_,x10
# 	mv	_res_44_,_fun_arg_res_56_
	sw	x10, 0(x21)
# was:	sw	_res_44_, 0(_addrg_52_)
	addi	x21, x21, 4
# was:	addi	_addrg_52_, _addrg_52_, 4
	addi	x22, x22, 1
# was:	addi	_i_53_, _i_53_, 1
	j	l.loop_beg_54_
l.loop_end_55_:
# 	mv	_size_63_,_let_n_30_
	bge	x19, x0, l.safe_64_
# was:	bge	_size_63_, x0, l.safe_64_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_64_:
	mv	x14, x3
# was:	mv	_arr_60_, x3
	slli	x10, x19, 2
# was:	slli	_tmp_69_, _size_63_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_69_, _tmp_69_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_69_
	sw	x19, 0(x14)
# was:	sw	_size_63_, 0(_arr_60_)
	addi	x11, x14, 4
# was:	addi	_addr_65_, _arr_60_, 4
	mv	x10, x0
# was:	mv	_i_66_, x0
l.loop_beg_67_:
	bge	x10, x19, l.loop_end_68_
# was:	bge	_i_66_, _size_63_, l.loop_end_68_
	sw	x10, 0(x11)
# was:	sw	_i_66_, 0(_addr_65_)
	addi	x11, x11, 4
# was:	addi	_addr_65_, _addr_65_, 4
	addi	x10, x10, 1
# was:	addi	_i_66_, _i_66_, 1
	j	l.loop_beg_67_
l.loop_end_68_:
	lw	x11, 0(x14)
# was:	lw	_size_59_, 0(_arr_60_)
	mv	x10, x3
# was:	mv	_let_difs_58_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_110_, _size_59_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_110_, _tmp_110_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_110_
	sw	x11, 0(x10)
# was:	sw	_size_59_, 0(_let_difs_58_)
	addi	x13, x10, 4
# was:	addi	_addrg_70_, _let_difs_58_, 4
	mv	x12, x0
# was:	mv	_i_71_, x0
	addi	x14, x14, 4
# was:	addi	_elem_61_, _arr_60_, 4
l.loop_beg_72_:
	bge	x12, x11, l.loop_end_73_
# was:	bge	_i_71_, _size_59_, l.loop_end_73_
	lw	x16, 0(x14)
# was:	lw	_res_62_, 0(_elem_61_)
	addi	x14, x14, 4
# was:	addi	_elem_61_, _elem_61_, 4
# 	mv	_eq_L_79_,_res_62_
	li	x17, 0
# was:	li	_eq_R_80_, 0
	li	x15, 0
# was:	li	_cond_78_, 0
	bne	x16, x17, l.false_81_
# was:	bne	_eq_L_79_, _eq_R_80_, l.false_81_
	li	x15, 1
# was:	li	_cond_78_, 1
l.false_81_:
	bne	x15, x0, l.then_75_
# was:	bne	_cond_78_, x0, l.then_75_
	j	l.else_76_
l.then_75_:
	li	x17, 0
# was:	li	_arr_ind_84_, 0
	addi	x16, x18, 4
# was:	addi	_arr_data_85_, _let_arr_40_, 4
	bge	x17, x0, l.nonneg_88_
# was:	bge	_arr_ind_84_, x0, l.nonneg_88_
l.error_87_:
	li	x10, 20
# was:	li	x10, 20
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_88_:
	lw	x15, 0(x18)
# was:	lw	_size_86_, 0(_let_arr_40_)
	bge	x17, x15, l.error_87_
# was:	bge	_arr_ind_84_, _size_86_, l.error_87_
	slli	x17, x17, 2
# was:	slli	_arr_ind_84_, _arr_ind_84_, 2
	add	x16, x16, x17
# was:	add	_arr_data_85_, _arr_data_85_, _arr_ind_84_
	lw	x17, 0(x16)
# was:	lw	_minus_L_82_, 0(_arr_data_85_)
# 	mv	_minus_L_90_,_let_n_30_
	li	x15, 1
# was:	li	_minus_R_91_, 1
	sub	x20, x19, x15
# was:	sub	_arr_ind_89_, _minus_L_90_, _minus_R_91_
	addi	x15, x18, 4
# was:	addi	_arr_data_92_, _let_arr_40_, 4
	bge	x20, x0, l.nonneg_95_
# was:	bge	_arr_ind_89_, x0, l.nonneg_95_
l.error_94_:
	li	x10, 20
# was:	li	x10, 20
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_95_:
	lw	x16, 0(x18)
# was:	lw	_size_93_, 0(_let_arr_40_)
	bge	x20, x16, l.error_94_
# was:	bge	_arr_ind_89_, _size_93_, l.error_94_
	slli	x20, x20, 2
# was:	slli	_arr_ind_89_, _arr_ind_89_, 2
	add	x15, x15, x20
# was:	add	_arr_data_92_, _arr_data_92_, _arr_ind_89_
	lw	x15, 0(x15)
# was:	lw	_minus_R_83_, 0(_arr_data_92_)
	sub	x16, x17, x15
# was:	sub	_fun_arg_res_74_, _minus_L_82_, _minus_R_83_
	j	l.endif_77_
l.else_76_:
	mv	x20, x16
# was:	mv	_arr_ind_98_, _res_62_
	addi	x15, x18, 4
# was:	addi	_arr_data_99_, _let_arr_40_, 4
	bge	x20, x0, l.nonneg_102_
# was:	bge	_arr_ind_98_, x0, l.nonneg_102_
l.error_101_:
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_102_:
	lw	x17, 0(x18)
# was:	lw	_size_100_, 0(_let_arr_40_)
	bge	x20, x17, l.error_101_
# was:	bge	_arr_ind_98_, _size_100_, l.error_101_
	slli	x20, x20, 2
# was:	slli	_arr_ind_98_, _arr_ind_98_, 2
	add	x15, x15, x20
# was:	add	_arr_data_99_, _arr_data_99_, _arr_ind_98_
	lw	x15, 0(x15)
# was:	lw	_minus_L_96_, 0(_arr_data_99_)
	mv	x17, x16
# was:	mv	_minus_L_104_, _res_62_
	li	x16, 1
# was:	li	_minus_R_105_, 1
	sub	x16, x17, x16
# was:	sub	_arr_ind_103_, _minus_L_104_, _minus_R_105_
	addi	x20, x18, 4
# was:	addi	_arr_data_106_, _let_arr_40_, 4
	bge	x16, x0, l.nonneg_109_
# was:	bge	_arr_ind_103_, x0, l.nonneg_109_
l.error_108_:
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_109_:
	lw	x17, 0(x18)
# was:	lw	_size_107_, 0(_let_arr_40_)
	bge	x16, x17, l.error_108_
# was:	bge	_arr_ind_103_, _size_107_, l.error_108_
	slli	x16, x16, 2
# was:	slli	_arr_ind_103_, _arr_ind_103_, 2
	add	x20, x20, x16
# was:	add	_arr_data_106_, _arr_data_106_, _arr_ind_103_
	lw	x16, 0(x20)
# was:	lw	_minus_R_97_, 0(_arr_data_106_)
	sub	x16, x15, x16
# was:	sub	_fun_arg_res_74_, _minus_L_96_, _minus_R_97_
l.endif_77_:
# 	mv	_res_62_,_fun_arg_res_74_
	sw	x16, 0(x13)
# was:	sw	_res_62_, 0(_addrg_70_)
	addi	x13, x13, 4
# was:	addi	_addrg_70_, _addrg_70_, 4
	addi	x12, x12, 1
# was:	addi	_i_71_, _i_71_, 1
	j	l.loop_beg_72_
l.loop_end_73_:
	mv	x19, x10
# was:	mv	_arr_112_, _let_difs_58_
	lw	x18, 0(x19)
# was:	lw	_size_113_, 0(_arr_112_)
	li	x21, 0
# was:	li	_let_res_111_, 0
	addi	x19, x19, 4
# was:	addi	_arr_112_, _arr_112_, 4
	mv	x20, x0
# was:	mv	_ind_var_114_, x0
l.loop_beg_116_:
	bge	x20, x18, l.loop_end_117_
# was:	bge	_ind_var_114_, _size_113_, l.loop_end_117_
	lw	x11, 0(x19)
# was:	lw	_tmp_115_, 0(_arr_112_)
	addi	x19, x19, 4
# was:	addi	_arr_112_, _arr_112_, 4
# 	mv	_plus_L_119_,_let_res_111_
	mv	x10, x11
# was:	mv	_arg_121_, _tmp_115_
# 	mv	_arg_122_,_tmp_115_
# 	mv	x10,_arg_121_
# 	mv	x11,_arg_122_
	jal	f.mul
# was:	jal	f.mul, x10 x11
# 	mv	_plus_R_120_,x10
	add	x21, x21, x10
# was:	add	_fun_arg_res_118_, _plus_L_119_, _plus_R_120_
# 	mv	_let_res_111_,_fun_arg_res_118_
	addi	x20, x20, 1
# was:	addi	_ind_var_114_, _ind_var_114_, 1
	j	l.loop_beg_116_
l.loop_end_117_:
	mv	x18, x21
# was:	mv	_tmp_123_, _let_res_111_
# 	mv	_mainres_29_,_tmp_123_
	mv	x10, x18
# was:	mv	x10, _mainres_29_
	jal	p.putint
# was:	jal	p.putint, x10
l.endif_33_:
	mv	x10, x18
# was:	mv	x10, _mainres_29_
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
s.Incorre_39_:
	.word	16
	.ascii	"Incorrect Input!"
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