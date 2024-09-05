	.text	0x00400000
	la	x3, d.heap
	jal	f.main
	jal	p.stop
# User functions
# Function write_int
f.write_int:
	sw	x1, -4(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -8
	addi	x2, x2, 8
# was:	addi	x2, x2, 8
# 	mv	_param_x_1_,x10
	addi	x2, x2, -8
# was:	addi	x2, x2, -8
# 	mv	_tmp_3_,_param_x_1_
	mv	x18, x10
# was:	mv	_write_intres_2_, _tmp_3_
	mv	x10, x18
# was:	mv	x10, _write_intres_2_
	jal	p.putint
# was:	jal	p.putint, x10
	mv	x10, x18
# was:	mv	x10, _write_intres_2_
	addi	x2, x2, 8
	lw	x18, -8(x2)
	lw	x1, -4(x2)
	jr	x1
# Function write_int_arr
f.write_int_arr:
	sw	x1, -4(x2)
	sw	x22, -24(x2)
	sw	x21, -20(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -24
	addi	x2, x2, 24
# was:	addi	x2, x2, 24
# 	mv	_param_x_4_,x10
	addi	x2, x2, -24
# was:	addi	x2, x2, -24
# 	mv	_arr_7_,_param_x_4_
	lw	x18, 0(x10)
# was:	lw	_size_6_, 0(_arr_7_)
	mv	x19, x3
# was:	mv	_write_int_arrres_5_, x3
	slli	x11, x18, 2
# was:	slli	_tmp_15_, _size_6_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_15_, _tmp_15_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_15_
	sw	x18, 0(x19)
# was:	sw	_size_6_, 0(_write_int_arrres_5_)
	addi	x20, x19, 4
# was:	addi	_addrg_10_, _write_int_arrres_5_, 4
	mv	x21, x0
# was:	mv	_i_11_, x0
	addi	x22, x10, 4
# was:	addi	_elem_8_, _arr_7_, 4
l.loop_beg_12_:
	bge	x21, x18, l.loop_end_13_
# was:	bge	_i_11_, _size_6_, l.loop_end_13_
	lw	x10, 0(x22)
# was:	lw	_res_9_, 0(_elem_8_)
	addi	x22, x22, 4
# was:	addi	_elem_8_, _elem_8_, 4
# 	mv	x10,_res_9_
	jal	f.write_int
# was:	jal	f.write_int, x10
# 	mv	_tmp_14_,x10
# 	mv	_res_9_,_tmp_14_
	sw	x10, 0(x20)
# was:	sw	_res_9_, 0(_addrg_10_)
	addi	x20, x20, 4
# was:	addi	_addrg_10_, _addrg_10_, 4
	addi	x21, x21, 1
# was:	addi	_i_11_, _i_11_, 1
	j	l.loop_beg_12_
l.loop_end_13_:
	mv	x10, x19
# was:	mv	x10, _write_int_arrres_5_
	addi	x2, x2, 24
	lw	x22, -24(x2)
	lw	x21, -20(x2)
	lw	x20, -16(x2)
	lw	x19, -12(x2)
	lw	x18, -8(x2)
	lw	x1, -4(x2)
	jr	x1
# Function main
f.main:
	sw	x1, -4(x2)
	sw	x21, -20(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -20
	addi	x2, x2, 20
# was:	addi	x2, x2, 20
	addi	x2, x2, -20
# was:	addi	x2, x2, -20
	jal	p.getint
# was:	jal	p.getint, 
	mv	x12, x10
# was:	mv	_let_n_17_, x10
# 	mv	_size_19_,_let_n_17_
	bge	x12, x0, l.safe_20_
# was:	bge	_size_19_, x0, l.safe_20_
	li	x10, 6
# was:	li	x10, 6
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_20_:
	mv	x15, x3
# was:	mv	_let_x_18_, x3
	slli	x10, x12, 2
# was:	slli	_tmp_25_, _size_19_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_25_, _tmp_25_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_25_
	sw	x12, 0(x15)
# was:	sw	_size_19_, 0(_let_x_18_)
	addi	x10, x15, 4
# was:	addi	_addr_21_, _let_x_18_, 4
	mv	x11, x0
# was:	mv	_i_22_, x0
l.loop_beg_23_:
	bge	x11, x12, l.loop_end_24_
# was:	bge	_i_22_, _size_19_, l.loop_end_24_
	sw	x11, 0(x10)
# was:	sw	_i_22_, 0(_addr_21_)
	addi	x10, x10, 4
# was:	addi	_addr_21_, _addr_21_, 4
	addi	x11, x11, 1
# was:	addi	_i_22_, _i_22_, 1
	j	l.loop_beg_23_
l.loop_end_24_:
	mv	x11, x12
# was:	mv	_size_27_, _let_n_17_
	bge	x11, x0, l.safe_28_
# was:	bge	_size_27_, x0, l.safe_28_
	li	x10, 7
# was:	li	x10, 7
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_28_:
	mv	x16, x3
# was:	mv	_let_y_26_, x3
	slli	x10, x11, 2
# was:	slli	_tmp_33_, _size_27_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_33_, _tmp_33_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_33_
	sw	x11, 0(x16)
# was:	sw	_size_27_, 0(_let_y_26_)
	addi	x10, x16, 4
# was:	addi	_addr_29_, _let_y_26_, 4
	mv	x12, x0
# was:	mv	_i_30_, x0
l.loop_beg_31_:
	bge	x12, x11, l.loop_end_32_
# was:	bge	_i_30_, _size_27_, l.loop_end_32_
	sw	x12, 0(x10)
# was:	sw	_i_30_, 0(_addr_29_)
	addi	x10, x10, 4
# was:	addi	_addr_29_, _addr_29_, 4
	addi	x12, x12, 1
# was:	addi	_i_30_, _i_30_, 1
	j	l.loop_beg_31_
l.loop_end_32_:
# 	mv	_len_arr_51_,_let_x_18_
	lw	x10, 0(x15)
# was:	lw	_times_L_49_, 0(_len_arr_51_)
# 	mv	_len_arr_54_,_let_y_26_
	lw	x12, 0(x16)
# was:	lw	_times_L_52_, 0(_len_arr_54_)
	li	x11, 1
# was:	li	_times_R_53_, 1
	mul	x11, x12, x11
# was:	mul	_times_R_50_, _times_L_52_, _times_R_53_
	mul	x10, x10, x11
# was:	mul	_size_48_, _times_L_49_, _times_R_50_
	bge	x10, x0, l.safe_55_
# was:	bge	_size_48_, x0, l.safe_55_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_55_:
	mv	x14, x3
# was:	mv	_arr_45_, x3
	slli	x11, x10, 2
# was:	slli	_tmp_60_, _size_48_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_60_, _tmp_60_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_60_
	sw	x10, 0(x14)
# was:	sw	_size_48_, 0(_arr_45_)
	addi	x12, x14, 4
# was:	addi	_addr_56_, _arr_45_, 4
	mv	x11, x0
# was:	mv	_i_57_, x0
l.loop_beg_58_:
	bge	x11, x10, l.loop_end_59_
# was:	bge	_i_57_, _size_48_, l.loop_end_59_
	sw	x11, 0(x12)
# was:	sw	_i_57_, 0(_addr_56_)
	addi	x12, x12, 4
# was:	addi	_addr_56_, _addr_56_, 4
	addi	x11, x11, 1
# was:	addi	_i_57_, _i_57_, 1
	j	l.loop_beg_58_
l.loop_end_59_:
	lw	x11, 0(x14)
# was:	lw	_size_44_, 0(_arr_45_)
	mv	x10, x3
# was:	mv	_arr_41_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_119_, _size_44_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_119_, _tmp_119_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_119_
	sw	x11, 0(x10)
# was:	sw	_size_44_, 0(_arr_41_)
	addi	x13, x10, 4
# was:	addi	_addrg_61_, _arr_41_, 4
	mv	x12, x0
# was:	mv	_i_62_, x0
	addi	x14, x14, 4
# was:	addi	_elem_46_, _arr_45_, 4
l.loop_beg_63_:
	bge	x12, x11, l.loop_end_64_
# was:	bge	_i_62_, _size_44_, l.loop_end_64_
	lw	x17, 0(x14)
# was:	lw	_res_47_, 0(_elem_46_)
	addi	x14, x14, 4
# was:	addi	_elem_46_, _elem_46_, 4
# 	mv	_len_arr_74_,_let_y_26_
	lw	x18, 0(x16)
# was:	lw	_times_L_72_, 0(_len_arr_74_)
	li	x19, 1
# was:	li	_times_R_73_, 1
	mul	x18, x18, x19
# was:	mul	_divide_R_71_, _times_L_72_, _times_R_73_
	bne	x18, x0, l.safe_75_
# was:	bne	_divide_R_71_, x0, l.safe_75_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_75_:
# 	mv	_divide_L_70_,_res_47_
	div	x18, x17, x18
# was:	div	_minus_L_68_, _divide_L_70_, _divide_R_71_
# 	mv	_len_arr_86_,_let_x_18_
	lw	x19, 0(x15)
# was:	lw	_divide_R_79_, 0(_len_arr_86_)
	bne	x19, x0, l.safe_87_
# was:	bne	_divide_R_79_, x0, l.safe_87_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_87_:
# 	mv	_len_arr_84_,_let_y_26_
	lw	x21, 0(x16)
# was:	lw	_times_L_82_, 0(_len_arr_84_)
	li	x20, 1
# was:	li	_times_R_83_, 1
	mul	x20, x21, x20
# was:	mul	_divide_R_81_, _times_L_82_, _times_R_83_
	bne	x20, x0, l.safe_85_
# was:	bne	_divide_R_81_, x0, l.safe_85_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_85_:
# 	mv	_divide_L_80_,_res_47_
	div	x20, x17, x20
# was:	div	_divide_L_78_, _divide_L_80_, _divide_R_81_
	div	x19, x20, x19
# was:	div	_times_L_76_, _divide_L_78_, _divide_R_79_
# 	mv	_len_arr_88_,_let_x_18_
	lw	x20, 0(x15)
# was:	lw	_times_R_77_, 0(_len_arr_88_)
	mul	x19, x19, x20
# was:	mul	_minus_R_69_, _times_L_76_, _times_R_77_
	sub	x18, x18, x19
# was:	sub	_arr_ind_67_, _minus_L_68_, _minus_R_69_
	addi	x19, x15, 4
# was:	addi	_arr_data_89_, _let_x_18_, 4
	bge	x18, x0, l.nonneg_92_
# was:	bge	_arr_ind_67_, x0, l.nonneg_92_
l.error_91_:
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_92_:
	lw	x20, 0(x15)
# was:	lw	_size_90_, 0(_let_x_18_)
	bge	x18, x20, l.error_91_
# was:	bge	_arr_ind_67_, _size_90_, l.error_91_
	slli	x18, x18, 2
# was:	slli	_arr_ind_67_, _arr_ind_67_, 2
	add	x19, x19, x18
# was:	add	_arr_data_89_, _arr_data_89_, _arr_ind_67_
	lw	x18, 0(x19)
# was:	lw	_let_i_66_, 0(_arr_data_89_)
	li	x19, 1
# was:	li	_divide_R_98_, 1
	bne	x19, x0, l.safe_99_
# was:	bne	_divide_R_98_, x0, l.safe_99_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_99_:
# 	mv	_divide_L_97_,_res_47_
	div	x19, x17, x19
# was:	div	_minus_L_95_, _divide_L_97_, _divide_R_98_
# 	mv	_len_arr_107_,_let_y_26_
	lw	x20, 0(x16)
# was:	lw	_divide_R_103_, 0(_len_arr_107_)
	bne	x20, x0, l.safe_108_
# was:	bne	_divide_R_103_, x0, l.safe_108_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_108_:
	li	x21, 1
# was:	li	_divide_R_105_, 1
	bne	x21, x0, l.safe_106_
# was:	bne	_divide_R_105_, x0, l.safe_106_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_106_:
# 	mv	_divide_L_104_,_res_47_
	div	x17, x17, x21
# was:	div	_divide_L_102_, _divide_L_104_, _divide_R_105_
	div	x17, x17, x20
# was:	div	_times_L_100_, _divide_L_102_, _divide_R_103_
# 	mv	_len_arr_109_,_let_y_26_
	lw	x20, 0(x16)
# was:	lw	_times_R_101_, 0(_len_arr_109_)
	mul	x17, x17, x20
# was:	mul	_minus_R_96_, _times_L_100_, _times_R_101_
	sub	x17, x19, x17
# was:	sub	_arr_ind_94_, _minus_L_95_, _minus_R_96_
	addi	x19, x16, 4
# was:	addi	_arr_data_110_, _let_y_26_, 4
	bge	x17, x0, l.nonneg_113_
# was:	bge	_arr_ind_94_, x0, l.nonneg_113_
l.error_112_:
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_113_:
	lw	x20, 0(x16)
# was:	lw	_size_111_, 0(_let_y_26_)
	bge	x17, x20, l.error_112_
# was:	bge	_arr_ind_94_, _size_111_, l.error_112_
	slli	x17, x17, 2
# was:	slli	_arr_ind_94_, _arr_ind_94_, 2
	add	x19, x19, x17
# was:	add	_arr_data_110_, _arr_data_110_, _arr_ind_94_
	lw	x17, 0(x19)
# was:	lw	_let_j_93_, 0(_arr_data_110_)
	li	x19, 2
# was:	li	_divide_R_115_, 2
	bne	x19, x0, l.safe_118_
# was:	bne	_divide_R_115_, x0, l.safe_118_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_118_:
# 	mv	_plus_L_116_,_let_i_66_
# 	mv	_plus_R_117_,_let_j_93_
	add	x17, x18, x17
# was:	add	_divide_L_114_, _plus_L_116_, _plus_R_117_
	div	x17, x17, x19
# was:	div	_fun_arg_res_65_, _divide_L_114_, _divide_R_115_
# 	mv	_res_47_,_fun_arg_res_65_
	sw	x17, 0(x13)
# was:	sw	_res_47_, 0(_addrg_61_)
	addi	x13, x13, 4
# was:	addi	_addrg_61_, _addrg_61_, 4
	addi	x12, x12, 1
# was:	addi	_i_62_, _i_62_, 1
	j	l.loop_beg_63_
l.loop_end_64_:
	lw	x11, 0(x10)
# was:	lw	_size_40_, 0(_arr_41_)
	mv	x12, x3
# was:	mv	_arr_36_, x3
	slli	x13, x11, 2
# was:	slli	_tmp_127_, _size_40_, 2
	addi	x13, x13, 4
# was:	addi	_tmp_127_, _tmp_127_, 4
	add	x3, x3, x13
# was:	add	x3, x3, _tmp_127_
	sw	x11, 0(x12)
# was:	sw	_size_40_, 0(_arr_36_)
	addi	x14, x12, 4
# was:	addi	_addrg_120_, _arr_36_, 4
	mv	x13, x0
# was:	mv	_i_121_, x0
	addi	x10, x10, 4
# was:	addi	_elem_42_, _arr_41_, 4
l.loop_beg_122_:
	bge	x13, x11, l.loop_end_123_
# was:	bge	_i_121_, _size_40_, l.loop_end_123_
	lw	x15, 0(x10)
# was:	lw	_res_43_, 0(_elem_42_)
	addi	x10, x10, 4
# was:	addi	_elem_42_, _elem_42_, 4
# 	mv	_times_L_125_,_res_43_
	mv	x16, x15
# was:	mv	_times_R_126_, _res_43_
	mul	x15, x15, x16
# was:	mul	_fun_arg_res_124_, _times_L_125_, _times_R_126_
# 	mv	_res_43_,_fun_arg_res_124_
	sw	x15, 0(x14)
# was:	sw	_res_43_, 0(_addrg_120_)
	addi	x14, x14, 4
# was:	addi	_addrg_120_, _addrg_120_, 4
	addi	x13, x13, 1
# was:	addi	_i_121_, _i_121_, 1
	j	l.loop_beg_122_
l.loop_end_123_:
	lw	x10, 0(x12)
# was:	lw	_size_35_, 0(_arr_36_)
	mv	x11, x3
# was:	mv	_arg_34_, x3
	slli	x13, x10, 2
# was:	slli	_tmp_145_, _size_35_, 2
	addi	x13, x13, 4
# was:	addi	_tmp_145_, _tmp_145_, 4
	add	x3, x3, x13
# was:	add	x3, x3, _tmp_145_
	sw	x10, 0(x11)
# was:	sw	_size_35_, 0(_arg_34_)
	addi	x13, x11, 4
# was:	addi	_addrg_128_, _arg_34_, 4
	mv	x15, x0
# was:	mv	_i_129_, x0
	mv	x14, x0
# was:	mv	_j_130_, x0
	addi	x16, x12, 4
# was:	addi	_elem_addrg_37_, _arr_36_, 4
l.loop_beg_131_:
	bge	x15, x10, l.loop_end_132_
# was:	bge	_i_129_, _size_35_, l.loop_end_132_
	lw	x12, 0(x16)
# was:	lw	_elem_38_, 0(_elem_addrg_37_)
	addi	x16, x16, 4
# was:	addi	_elem_addrg_37_, _elem_addrg_37_, 4
# 	mv	_minus_L_137_,_elem_38_
	li	x17, 5
# was:	li	_divide_R_142_, 5
	bne	x17, x0, l.safe_143_
# was:	bne	_divide_R_142_, x0, l.safe_143_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_143_:
	mv	x18, x12
# was:	mv	_divide_L_141_, _elem_38_
	div	x17, x18, x17
# was:	div	_times_L_139_, _divide_L_141_, _divide_R_142_
	li	x18, 5
# was:	li	_times_R_140_, 5
	mul	x17, x17, x18
# was:	mul	_minus_R_138_, _times_L_139_, _times_R_140_
	sub	x19, x12, x17
# was:	sub	_eq_L_135_, _minus_L_137_, _minus_R_138_
	li	x18, 0
# was:	li	_eq_R_136_, 0
	li	x17, 0
# was:	li	_fun_arg_res_134_, 0
	bne	x19, x18, l.false_144_
# was:	bne	_eq_L_135_, _eq_R_136_, l.false_144_
	li	x17, 1
# was:	li	_fun_arg_res_134_, 1
l.false_144_:
# 	mv	_cond_39_,_fun_arg_res_134_
	beq	x17, x0, l.cond_false_133_
# was:	beq	_cond_39_, x0, l.cond_false_133_
	sw	x12, 0(x13)
# was:	sw	_elem_38_, 0(_addrg_128_)
	addi	x13, x13, 4
# was:	addi	_addrg_128_, _addrg_128_, 4
	addi	x14, x14, 1
# was:	addi	_j_130_, _j_130_, 1
l.cond_false_133_:
	addi	x15, x15, 1
# was:	addi	_i_129_, _i_129_, 1
	j	l.loop_beg_131_
l.loop_end_132_:
	sw	x14, 0(x11)
# was:	sw	_j_130_, 0(_arg_34_)
	mv	x10, x11
# was:	mv	x10, _arg_34_
	jal	f.write_int_arr
# was:	jal	f.write_int_arr, x10
# 	mv	_mainres_16_,x10
# 	mv	x10,_mainres_16_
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