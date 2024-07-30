	.text	0x00400000
	la	x3, d.heap
	jal	f.main
	jal	p.stop
# User functions
# Function main
f.main:
	sw	x1, -4(x2)
	sw	x25, -36(x2)
	sw	x24, -32(x2)
	sw	x23, -28(x2)
	sw	x22, -24(x2)
	sw	x21, -20(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -36
	li	x12, 10
# was:	li	_size_3_, 10
	bge	x12, x0, l.safe_4_
# was:	bge	_size_3_, x0, l.safe_4_
	li	x10, 7
# was:	li	x10, 7
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_4_:
	mv	x11, x3
# was:	mv	_let_cphinp1_1_2_, x3
	slli	x10, x12, 2
# was:	slli	_tmp_9_, _size_3_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_9_, _tmp_9_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_9_
	sw	x12, 0(x11)
# was:	sw	_size_3_, 0(_let_cphinp1_1_2_)
	addi	x13, x11, 4
# was:	addi	_addr_5_, _let_cphinp1_1_2_, 4
	mv	x10, x0
# was:	mv	_i_6_, x0
l.loop_beg_7_:
	bge	x10, x12, l.loop_end_8_
# was:	bge	_i_6_, _size_3_, l.loop_end_8_
	sw	x10, 0(x13)
# was:	sw	_i_6_, 0(_addr_5_)
	addi	x13, x13, 4
# was:	addi	_addr_5_, _addr_5_, 4
	addi	x10, x10, 1
# was:	addi	_i_6_, _i_6_, 1
	j	l.loop_beg_7_
l.loop_end_8_:
# 	mv	_len_arr_20_,_let_cphinp1_1_2_
	lw	x13, 0(x11)
# was:	lw	_size_19_, 0(_len_arr_20_)
	bge	x13, x0, l.safe_21_
# was:	bge	_size_19_, x0, l.safe_21_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_21_:
	mv	x10, x3
# was:	mv	_arr_16_, x3
	slli	x12, x13, 2
# was:	slli	_tmp_26_, _size_19_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_26_, _tmp_26_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_26_
	sw	x13, 0(x10)
# was:	sw	_size_19_, 0(_arr_16_)
	addi	x14, x10, 4
# was:	addi	_addr_22_, _arr_16_, 4
	mv	x12, x0
# was:	mv	_i_23_, x0
l.loop_beg_24_:
	bge	x12, x13, l.loop_end_25_
# was:	bge	_i_23_, _size_19_, l.loop_end_25_
	sw	x12, 0(x14)
# was:	sw	_i_23_, 0(_addr_22_)
	addi	x14, x14, 4
# was:	addi	_addr_22_, _addr_22_, 4
	addi	x12, x12, 1
# was:	addi	_i_23_, _i_23_, 1
	j	l.loop_beg_24_
l.loop_end_25_:
	lw	x13, 0(x10)
# was:	lw	_size_15_, 0(_arr_16_)
	mv	x12, x3
# was:	mv	_arr_12_, x3
	slli	x14, x13, 2
# was:	slli	_tmp_55_, _size_15_, 2
	addi	x14, x14, 4
# was:	addi	_tmp_55_, _tmp_55_, 4
	add	x3, x3, x14
# was:	add	x3, x3, _tmp_55_
	sw	x13, 0(x12)
# was:	sw	_size_15_, 0(_arr_12_)
	addi	x14, x12, 4
# was:	addi	_addrg_27_, _arr_12_, 4
	mv	x15, x0
# was:	mv	_i_28_, x0
	addi	x16, x10, 4
# was:	addi	_elem_17_, _arr_16_, 4
l.loop_beg_29_:
	bge	x15, x13, l.loop_end_30_
# was:	bge	_i_28_, _size_15_, l.loop_end_30_
	lw	x19, 0(x16)
# was:	lw	_res_18_, 0(_elem_17_)
	addi	x16, x16, 4
# was:	addi	_elem_17_, _elem_17_, 4
	li	x10, 1
# was:	li	_divide_R_37_, 1
	bne	x10, x0, l.safe_38_
# was:	bne	_divide_R_37_, x0, l.safe_38_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_38_:
# 	mv	_divide_L_36_,_res_18_
	div	x17, x19, x10
# was:	div	_minus_L_34_, _divide_L_36_, _divide_R_37_
# 	mv	_len_arr_46_,_let_cphinp1_1_2_
	lw	x18, 0(x11)
# was:	lw	_divide_R_42_, 0(_len_arr_46_)
	bne	x18, x0, l.safe_47_
# was:	bne	_divide_R_42_, x0, l.safe_47_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_47_:
	li	x10, 1
# was:	li	_divide_R_44_, 1
	bne	x10, x0, l.safe_45_
# was:	bne	_divide_R_44_, x0, l.safe_45_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_45_:
# 	mv	_divide_L_43_,_res_18_
	div	x10, x19, x10
# was:	div	_divide_L_41_, _divide_L_43_, _divide_R_44_
	div	x10, x10, x18
# was:	div	_times_L_39_, _divide_L_41_, _divide_R_42_
# 	mv	_len_arr_48_,_let_cphinp1_1_2_
	lw	x18, 0(x11)
# was:	lw	_times_R_40_, 0(_len_arr_48_)
	mul	x10, x10, x18
# was:	mul	_minus_R_35_, _times_L_39_, _times_R_40_
	sub	x10, x17, x10
# was:	sub	_arr_ind_33_, _minus_L_34_, _minus_R_35_
	addi	x18, x11, 4
# was:	addi	_arr_data_49_, _let_cphinp1_1_2_, 4
	bge	x10, x0, l.nonneg_52_
# was:	bge	_arr_ind_33_, x0, l.nonneg_52_
l.error_51_:
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_52_:
	lw	x17, 0(x11)
# was:	lw	_size_50_, 0(_let_cphinp1_1_2_)
	bge	x10, x17, l.error_51_
# was:	bge	_arr_ind_33_, _size_50_, l.error_51_
	slli	x10, x10, 2
# was:	slli	_arr_ind_33_, _arr_ind_33_, 2
	add	x18, x18, x10
# was:	add	_arr_data_49_, _arr_data_49_, _arr_ind_33_
	lw	x10, 0(x18)
# was:	lw	_let_v_32_, 0(_arr_data_49_)
# 	mv	_times_L_53_,_let_v_32_
	mv	x17, x10
# was:	mv	_times_R_54_, _let_v_32_
	mul	x19, x10, x17
# was:	mul	_fun_arg_res_31_, _times_L_53_, _times_R_54_
# 	mv	_res_18_,_fun_arg_res_31_
	sw	x19, 0(x14)
# was:	sw	_res_18_, 0(_addrg_27_)
	addi	x14, x14, 4
# was:	addi	_addrg_27_, _addrg_27_, 4
	addi	x15, x15, 1
# was:	addi	_i_28_, _i_28_, 1
	j	l.loop_beg_29_
l.loop_end_30_:
	lw	x11, 0(x12)
# was:	lw	_size_11_, 0(_arr_12_)
	mv	x10, x3
# was:	mv	_let_array_cph1_10_, x3
	slli	x13, x11, 2
# was:	slli	_tmp_66_, _size_11_, 2
	addi	x13, x13, 4
# was:	addi	_tmp_66_, _tmp_66_, 4
	add	x3, x3, x13
# was:	add	x3, x3, _tmp_66_
	sw	x11, 0(x10)
# was:	sw	_size_11_, 0(_let_array_cph1_10_)
	addi	x14, x10, 4
# was:	addi	_addrg_56_, _let_array_cph1_10_, 4
	mv	x13, x0
# was:	mv	_i_57_, x0
	addi	x12, x12, 4
# was:	addi	_elem_13_, _arr_12_, 4
l.loop_beg_58_:
	bge	x13, x11, l.loop_end_59_
# was:	bge	_i_57_, _size_11_, l.loop_end_59_
	lw	x15, 0(x12)
# was:	lw	_res_14_, 0(_elem_13_)
	addi	x12, x12, 4
# was:	addi	_elem_13_, _elem_13_, 4
# 	mv	_minus_L_61_,_res_14_
	li	x16, 2
# was:	li	_divide_R_64_, 2
	bne	x16, x0, l.safe_65_
# was:	bne	_divide_R_64_, x0, l.safe_65_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_65_:
	mv	x17, x15
# was:	mv	_divide_L_63_, _res_14_
	div	x16, x17, x16
# was:	div	_minus_R_62_, _divide_L_63_, _divide_R_64_
	sub	x15, x15, x16
# was:	sub	_fun_arg_res_60_, _minus_L_61_, _minus_R_62_
# 	mv	_res_14_,_fun_arg_res_60_
	sw	x15, 0(x14)
# was:	sw	_res_14_, 0(_addrg_56_)
	addi	x14, x14, 4
# was:	addi	_addrg_56_, _addrg_56_, 4
	addi	x13, x13, 1
# was:	addi	_i_57_, _i_57_, 1
	j	l.loop_beg_58_
l.loop_end_59_:
# 	mv	_arr_69_,_let_array_cph1_10_
	lw	x20, 0(x10)
# was:	lw	_size_68_, 0(_arr_69_)
	mv	x11, x3
# was:	mv	_let_output1_67_, x3
	slli	x12, x20, 2
# was:	slli	_tmp_78_, _size_68_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_78_, _tmp_78_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_78_
	sw	x20, 0(x11)
# was:	sw	_size_68_, 0(_let_output1_67_)
	addi	x19, x11, 4
# was:	addi	_addrg_72_, _let_output1_67_, 4
	mv	x18, x0
# was:	mv	_i_73_, x0
	addi	x21, x10, 4
# was:	addi	_elem_70_, _arr_69_, 4
l.loop_beg_74_:
	bge	x18, x20, l.loop_end_75_
# was:	bge	_i_73_, _size_68_, l.loop_end_75_
	lw	x22, 0(x21)
# was:	lw	_res_71_, 0(_elem_70_)
	addi	x21, x21, 4
# was:	addi	_elem_70_, _elem_70_, 4
# 	mv	_tmp_77_,_res_71_
# 	mv	_fun_arg_res_76_,_tmp_77_
	mv	x10, x22
# was:	mv	x10, _fun_arg_res_76_
	jal	p.putint
# was:	jal	p.putint, x10
# 	mv	_res_71_,_fun_arg_res_76_
	sw	x22, 0(x19)
# was:	sw	_res_71_, 0(_addrg_72_)
	addi	x19, x19, 4
# was:	addi	_addrg_72_, _addrg_72_, 4
	addi	x18, x18, 1
# was:	addi	_i_73_, _i_73_, 1
	j	l.loop_beg_74_
l.loop_end_75_:
	li	x10, 10
# was:	li	_tmp_80_, 10
# 	mv	_let_newline1_79_,_tmp_80_
# 	mv	x10,_let_newline1_79_
	jal	p.putchar
# was:	jal	p.putchar, x10
	li	x12, 10
# was:	li	_size_86_, 10
	bge	x12, x0, l.safe_87_
# was:	bge	_size_86_, x0, l.safe_87_
	li	x10, 12
# was:	li	x10, 12
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_87_:
	mv	x10, x3
# was:	mv	_arr_83_, x3
	slli	x11, x12, 2
# was:	slli	_tmp_92_, _size_86_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_92_, _tmp_92_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_92_
	sw	x12, 0(x10)
# was:	sw	_size_86_, 0(_arr_83_)
	addi	x13, x10, 4
# was:	addi	_addr_88_, _arr_83_, 4
	mv	x11, x0
# was:	mv	_i_89_, x0
l.loop_beg_90_:
	bge	x11, x12, l.loop_end_91_
# was:	bge	_i_89_, _size_86_, l.loop_end_91_
	sw	x11, 0(x13)
# was:	sw	_i_89_, 0(_addr_88_)
	addi	x13, x13, 4
# was:	addi	_addr_88_, _addr_88_, 4
	addi	x11, x11, 1
# was:	addi	_i_89_, _i_89_, 1
	j	l.loop_beg_90_
l.loop_end_91_:
	lw	x14, 0(x10)
# was:	lw	_size_82_, 0(_arr_83_)
	mv	x15, x3
# was:	mv	_let_cphinp2_1_81_, x3
	slli	x11, x14, 2
# was:	slli	_tmp_100_, _size_82_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_100_, _tmp_100_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_100_
	sw	x14, 0(x15)
# was:	sw	_size_82_, 0(_let_cphinp2_1_81_)
	addi	x16, x15, 4
# was:	addi	_addrg_93_, _let_cphinp2_1_81_, 4
	mv	x13, x0
# was:	mv	_i_94_, x0
	addi	x12, x10, 4
# was:	addi	_elem_84_, _arr_83_, 4
l.loop_beg_95_:
	bge	x13, x14, l.loop_end_96_
# was:	bge	_i_94_, _size_82_, l.loop_end_96_
	lw	x10, 0(x12)
# was:	lw	_res_85_, 0(_elem_84_)
	addi	x12, x12, 4
# was:	addi	_elem_84_, _elem_84_, 4
	mv	x11, x10
# was:	mv	_times_L_98_, _res_85_
# 	mv	_times_R_99_,_res_85_
	mul	x10, x11, x10
# was:	mul	_fun_arg_res_97_, _times_L_98_, _times_R_99_
# 	mv	_res_85_,_fun_arg_res_97_
	sw	x10, 0(x16)
# was:	sw	_res_85_, 0(_addrg_93_)
	addi	x16, x16, 4
# was:	addi	_addrg_93_, _addrg_93_, 4
	addi	x13, x13, 1
# was:	addi	_i_94_, _i_94_, 1
	j	l.loop_beg_95_
l.loop_end_96_:
	li	x10, 4
# was:	li	_size_102_, 4
	bge	x10, x0, l.safe_103_
# was:	bge	_size_102_, x0, l.safe_103_
	li	x10, 13
# was:	li	x10, 13
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_103_:
	mv	x16, x3
# was:	mv	_let_cphinp2_2_101_, x3
	slli	x11, x10, 2
# was:	slli	_tmp_108_, _size_102_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_108_, _tmp_108_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_108_
	sw	x10, 0(x16)
# was:	sw	_size_102_, 0(_let_cphinp2_2_101_)
	addi	x12, x16, 4
# was:	addi	_addr_104_, _let_cphinp2_2_101_, 4
	mv	x11, x0
# was:	mv	_i_105_, x0
l.loop_beg_106_:
	bge	x11, x10, l.loop_end_107_
# was:	bge	_i_105_, _size_102_, l.loop_end_107_
	sw	x11, 0(x12)
# was:	sw	_i_105_, 0(_addr_104_)
	addi	x12, x12, 4
# was:	addi	_addr_104_, _addr_104_, 4
	addi	x11, x11, 1
# was:	addi	_i_105_, _i_105_, 1
	j	l.loop_beg_106_
l.loop_end_107_:
	li	x12, 2
# was:	li	_size_114_, 2
	bge	x12, x0, l.safe_115_
# was:	bge	_size_114_, x0, l.safe_115_
	li	x10, 14
# was:	li	x10, 14
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_115_:
	mv	x10, x3
# was:	mv	_arr_111_, x3
	slli	x11, x12, 2
# was:	slli	_tmp_120_, _size_114_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_120_, _tmp_120_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_120_
	sw	x12, 0(x10)
# was:	sw	_size_114_, 0(_arr_111_)
	addi	x11, x10, 4
# was:	addi	_addr_116_, _arr_111_, 4
	mv	x13, x0
# was:	mv	_i_117_, x0
l.loop_beg_118_:
	bge	x13, x12, l.loop_end_119_
# was:	bge	_i_117_, _size_114_, l.loop_end_119_
	sw	x13, 0(x11)
# was:	sw	_i_117_, 0(_addr_116_)
	addi	x11, x11, 4
# was:	addi	_addr_116_, _addr_116_, 4
	addi	x13, x13, 1
# was:	addi	_i_117_, _i_117_, 1
	j	l.loop_beg_118_
l.loop_end_119_:
	lw	x11, 0(x10)
# was:	lw	_size_110_, 0(_arr_111_)
	mv	x17, x3
# was:	mv	_let_cphinp2_3_109_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_130_, _size_110_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_130_, _tmp_130_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_130_
	sw	x11, 0(x17)
# was:	sw	_size_110_, 0(_let_cphinp2_3_109_)
	addi	x12, x17, 4
# was:	addi	_addrg_121_, _let_cphinp2_3_109_, 4
	mv	x13, x0
# was:	mv	_i_122_, x0
	addi	x10, x10, 4
# was:	addi	_elem_112_, _arr_111_, 4
l.loop_beg_123_:
	bge	x13, x11, l.loop_end_124_
# was:	bge	_i_122_, _size_110_, l.loop_end_124_
	lw	x18, 0(x10)
# was:	lw	_res_113_, 0(_elem_112_)
	addi	x10, x10, 4
# was:	addi	_elem_112_, _elem_112_, 4
# 	mv	_times_L_128_,_res_113_
	mv	x14, x18
# was:	mv	_times_R_129_, _res_113_
	mul	x14, x18, x14
# was:	mul	_times_L_126_, _times_L_128_, _times_R_129_
# 	mv	_times_R_127_,_res_113_
	mul	x18, x14, x18
# was:	mul	_fun_arg_res_125_, _times_L_126_, _times_R_127_
# 	mv	_res_113_,_fun_arg_res_125_
	sw	x18, 0(x12)
# was:	sw	_res_113_, 0(_addrg_121_)
	addi	x12, x12, 4
# was:	addi	_addrg_121_, _addrg_121_, 4
	addi	x13, x13, 1
# was:	addi	_i_122_, _i_122_, 1
	j	l.loop_beg_123_
l.loop_end_124_:
# 	mv	_len_arr_143_,_let_cphinp2_1_81_
	lw	x10, 0(x15)
# was:	lw	_times_L_141_, 0(_len_arr_143_)
# 	mv	_len_arr_146_,_let_cphinp2_2_101_
	lw	x11, 0(x16)
# was:	lw	_times_L_144_, 0(_len_arr_146_)
# 	mv	_len_arr_147_,_let_cphinp2_3_109_
	lw	x12, 0(x17)
# was:	lw	_times_R_145_, 0(_len_arr_147_)
	mul	x11, x11, x12
# was:	mul	_times_R_142_, _times_L_144_, _times_R_145_
	mul	x10, x10, x11
# was:	mul	_size_140_, _times_L_141_, _times_R_142_
	bge	x10, x0, l.safe_148_
# was:	bge	_size_140_, x0, l.safe_148_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_148_:
	mv	x14, x3
# was:	mv	_arr_137_, x3
	slli	x11, x10, 2
# was:	slli	_tmp_153_, _size_140_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_153_, _tmp_153_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_153_
	sw	x10, 0(x14)
# was:	sw	_size_140_, 0(_arr_137_)
	addi	x11, x14, 4
# was:	addi	_addr_149_, _arr_137_, 4
	mv	x12, x0
# was:	mv	_i_150_, x0
l.loop_beg_151_:
	bge	x12, x10, l.loop_end_152_
# was:	bge	_i_150_, _size_140_, l.loop_end_152_
	sw	x12, 0(x11)
# was:	sw	_i_150_, 0(_addr_149_)
	addi	x11, x11, 4
# was:	addi	_addr_149_, _addr_149_, 4
	addi	x12, x12, 1
# was:	addi	_i_150_, _i_150_, 1
	j	l.loop_beg_151_
l.loop_end_152_:
	lw	x11, 0(x14)
# was:	lw	_size_136_, 0(_arr_137_)
	mv	x10, x3
# was:	mv	_arr_133_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_244_, _size_136_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_244_, _tmp_244_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_244_
	sw	x11, 0(x10)
# was:	sw	_size_136_, 0(_arr_133_)
	addi	x13, x10, 4
# was:	addi	_addrg_154_, _arr_133_, 4
	mv	x12, x0
# was:	mv	_i_155_, x0
	addi	x14, x14, 4
# was:	addi	_elem_138_, _arr_137_, 4
l.loop_beg_156_:
	bge	x12, x11, l.loop_end_157_
# was:	bge	_i_155_, _size_136_, l.loop_end_157_
	lw	x23, 0(x14)
# was:	lw	_res_139_, 0(_elem_138_)
	addi	x14, x14, 4
# was:	addi	_elem_138_, _elem_138_, 4
# 	mv	_len_arr_167_,_let_cphinp2_2_101_
	lw	x19, 0(x16)
# was:	lw	_times_L_165_, 0(_len_arr_167_)
# 	mv	_len_arr_168_,_let_cphinp2_3_109_
	lw	x18, 0(x17)
# was:	lw	_times_R_166_, 0(_len_arr_168_)
	mul	x18, x19, x18
# was:	mul	_divide_R_164_, _times_L_165_, _times_R_166_
	bne	x18, x0, l.safe_169_
# was:	bne	_divide_R_164_, x0, l.safe_169_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_169_:
# 	mv	_divide_L_163_,_res_139_
	div	x19, x23, x18
# was:	div	_minus_L_161_, _divide_L_163_, _divide_R_164_
# 	mv	_len_arr_181_,_let_cphinp2_1_81_
	lw	x20, 0(x15)
# was:	lw	_divide_R_173_, 0(_len_arr_181_)
	bne	x20, x0, l.safe_182_
# was:	bne	_divide_R_173_, x0, l.safe_182_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_182_:
# 	mv	_len_arr_178_,_let_cphinp2_2_101_
	lw	x21, 0(x16)
# was:	lw	_times_L_176_, 0(_len_arr_178_)
# 	mv	_len_arr_179_,_let_cphinp2_3_109_
	lw	x18, 0(x17)
# was:	lw	_times_R_177_, 0(_len_arr_179_)
	mul	x18, x21, x18
# was:	mul	_divide_R_175_, _times_L_176_, _times_R_177_
	bne	x18, x0, l.safe_180_
# was:	bne	_divide_R_175_, x0, l.safe_180_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_180_:
# 	mv	_divide_L_174_,_res_139_
	div	x18, x23, x18
# was:	div	_divide_L_172_, _divide_L_174_, _divide_R_175_
	div	x18, x18, x20
# was:	div	_times_L_170_, _divide_L_172_, _divide_R_173_
# 	mv	_len_arr_183_,_let_cphinp2_1_81_
	lw	x20, 0(x15)
# was:	lw	_times_R_171_, 0(_len_arr_183_)
	mul	x18, x18, x20
# was:	mul	_minus_R_162_, _times_L_170_, _times_R_171_
	sub	x18, x19, x18
# was:	sub	_arr_ind_160_, _minus_L_161_, _minus_R_162_
	addi	x19, x15, 4
# was:	addi	_arr_data_184_, _let_cphinp2_1_81_, 4
	bge	x18, x0, l.nonneg_187_
# was:	bge	_arr_ind_160_, x0, l.nonneg_187_
l.error_186_:
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_187_:
	lw	x20, 0(x15)
# was:	lw	_size_185_, 0(_let_cphinp2_1_81_)
	bge	x18, x20, l.error_186_
# was:	bge	_arr_ind_160_, _size_185_, l.error_186_
	slli	x18, x18, 2
# was:	slli	_arr_ind_160_, _arr_ind_160_, 2
	add	x19, x19, x18
# was:	add	_arr_data_184_, _arr_data_184_, _arr_ind_160_
	lw	x18, 0(x19)
# was:	lw	_let_a_159_, 0(_arr_data_184_)
# 	mv	_len_arr_194_,_let_cphinp2_3_109_
	lw	x19, 0(x17)
# was:	lw	_divide_R_193_, 0(_len_arr_194_)
	bne	x19, x0, l.safe_195_
# was:	bne	_divide_R_193_, x0, l.safe_195_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_195_:
# 	mv	_divide_L_192_,_res_139_
	div	x19, x23, x19
# was:	div	_minus_L_190_, _divide_L_192_, _divide_R_193_
# 	mv	_len_arr_204_,_let_cphinp2_2_101_
	lw	x21, 0(x16)
# was:	lw	_divide_R_199_, 0(_len_arr_204_)
	bne	x21, x0, l.safe_205_
# was:	bne	_divide_R_199_, x0, l.safe_205_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_205_:
# 	mv	_len_arr_202_,_let_cphinp2_3_109_
	lw	x20, 0(x17)
# was:	lw	_divide_R_201_, 0(_len_arr_202_)
	bne	x20, x0, l.safe_203_
# was:	bne	_divide_R_201_, x0, l.safe_203_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_203_:
# 	mv	_divide_L_200_,_res_139_
	div	x20, x23, x20
# was:	div	_divide_L_198_, _divide_L_200_, _divide_R_201_
	div	x21, x20, x21
# was:	div	_times_L_196_, _divide_L_198_, _divide_R_199_
# 	mv	_len_arr_206_,_let_cphinp2_2_101_
	lw	x20, 0(x16)
# was:	lw	_times_R_197_, 0(_len_arr_206_)
	mul	x20, x21, x20
# was:	mul	_minus_R_191_, _times_L_196_, _times_R_197_
	sub	x21, x19, x20
# was:	sub	_arr_ind_189_, _minus_L_190_, _minus_R_191_
	addi	x20, x16, 4
# was:	addi	_arr_data_207_, _let_cphinp2_2_101_, 4
	bge	x21, x0, l.nonneg_210_
# was:	bge	_arr_ind_189_, x0, l.nonneg_210_
l.error_209_:
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_210_:
	lw	x19, 0(x16)
# was:	lw	_size_208_, 0(_let_cphinp2_2_101_)
	bge	x21, x19, l.error_209_
# was:	bge	_arr_ind_189_, _size_208_, l.error_209_
	slli	x21, x21, 2
# was:	slli	_arr_ind_189_, _arr_ind_189_, 2
	add	x20, x20, x21
# was:	add	_arr_data_207_, _arr_data_207_, _arr_ind_189_
	lw	x19, 0(x20)
# was:	lw	_let_b_188_, 0(_arr_data_207_)
	li	x20, 1
# was:	li	_divide_R_216_, 1
	bne	x20, x0, l.safe_217_
# was:	bne	_divide_R_216_, x0, l.safe_217_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_217_:
# 	mv	_divide_L_215_,_res_139_
	div	x20, x23, x20
# was:	div	_minus_L_213_, _divide_L_215_, _divide_R_216_
# 	mv	_len_arr_225_,_let_cphinp2_3_109_
	lw	x22, 0(x17)
# was:	lw	_divide_R_221_, 0(_len_arr_225_)
	bne	x22, x0, l.safe_226_
# was:	bne	_divide_R_221_, x0, l.safe_226_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_226_:
	li	x21, 1
# was:	li	_divide_R_223_, 1
	bne	x21, x0, l.safe_224_
# was:	bne	_divide_R_223_, x0, l.safe_224_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_224_:
# 	mv	_divide_L_222_,_res_139_
	div	x21, x23, x21
# was:	div	_divide_L_220_, _divide_L_222_, _divide_R_223_
	div	x22, x21, x22
# was:	div	_times_L_218_, _divide_L_220_, _divide_R_221_
# 	mv	_len_arr_227_,_let_cphinp2_3_109_
	lw	x21, 0(x17)
# was:	lw	_times_R_219_, 0(_len_arr_227_)
	mul	x21, x22, x21
# was:	mul	_minus_R_214_, _times_L_218_, _times_R_219_
	sub	x22, x20, x21
# was:	sub	_arr_ind_212_, _minus_L_213_, _minus_R_214_
	addi	x21, x17, 4
# was:	addi	_arr_data_228_, _let_cphinp2_3_109_, 4
	bge	x22, x0, l.nonneg_231_
# was:	bge	_arr_ind_212_, x0, l.nonneg_231_
l.error_230_:
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_231_:
	lw	x20, 0(x17)
# was:	lw	_size_229_, 0(_let_cphinp2_3_109_)
	bge	x22, x20, l.error_230_
# was:	bge	_arr_ind_212_, _size_229_, l.error_230_
	slli	x22, x22, 2
# was:	slli	_arr_ind_212_, _arr_ind_212_, 2
	add	x21, x21, x22
# was:	add	_arr_data_228_, _arr_data_228_, _arr_ind_212_
	lw	x20, 0(x21)
# was:	lw	_let_c_211_, 0(_arr_data_228_)
	mv	x21, x18
# was:	mv	_times_L_236_, _let_a_159_
# 	mv	_times_R_237_,_let_a_159_
	mul	x21, x21, x18
# was:	mul	_plus_L_234_, _times_L_236_, _times_R_237_
# 	mv	_times_L_238_,_let_b_188_
# 	mv	_times_R_239_,_let_a_159_
	mul	x22, x19, x18
# was:	mul	_plus_R_235_, _times_L_238_, _times_R_239_
	add	x21, x21, x22
# was:	add	_minus_L_232_, _plus_L_234_, _plus_R_235_
# 	mv	_times_L_242_,_let_a_159_
# 	mv	_times_R_243_,_let_b_188_
	mul	x18, x18, x19
# was:	mul	_times_L_240_, _times_L_242_, _times_R_243_
# 	mv	_times_R_241_,_let_c_211_
	mul	x18, x18, x20
# was:	mul	_minus_R_233_, _times_L_240_, _times_R_241_
	sub	x23, x21, x18
# was:	sub	_fun_arg_res_158_, _minus_L_232_, _minus_R_233_
# 	mv	_res_139_,_fun_arg_res_158_
	sw	x23, 0(x13)
# was:	sw	_res_139_, 0(_addrg_154_)
	addi	x13, x13, 4
# was:	addi	_addrg_154_, _addrg_154_, 4
	addi	x12, x12, 1
# was:	addi	_i_155_, _i_155_, 1
	j	l.loop_beg_156_
l.loop_end_157_:
	lw	x11, 0(x10)
# was:	lw	_size_132_, 0(_arr_133_)
	mv	x12, x3
# was:	mv	_let_array_cph2_131_, x3
	slli	x13, x11, 2
# was:	slli	_tmp_252_, _size_132_, 2
	addi	x13, x13, 4
# was:	addi	_tmp_252_, _tmp_252_, 4
	add	x3, x3, x13
# was:	add	x3, x3, _tmp_252_
	sw	x11, 0(x12)
# was:	sw	_size_132_, 0(_let_array_cph2_131_)
	addi	x14, x12, 4
# was:	addi	_addrg_245_, _let_array_cph2_131_, 4
	mv	x13, x0
# was:	mv	_i_246_, x0
	addi	x15, x10, 4
# was:	addi	_elem_134_, _arr_133_, 4
l.loop_beg_247_:
	bge	x13, x11, l.loop_end_248_
# was:	bge	_i_246_, _size_132_, l.loop_end_248_
	lw	x10, 0(x15)
# was:	lw	_res_135_, 0(_elem_134_)
	addi	x15, x15, 4
# was:	addi	_elem_134_, _elem_134_, 4
# 	mv	_times_L_250_,_res_135_
	li	x16, 2
# was:	li	_times_R_251_, 2
	mul	x10, x10, x16
# was:	mul	_fun_arg_res_249_, _times_L_250_, _times_R_251_
# 	mv	_res_135_,_fun_arg_res_249_
	sw	x10, 0(x14)
# was:	sw	_res_135_, 0(_addrg_245_)
	addi	x14, x14, 4
# was:	addi	_addrg_245_, _addrg_245_, 4
	addi	x13, x13, 1
# was:	addi	_i_246_, _i_246_, 1
	j	l.loop_beg_247_
l.loop_end_248_:
# 	mv	_arr_255_,_let_array_cph2_131_
	lw	x22, 0(x12)
# was:	lw	_size_254_, 0(_arr_255_)
	mv	x10, x3
# was:	mv	_let_output2_253_, x3
	slli	x11, x22, 2
# was:	slli	_tmp_264_, _size_254_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_264_, _tmp_264_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_264_
	sw	x22, 0(x10)
# was:	sw	_size_254_, 0(_let_output2_253_)
	addi	x20, x10, 4
# was:	addi	_addrg_258_, _let_output2_253_, 4
	mv	x21, x0
# was:	mv	_i_259_, x0
	addi	x19, x12, 4
# was:	addi	_elem_256_, _arr_255_, 4
l.loop_beg_260_:
	bge	x21, x22, l.loop_end_261_
# was:	bge	_i_259_, _size_254_, l.loop_end_261_
	lw	x18, 0(x19)
# was:	lw	_res_257_, 0(_elem_256_)
	addi	x19, x19, 4
# was:	addi	_elem_256_, _elem_256_, 4
# 	mv	_tmp_263_,_res_257_
# 	mv	_fun_arg_res_262_,_tmp_263_
	mv	x10, x18
# was:	mv	x10, _fun_arg_res_262_
	jal	p.putint
# was:	jal	p.putint, x10
# 	mv	_res_257_,_fun_arg_res_262_
	sw	x18, 0(x20)
# was:	sw	_res_257_, 0(_addrg_258_)
	addi	x20, x20, 4
# was:	addi	_addrg_258_, _addrg_258_, 4
	addi	x21, x21, 1
# was:	addi	_i_259_, _i_259_, 1
	j	l.loop_beg_260_
l.loop_end_261_:
	li	x10, 10
# was:	li	_tmp_266_, 10
# 	mv	_let_newline2_265_,_tmp_266_
# 	mv	x10,_let_newline2_265_
	jal	p.putchar
# was:	jal	p.putchar, x10
	li	x11, 26
# was:	li	_size_272_, 26
	bge	x11, x0, l.safe_273_
# was:	bge	_size_272_, x0, l.safe_273_
	li	x10, 19
# was:	li	x10, 19
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_273_:
	mv	x10, x3
# was:	mv	_arr_269_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_278_, _size_272_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_278_, _tmp_278_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_278_
	sw	x11, 0(x10)
# was:	sw	_size_272_, 0(_arr_269_)
	addi	x12, x10, 4
# was:	addi	_addr_274_, _arr_269_, 4
	mv	x13, x0
# was:	mv	_i_275_, x0
l.loop_beg_276_:
	bge	x13, x11, l.loop_end_277_
# was:	bge	_i_275_, _size_272_, l.loop_end_277_
	sw	x13, 0(x12)
# was:	sw	_i_275_, 0(_addr_274_)
	addi	x12, x12, 4
# was:	addi	_addr_274_, _addr_274_, 4
	addi	x13, x13, 1
# was:	addi	_i_275_, _i_275_, 1
	j	l.loop_beg_276_
l.loop_end_277_:
	lw	x18, 0(x10)
# was:	lw	_size_268_, 0(_arr_269_)
	mv	x19, x3
# was:	mv	_let_dif_type_cphinp1_267_, x3
	addi	x11, x18, 3
# was:	addi	_tmp_287_, _size_268_, 3
	andi	x11, x11, -4
# was:	andi	_tmp_287_, _tmp_287_, -4
	addi	x11, x11, 4
# was:	addi	_tmp_287_, _tmp_287_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_287_
	sw	x18, 0(x19)
# was:	sw	_size_268_, 0(_let_dif_type_cphinp1_267_)
	addi	x20, x19, 4
# was:	addi	_addrg_279_, _let_dif_type_cphinp1_267_, 4
	mv	x21, x0
# was:	mv	_i_280_, x0
	addi	x22, x10, 4
# was:	addi	_elem_270_, _arr_269_, 4
l.loop_beg_281_:
	bge	x21, x18, l.loop_end_282_
# was:	bge	_i_280_, _size_268_, l.loop_end_282_
	lw	x11, 0(x22)
# was:	lw	_res_271_, 0(_elem_270_)
	addi	x22, x22, 4
# was:	addi	_elem_270_, _elem_270_, 4
# 	mv	_plus_L_285_,_res_271_
	li	x10, 65
# was:	li	_plus_R_286_, 65
	add	x10, x11, x10
# was:	add	_arg_284_, _plus_L_285_, _plus_R_286_
# 	mv	x10,_arg_284_
	jal	f.chr
# was:	jal	f.chr, x10
# 	mv	_fun_arg_res_283_,x10
	mv	x11, x10
# was:	mv	_res_271_, _fun_arg_res_283_
	sb	x11, 0(x20)
# was:	sb	_res_271_, 0(_addrg_279_)
	addi	x20, x20, 1
# was:	addi	_addrg_279_, _addrg_279_, 1
	addi	x21, x21, 1
# was:	addi	_i_280_, _i_280_, 1
	j	l.loop_beg_281_
l.loop_end_282_:
	li	x11, 2
# was:	li	_size_293_, 2
	bge	x11, x0, l.safe_294_
# was:	bge	_size_293_, x0, l.safe_294_
	li	x10, 20
# was:	li	x10, 20
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_294_:
	mv	x10, x3
# was:	mv	_arr_290_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_299_, _size_293_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_299_, _tmp_299_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_299_
	sw	x11, 0(x10)
# was:	sw	_size_293_, 0(_arr_290_)
	addi	x12, x10, 4
# was:	addi	_addr_295_, _arr_290_, 4
	mv	x13, x0
# was:	mv	_i_296_, x0
l.loop_beg_297_:
	bge	x13, x11, l.loop_end_298_
# was:	bge	_i_296_, _size_293_, l.loop_end_298_
	sw	x13, 0(x12)
# was:	sw	_i_296_, 0(_addr_295_)
	addi	x12, x12, 4
# was:	addi	_addr_295_, _addr_295_, 4
	addi	x13, x13, 1
# was:	addi	_i_296_, _i_296_, 1
	j	l.loop_beg_297_
l.loop_end_298_:
	lw	x12, 0(x10)
# was:	lw	_size_289_, 0(_arr_290_)
	mv	x25, x3
# was:	mv	_let_dif_type_cphinp2_288_, x3
	slli	x11, x12, 2
# was:	slli	_tmp_307_, _size_289_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_307_, _tmp_307_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_307_
	sw	x12, 0(x25)
# was:	sw	_size_289_, 0(_let_dif_type_cphinp2_288_)
	addi	x11, x25, 4
# was:	addi	_addrg_300_, _let_dif_type_cphinp2_288_, 4
	mv	x13, x0
# was:	mv	_i_301_, x0
	addi	x10, x10, 4
# was:	addi	_elem_291_, _arr_290_, 4
l.loop_beg_302_:
	bge	x13, x12, l.loop_end_303_
# was:	bge	_i_301_, _size_289_, l.loop_end_303_
	lw	x14, 0(x10)
# was:	lw	_res_292_, 0(_elem_291_)
	addi	x10, x10, 4
# was:	addi	_elem_291_, _elem_291_, 4
# 	mv	_times_L_305_,_res_292_
	li	x15, 32
# was:	li	_times_R_306_, 32
	mul	x14, x14, x15
# was:	mul	_fun_arg_res_304_, _times_L_305_, _times_R_306_
# 	mv	_res_292_,_fun_arg_res_304_
	sw	x14, 0(x11)
# was:	sw	_res_292_, 0(_addrg_300_)
	addi	x11, x11, 4
# was:	addi	_addrg_300_, _addrg_300_, 4
	addi	x13, x13, 1
# was:	addi	_i_301_, _i_301_, 1
	j	l.loop_beg_302_
l.loop_end_303_:
# 	mv	_len_arr_320_,_let_dif_type_cphinp1_267_
	lw	x11, 0(x19)
# was:	lw	_times_L_318_, 0(_len_arr_320_)
# 	mv	_len_arr_321_,_let_dif_type_cphinp2_288_
	lw	x10, 0(x25)
# was:	lw	_times_R_319_, 0(_len_arr_321_)
	mul	x12, x11, x10
# was:	mul	_size_317_, _times_L_318_, _times_R_319_
	bge	x12, x0, l.safe_322_
# was:	bge	_size_317_, x0, l.safe_322_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_322_:
	mv	x10, x3
# was:	mv	_arr_314_, x3
	slli	x11, x12, 2
# was:	slli	_tmp_327_, _size_317_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_327_, _tmp_327_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_327_
	sw	x12, 0(x10)
# was:	sw	_size_317_, 0(_arr_314_)
	addi	x13, x10, 4
# was:	addi	_addr_323_, _arr_314_, 4
	mv	x11, x0
# was:	mv	_i_324_, x0
l.loop_beg_325_:
	bge	x11, x12, l.loop_end_326_
# was:	bge	_i_324_, _size_317_, l.loop_end_326_
	sw	x11, 0(x13)
# was:	sw	_i_324_, 0(_addr_323_)
	addi	x13, x13, 4
# was:	addi	_addr_323_, _addr_323_, 4
	addi	x11, x11, 1
# was:	addi	_i_324_, _i_324_, 1
	j	l.loop_beg_325_
l.loop_end_326_:
	lw	x21, 0(x10)
# was:	lw	_size_313_, 0(_arr_314_)
	mv	x18, x3
# was:	mv	_arr_310_, x3
	slli	x11, x21, 2
# was:	slli	_tmp_380_, _size_313_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_380_, _tmp_380_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_380_
	sw	x21, 0(x18)
# was:	sw	_size_313_, 0(_arr_310_)
	addi	x23, x18, 4
# was:	addi	_addrg_328_, _arr_310_, 4
	mv	x22, x0
# was:	mv	_i_329_, x0
	addi	x24, x10, 4
# was:	addi	_elem_315_, _arr_314_, 4
l.loop_beg_330_:
	bge	x22, x21, l.loop_end_331_
# was:	bge	_i_329_, _size_313_, l.loop_end_331_
	lw	x14, 0(x24)
# was:	lw	_res_316_, 0(_elem_315_)
	addi	x24, x24, 4
# was:	addi	_elem_315_, _elem_315_, 4
# 	mv	_len_arr_339_,_let_dif_type_cphinp2_288_
	lw	x10, 0(x25)
# was:	lw	_divide_R_338_, 0(_len_arr_339_)
	bne	x10, x0, l.safe_340_
# was:	bne	_divide_R_338_, x0, l.safe_340_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_340_:
# 	mv	_divide_L_337_,_res_316_
	div	x12, x14, x10
# was:	div	_minus_L_335_, _divide_L_337_, _divide_R_338_
# 	mv	_len_arr_349_,_let_dif_type_cphinp1_267_
	lw	x11, 0(x19)
# was:	lw	_divide_R_344_, 0(_len_arr_349_)
	bne	x11, x0, l.safe_350_
# was:	bne	_divide_R_344_, x0, l.safe_350_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_350_:
# 	mv	_len_arr_347_,_let_dif_type_cphinp2_288_
	lw	x10, 0(x25)
# was:	lw	_divide_R_346_, 0(_len_arr_347_)
	bne	x10, x0, l.safe_348_
# was:	bne	_divide_R_346_, x0, l.safe_348_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_348_:
# 	mv	_divide_L_345_,_res_316_
	div	x10, x14, x10
# was:	div	_divide_L_343_, _divide_L_345_, _divide_R_346_
	div	x11, x10, x11
# was:	div	_times_L_341_, _divide_L_343_, _divide_R_344_
# 	mv	_len_arr_351_,_let_dif_type_cphinp1_267_
	lw	x10, 0(x19)
# was:	lw	_times_R_342_, 0(_len_arr_351_)
	mul	x10, x11, x10
# was:	mul	_minus_R_336_, _times_L_341_, _times_R_342_
	sub	x11, x12, x10
# was:	sub	_arr_ind_334_, _minus_L_335_, _minus_R_336_
	addi	x10, x19, 4
# was:	addi	_arr_data_352_, _let_dif_type_cphinp1_267_, 4
	bge	x11, x0, l.nonneg_355_
# was:	bge	_arr_ind_334_, x0, l.nonneg_355_
l.error_354_:
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_355_:
	lw	x12, 0(x19)
# was:	lw	_size_353_, 0(_let_dif_type_cphinp1_267_)
	bge	x11, x12, l.error_354_
# was:	bge	_arr_ind_334_, _size_353_, l.error_354_
	add	x10, x10, x11
# was:	add	_arr_data_352_, _arr_data_352_, _arr_ind_334_
	lbu	x10, 0(x10)
# was:	lbu	_let_base_letter_333_, 0(_arr_data_352_)
	li	x11, 1
# was:	li	_divide_R_361_, 1
	bne	x11, x0, l.safe_362_
# was:	bne	_divide_R_361_, x0, l.safe_362_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_362_:
# 	mv	_divide_L_360_,_res_316_
	div	x13, x14, x11
# was:	div	_minus_L_358_, _divide_L_360_, _divide_R_361_
# 	mv	_len_arr_370_,_let_dif_type_cphinp2_288_
	lw	x12, 0(x25)
# was:	lw	_divide_R_366_, 0(_len_arr_370_)
	bne	x12, x0, l.safe_371_
# was:	bne	_divide_R_366_, x0, l.safe_371_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_371_:
	li	x11, 1
# was:	li	_divide_R_368_, 1
	bne	x11, x0, l.safe_369_
# was:	bne	_divide_R_368_, x0, l.safe_369_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_369_:
# 	mv	_divide_L_367_,_res_316_
	div	x11, x14, x11
# was:	div	_divide_L_365_, _divide_L_367_, _divide_R_368_
	div	x12, x11, x12
# was:	div	_times_L_363_, _divide_L_365_, _divide_R_366_
# 	mv	_len_arr_372_,_let_dif_type_cphinp2_288_
	lw	x11, 0(x25)
# was:	lw	_times_R_364_, 0(_len_arr_372_)
	mul	x11, x12, x11
# was:	mul	_minus_R_359_, _times_L_363_, _times_R_364_
	sub	x13, x13, x11
# was:	sub	_arr_ind_357_, _minus_L_358_, _minus_R_359_
	addi	x12, x25, 4
# was:	addi	_arr_data_373_, _let_dif_type_cphinp2_288_, 4
	bge	x13, x0, l.nonneg_376_
# was:	bge	_arr_ind_357_, x0, l.nonneg_376_
l.error_375_:
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_376_:
	lw	x11, 0(x25)
# was:	lw	_size_374_, 0(_let_dif_type_cphinp2_288_)
	bge	x13, x11, l.error_375_
# was:	bge	_arr_ind_357_, _size_374_, l.error_375_
	slli	x13, x13, 2
# was:	slli	_arr_ind_357_, _arr_ind_357_, 2
	add	x12, x12, x13
# was:	add	_arr_data_373_, _arr_data_373_, _arr_ind_357_
	lw	x20, 0(x12)
# was:	lw	_let_small_or_upper_356_, 0(_arr_data_373_)
# 	mv	_arg_379_,_let_base_letter_333_
# 	mv	x10,_arg_379_
	jal	f.ord
# was:	jal	f.ord, x10
# 	mv	_plus_L_377_,x10
# 	mv	_plus_R_378_,_let_small_or_upper_356_
	add	x14, x10, x20
# was:	add	_fun_arg_res_332_, _plus_L_377_, _plus_R_378_
# 	mv	_res_316_,_fun_arg_res_332_
	sw	x14, 0(x23)
# was:	sw	_res_316_, 0(_addrg_328_)
	addi	x23, x23, 4
# was:	addi	_addrg_328_, _addrg_328_, 4
	addi	x22, x22, 1
# was:	addi	_i_329_, _i_329_, 1
	j	l.loop_beg_330_
l.loop_end_331_:
	lw	x19, 0(x18)
# was:	lw	_size_309_, 0(_arr_310_)
	mv	x20, x3
# was:	mv	_let_dif_type_array_cph_308_, x3
	addi	x10, x19, 3
# was:	addi	_tmp_387_, _size_309_, 3
	andi	x10, x10, -4
# was:	andi	_tmp_387_, _tmp_387_, -4
	addi	x10, x10, 4
# was:	addi	_tmp_387_, _tmp_387_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_387_
	sw	x19, 0(x20)
# was:	sw	_size_309_, 0(_let_dif_type_array_cph_308_)
	addi	x22, x20, 4
# was:	addi	_addrg_381_, _let_dif_type_array_cph_308_, 4
	mv	x21, x0
# was:	mv	_i_382_, x0
	addi	x18, x18, 4
# was:	addi	_elem_311_, _arr_310_, 4
l.loop_beg_383_:
	bge	x21, x19, l.loop_end_384_
# was:	bge	_i_382_, _size_309_, l.loop_end_384_
	lw	x10, 0(x18)
# was:	lw	_res_312_, 0(_elem_311_)
	addi	x18, x18, 4
# was:	addi	_elem_311_, _elem_311_, 4
# 	mv	_arg_386_,_res_312_
# 	mv	x10,_arg_386_
	jal	f.chr
# was:	jal	f.chr, x10
# 	mv	_fun_arg_res_385_,x10
# 	mv	_res_312_,_fun_arg_res_385_
	sb	x10, 0(x22)
# was:	sb	_res_312_, 0(_addrg_381_)
	addi	x22, x22, 1
# was:	addi	_addrg_381_, _addrg_381_, 1
	addi	x21, x21, 1
# was:	addi	_i_382_, _i_382_, 1
	j	l.loop_beg_383_
l.loop_end_384_:
	mv	x10, x20
# was:	mv	_arr_390_, _let_dif_type_array_cph_308_
	lw	x18, 0(x10)
# was:	lw	_size_389_, 0(_arr_390_)
	mv	x19, x3
# was:	mv	_let_output3_388_, x3
	addi	x11, x18, 3
# was:	addi	_tmp_399_, _size_389_, 3
	andi	x11, x11, -4
# was:	andi	_tmp_399_, _tmp_399_, -4
	addi	x11, x11, 4
# was:	addi	_tmp_399_, _tmp_399_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_399_
	sw	x18, 0(x19)
# was:	sw	_size_389_, 0(_let_output3_388_)
	addi	x20, x19, 4
# was:	addi	_addrg_393_, _let_output3_388_, 4
	mv	x22, x0
# was:	mv	_i_394_, x0
	addi	x23, x10, 4
# was:	addi	_elem_391_, _arr_390_, 4
l.loop_beg_395_:
	bge	x22, x18, l.loop_end_396_
# was:	bge	_i_394_, _size_389_, l.loop_end_396_
	lbu	x21, 0(x23)
# was:	lbu	_res_392_, 0(_elem_391_)
	addi	x23, x23, 1
# was:	addi	_elem_391_, _elem_391_, 1
# 	mv	_tmp_398_,_res_392_
# 	mv	_fun_arg_res_397_,_tmp_398_
	mv	x10, x21
# was:	mv	x10, _fun_arg_res_397_
	jal	p.putchar
# was:	jal	p.putchar, x10
# 	mv	_res_392_,_fun_arg_res_397_
	sb	x21, 0(x20)
# was:	sb	_res_392_, 0(_addrg_393_)
	addi	x20, x20, 1
# was:	addi	_addrg_393_, _addrg_393_, 1
	addi	x22, x22, 1
# was:	addi	_i_394_, _i_394_, 1
	j	l.loop_beg_395_
l.loop_end_396_:
	li	x10, 10
# was:	li	_tmp_401_, 10
# 	mv	_let_newline3_400_,_tmp_401_
# 	mv	x10,_let_newline3_400_
	jal	p.putchar
# was:	jal	p.putchar, x10
	mv	x10, x19
# was:	mv	_mainres_1_, _let_output3_388_
# 	mv	x10,_mainres_1_
	addi	x2, x2, 36
	lw	x25, -36(x2)
	lw	x24, -32(x2)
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