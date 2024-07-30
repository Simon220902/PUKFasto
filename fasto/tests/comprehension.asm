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
	jal	p.getint
# was:	jal	p.getint, 
	mv	x12, x10
# was:	mv	_let_n_2_, x10
# 	mv	_size_4_,_let_n_2_
	bge	x12, x0, l.safe_5_
# was:	bge	_size_4_, x0, l.safe_5_
	li	x10, 6
# was:	li	x10, 6
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_5_:
	mv	x15, x3
# was:	mv	_let_x_3_, x3
	slli	x10, x12, 2
# was:	slli	_tmp_10_, _size_4_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_10_, _tmp_10_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_10_
	sw	x12, 0(x15)
# was:	sw	_size_4_, 0(_let_x_3_)
	addi	x11, x15, 4
# was:	addi	_addr_6_, _let_x_3_, 4
	mv	x10, x0
# was:	mv	_i_7_, x0
l.loop_beg_8_:
	bge	x10, x12, l.loop_end_9_
# was:	bge	_i_7_, _size_4_, l.loop_end_9_
	sw	x10, 0(x11)
# was:	sw	_i_7_, 0(_addr_6_)
	addi	x11, x11, 4
# was:	addi	_addr_6_, _addr_6_, 4
	addi	x10, x10, 1
# was:	addi	_i_7_, _i_7_, 1
	j	l.loop_beg_8_
l.loop_end_9_:
	mv	x10, x12
# was:	mv	_size_12_, _let_n_2_
	bge	x10, x0, l.safe_13_
# was:	bge	_size_12_, x0, l.safe_13_
	li	x10, 7
# was:	li	x10, 7
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_13_:
	mv	x16, x3
# was:	mv	_let_y_11_, x3
	slli	x11, x10, 2
# was:	slli	_tmp_18_, _size_12_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_18_, _tmp_18_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_18_
	sw	x10, 0(x16)
# was:	sw	_size_12_, 0(_let_y_11_)
	addi	x11, x16, 4
# was:	addi	_addr_14_, _let_y_11_, 4
	mv	x12, x0
# was:	mv	_i_15_, x0
l.loop_beg_16_:
	bge	x12, x10, l.loop_end_17_
# was:	bge	_i_15_, _size_12_, l.loop_end_17_
	sw	x12, 0(x11)
# was:	sw	_i_15_, 0(_addr_14_)
	addi	x11, x11, 4
# was:	addi	_addr_14_, _addr_14_, 4
	addi	x12, x12, 1
# was:	addi	_i_15_, _i_15_, 1
	j	l.loop_beg_16_
l.loop_end_17_:
# 	mv	_len_arr_36_,_let_x_3_
	lw	x10, 0(x15)
# was:	lw	_times_L_34_, 0(_len_arr_36_)
# 	mv	_len_arr_37_,_let_y_11_
	lw	x11, 0(x16)
# was:	lw	_times_R_35_, 0(_len_arr_37_)
	mul	x10, x10, x11
# was:	mul	_size_33_, _times_L_34_, _times_R_35_
	bge	x10, x0, l.safe_38_
# was:	bge	_size_33_, x0, l.safe_38_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_38_:
	mv	x14, x3
# was:	mv	_arr_30_, x3
	slli	x11, x10, 2
# was:	slli	_tmp_43_, _size_33_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_43_, _tmp_43_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_43_
	sw	x10, 0(x14)
# was:	sw	_size_33_, 0(_arr_30_)
	addi	x11, x14, 4
# was:	addi	_addr_39_, _arr_30_, 4
	mv	x12, x0
# was:	mv	_i_40_, x0
l.loop_beg_41_:
	bge	x12, x10, l.loop_end_42_
# was:	bge	_i_40_, _size_33_, l.loop_end_42_
	sw	x12, 0(x11)
# was:	sw	_i_40_, 0(_addr_39_)
	addi	x11, x11, 4
# was:	addi	_addr_39_, _addr_39_, 4
	addi	x12, x12, 1
# was:	addi	_i_40_, _i_40_, 1
	j	l.loop_beg_41_
l.loop_end_42_:
	lw	x11, 0(x14)
# was:	lw	_size_29_, 0(_arr_30_)
	mv	x10, x3
# was:	mv	_arr_26_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_98_, _size_29_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_98_, _tmp_98_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_98_
	sw	x11, 0(x10)
# was:	sw	_size_29_, 0(_arr_26_)
	addi	x12, x10, 4
# was:	addi	_addrg_44_, _arr_26_, 4
	mv	x13, x0
# was:	mv	_i_45_, x0
	addi	x14, x14, 4
# was:	addi	_elem_31_, _arr_30_, 4
l.loop_beg_46_:
	bge	x13, x11, l.loop_end_47_
# was:	bge	_i_45_, _size_29_, l.loop_end_47_
	lw	x21, 0(x14)
# was:	lw	_res_32_, 0(_elem_31_)
	addi	x14, x14, 4
# was:	addi	_elem_31_, _elem_31_, 4
# 	mv	_len_arr_55_,_let_y_11_
	lw	x17, 0(x16)
# was:	lw	_divide_R_54_, 0(_len_arr_55_)
	bne	x17, x0, l.safe_56_
# was:	bne	_divide_R_54_, x0, l.safe_56_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_56_:
# 	mv	_divide_L_53_,_res_32_
	div	x18, x21, x17
# was:	div	_minus_L_51_, _divide_L_53_, _divide_R_54_
# 	mv	_len_arr_65_,_let_x_3_
	lw	x19, 0(x15)
# was:	lw	_divide_R_60_, 0(_len_arr_65_)
	bne	x19, x0, l.safe_66_
# was:	bne	_divide_R_60_, x0, l.safe_66_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_66_:
# 	mv	_len_arr_63_,_let_y_11_
	lw	x17, 0(x16)
# was:	lw	_divide_R_62_, 0(_len_arr_63_)
	bne	x17, x0, l.safe_64_
# was:	bne	_divide_R_62_, x0, l.safe_64_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_64_:
# 	mv	_divide_L_61_,_res_32_
	div	x17, x21, x17
# was:	div	_divide_L_59_, _divide_L_61_, _divide_R_62_
	div	x17, x17, x19
# was:	div	_times_L_57_, _divide_L_59_, _divide_R_60_
# 	mv	_len_arr_67_,_let_x_3_
	lw	x19, 0(x15)
# was:	lw	_times_R_58_, 0(_len_arr_67_)
	mul	x17, x17, x19
# was:	mul	_minus_R_52_, _times_L_57_, _times_R_58_
	sub	x18, x18, x17
# was:	sub	_arr_ind_50_, _minus_L_51_, _minus_R_52_
	addi	x17, x15, 4
# was:	addi	_arr_data_68_, _let_x_3_, 4
	bge	x18, x0, l.nonneg_71_
# was:	bge	_arr_ind_50_, x0, l.nonneg_71_
l.error_70_:
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_71_:
	lw	x19, 0(x15)
# was:	lw	_size_69_, 0(_let_x_3_)
	bge	x18, x19, l.error_70_
# was:	bge	_arr_ind_50_, _size_69_, l.error_70_
	slli	x18, x18, 2
# was:	slli	_arr_ind_50_, _arr_ind_50_, 2
	add	x17, x17, x18
# was:	add	_arr_data_68_, _arr_data_68_, _arr_ind_50_
	lw	x17, 0(x17)
# was:	lw	_let_i_49_, 0(_arr_data_68_)
	li	x18, 1
# was:	li	_divide_R_77_, 1
	bne	x18, x0, l.safe_78_
# was:	bne	_divide_R_77_, x0, l.safe_78_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_78_:
# 	mv	_divide_L_76_,_res_32_
	div	x18, x21, x18
# was:	div	_minus_L_74_, _divide_L_76_, _divide_R_77_
# 	mv	_len_arr_86_,_let_y_11_
	lw	x19, 0(x16)
# was:	lw	_divide_R_82_, 0(_len_arr_86_)
	bne	x19, x0, l.safe_87_
# was:	bne	_divide_R_82_, x0, l.safe_87_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_87_:
	li	x20, 1
# was:	li	_divide_R_84_, 1
	bne	x20, x0, l.safe_85_
# was:	bne	_divide_R_84_, x0, l.safe_85_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_85_:
# 	mv	_divide_L_83_,_res_32_
	div	x20, x21, x20
# was:	div	_divide_L_81_, _divide_L_83_, _divide_R_84_
	div	x19, x20, x19
# was:	div	_times_L_79_, _divide_L_81_, _divide_R_82_
# 	mv	_len_arr_88_,_let_y_11_
	lw	x20, 0(x16)
# was:	lw	_times_R_80_, 0(_len_arr_88_)
	mul	x19, x19, x20
# was:	mul	_minus_R_75_, _times_L_79_, _times_R_80_
	sub	x19, x18, x19
# was:	sub	_arr_ind_73_, _minus_L_74_, _minus_R_75_
	addi	x18, x16, 4
# was:	addi	_arr_data_89_, _let_y_11_, 4
	bge	x19, x0, l.nonneg_92_
# was:	bge	_arr_ind_73_, x0, l.nonneg_92_
l.error_91_:
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_92_:
	lw	x20, 0(x16)
# was:	lw	_size_90_, 0(_let_y_11_)
	bge	x19, x20, l.error_91_
# was:	bge	_arr_ind_73_, _size_90_, l.error_91_
	slli	x19, x19, 2
# was:	slli	_arr_ind_73_, _arr_ind_73_, 2
	add	x18, x18, x19
# was:	add	_arr_data_89_, _arr_data_89_, _arr_ind_73_
	lw	x18, 0(x18)
# was:	lw	_let_j_72_, 0(_arr_data_89_)
	li	x19, 2
# was:	li	_divide_R_94_, 2
	bne	x19, x0, l.safe_97_
# was:	bne	_divide_R_94_, x0, l.safe_97_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_97_:
# 	mv	_plus_L_95_,_let_i_49_
# 	mv	_plus_R_96_,_let_j_72_
	add	x17, x17, x18
# was:	add	_divide_L_93_, _plus_L_95_, _plus_R_96_
	div	x21, x17, x19
# was:	div	_fun_arg_res_48_, _divide_L_93_, _divide_R_94_
# 	mv	_res_32_,_fun_arg_res_48_
	sw	x21, 0(x12)
# was:	sw	_res_32_, 0(_addrg_44_)
	addi	x12, x12, 4
# was:	addi	_addrg_44_, _addrg_44_, 4
	addi	x13, x13, 1
# was:	addi	_i_45_, _i_45_, 1
	j	l.loop_beg_46_
l.loop_end_47_:
	lw	x11, 0(x10)
# was:	lw	_size_25_, 0(_arr_26_)
	mv	x16, x3
# was:	mv	_arr_21_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_106_, _size_25_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_106_, _tmp_106_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_106_
	sw	x11, 0(x16)
# was:	sw	_size_25_, 0(_arr_21_)
	addi	x13, x16, 4
# was:	addi	_addrg_99_, _arr_21_, 4
	mv	x12, x0
# was:	mv	_i_100_, x0
	addi	x10, x10, 4
# was:	addi	_elem_27_, _arr_26_, 4
l.loop_beg_101_:
	bge	x12, x11, l.loop_end_102_
# was:	bge	_i_100_, _size_25_, l.loop_end_102_
	lw	x14, 0(x10)
# was:	lw	_res_28_, 0(_elem_27_)
	addi	x10, x10, 4
# was:	addi	_elem_27_, _elem_27_, 4
	mv	x15, x14
# was:	mv	_times_L_104_, _res_28_
# 	mv	_times_R_105_,_res_28_
	mul	x14, x15, x14
# was:	mul	_fun_arg_res_103_, _times_L_104_, _times_R_105_
# 	mv	_res_28_,_fun_arg_res_103_
	sw	x14, 0(x13)
# was:	sw	_res_28_, 0(_addrg_99_)
	addi	x13, x13, 4
# was:	addi	_addrg_99_, _addrg_99_, 4
	addi	x12, x12, 1
# was:	addi	_i_100_, _i_100_, 1
	j	l.loop_beg_101_
l.loop_end_102_:
	lw	x11, 0(x16)
# was:	lw	_size_20_, 0(_arr_21_)
	mv	x12, x3
# was:	mv	_let_x_I1_19_, x3
	slli	x10, x11, 2
# was:	slli	_tmp_124_, _size_20_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_124_, _tmp_124_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_124_
	sw	x11, 0(x12)
# was:	sw	_size_20_, 0(_let_x_I1_19_)
	addi	x15, x12, 4
# was:	addi	_addrg_107_, _let_x_I1_19_, 4
	mv	x14, x0
# was:	mv	_i_108_, x0
	mv	x13, x0
# was:	mv	_j_109_, x0
	addi	x16, x16, 4
# was:	addi	_elem_addrg_22_, _arr_21_, 4
l.loop_beg_110_:
	bge	x14, x11, l.loop_end_111_
# was:	bge	_i_108_, _size_20_, l.loop_end_111_
	lw	x17, 0(x16)
# was:	lw	_elem_23_, 0(_elem_addrg_22_)
	addi	x16, x16, 4
# was:	addi	_elem_addrg_22_, _elem_addrg_22_, 4
# 	mv	_minus_L_116_,_elem_23_
	li	x10, 5
# was:	li	_divide_R_121_, 5
	bne	x10, x0, l.safe_122_
# was:	bne	_divide_R_121_, x0, l.safe_122_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_122_:
	mv	x18, x17
# was:	mv	_divide_L_120_, _elem_23_
	div	x10, x18, x10
# was:	div	_times_L_118_, _divide_L_120_, _divide_R_121_
	li	x18, 5
# was:	li	_times_R_119_, 5
	mul	x10, x10, x18
# was:	mul	_minus_R_117_, _times_L_118_, _times_R_119_
	sub	x19, x17, x10
# was:	sub	_eq_L_114_, _minus_L_116_, _minus_R_117_
	li	x18, 0
# was:	li	_eq_R_115_, 0
	li	x10, 0
# was:	li	_fun_arg_res_113_, 0
	bne	x19, x18, l.false_123_
# was:	bne	_eq_L_114_, _eq_R_115_, l.false_123_
	li	x10, 1
# was:	li	_fun_arg_res_113_, 1
l.false_123_:
# 	mv	_cond_24_,_fun_arg_res_113_
	beq	x10, x0, l.cond_false_112_
# was:	beq	_cond_24_, x0, l.cond_false_112_
	sw	x17, 0(x15)
# was:	sw	_elem_23_, 0(_addrg_107_)
	addi	x15, x15, 4
# was:	addi	_addrg_107_, _addrg_107_, 4
	addi	x13, x13, 1
# was:	addi	_j_109_, _j_109_, 1
l.cond_false_112_:
	addi	x14, x14, 1
# was:	addi	_i_108_, _i_108_, 1
	j	l.loop_beg_110_
l.loop_end_111_:
	sw	x13, 0(x12)
# was:	sw	_j_109_, 0(_let_x_I1_19_)
# 	mv	_arr_126_,_let_x_I1_19_
	lw	x18, 0(x12)
# was:	lw	_size_125_, 0(_arr_126_)
	mv	x19, x3
# was:	mv	_mainres_1_, x3
	slli	x10, x18, 2
# was:	slli	_tmp_135_, _size_125_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_135_, _tmp_135_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_135_
	sw	x18, 0(x19)
# was:	sw	_size_125_, 0(_mainres_1_)
	addi	x20, x19, 4
# was:	addi	_addrg_129_, _mainres_1_, 4
	mv	x21, x0
# was:	mv	_i_130_, x0
	addi	x22, x12, 4
# was:	addi	_elem_127_, _arr_126_, 4
l.loop_beg_131_:
	bge	x21, x18, l.loop_end_132_
# was:	bge	_i_130_, _size_125_, l.loop_end_132_
	lw	x23, 0(x22)
# was:	lw	_res_128_, 0(_elem_127_)
	addi	x22, x22, 4
# was:	addi	_elem_127_, _elem_127_, 4
# 	mv	_tmp_134_,_res_128_
# 	mv	_fun_arg_res_133_,_tmp_134_
	mv	x10, x23
# was:	mv	x10, _fun_arg_res_133_
	jal	p.putint
# was:	jal	p.putint, x10
# 	mv	_res_128_,_fun_arg_res_133_
	sw	x23, 0(x20)
# was:	sw	_res_128_, 0(_addrg_129_)
	addi	x20, x20, 4
# was:	addi	_addrg_129_, _addrg_129_, 4
	addi	x21, x21, 1
# was:	addi	_i_130_, _i_130_, 1
	j	l.loop_beg_131_
l.loop_end_132_:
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