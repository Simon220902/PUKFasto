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
# Function write_char
f.write_char:
	sw	x1, -4(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -8
	addi	x2, x2, 8
# was:	addi	x2, x2, 8
# 	mv	_param_c_4_,x10
	addi	x2, x2, -8
# was:	addi	x2, x2, -8
# 	mv	_tmp_6_,_param_c_4_
	mv	x18, x10
# was:	mv	_write_charres_5_, _tmp_6_
	mv	x10, x18
# was:	mv	x10, _write_charres_5_
	jal	p.putchar
# was:	jal	p.putchar, x10
	mv	x10, x18
# was:	mv	x10, _write_charres_5_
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
# 	mv	_param_x_7_,x10
	addi	x2, x2, -24
# was:	addi	x2, x2, -24
# 	mv	_arr_10_,_param_x_7_
	lw	x18, 0(x10)
# was:	lw	_size_9_, 0(_arr_10_)
	mv	x19, x3
# was:	mv	_write_int_arrres_8_, x3
	slli	x11, x18, 2
# was:	slli	_tmp_18_, _size_9_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_18_, _tmp_18_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_18_
	sw	x18, 0(x19)
# was:	sw	_size_9_, 0(_write_int_arrres_8_)
	addi	x20, x19, 4
# was:	addi	_addrg_13_, _write_int_arrres_8_, 4
	mv	x21, x0
# was:	mv	_i_14_, x0
	addi	x22, x10, 4
# was:	addi	_elem_11_, _arr_10_, 4
l.loop_beg_15_:
	bge	x21, x18, l.loop_end_16_
# was:	bge	_i_14_, _size_9_, l.loop_end_16_
	lw	x10, 0(x22)
# was:	lw	_res_12_, 0(_elem_11_)
	addi	x22, x22, 4
# was:	addi	_elem_11_, _elem_11_, 4
# 	mv	x10,_res_12_
	jal	f.write_int
# was:	jal	f.write_int, x10
# 	mv	_tmp_17_,x10
# 	mv	_res_12_,_tmp_17_
	sw	x10, 0(x20)
# was:	sw	_res_12_, 0(_addrg_13_)
	addi	x20, x20, 4
# was:	addi	_addrg_13_, _addrg_13_, 4
	addi	x21, x21, 1
# was:	addi	_i_14_, _i_14_, 1
	j	l.loop_beg_15_
l.loop_end_16_:
	mv	x10, x19
# was:	mv	x10, _write_int_arrres_8_
	addi	x2, x2, 24
	lw	x22, -24(x2)
	lw	x21, -20(x2)
	lw	x20, -16(x2)
	lw	x19, -12(x2)
	lw	x18, -8(x2)
	lw	x1, -4(x2)
	jr	x1
# Function write_char_arr
f.write_char_arr:
	sw	x1, -4(x2)
	sw	x22, -24(x2)
	sw	x21, -20(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -24
	addi	x2, x2, 24
# was:	addi	x2, x2, 24
# 	mv	_param_c_19_,x10
	addi	x2, x2, -24
# was:	addi	x2, x2, -24
# 	mv	_arr_22_,_param_c_19_
	lw	x18, 0(x10)
# was:	lw	_size_21_, 0(_arr_22_)
	mv	x19, x3
# was:	mv	_write_char_arrres_20_, x3
	addi	x11, x18, 3
# was:	addi	_tmp_30_, _size_21_, 3
	andi	x11, x11, -4
# was:	andi	_tmp_30_, _tmp_30_, -4
	addi	x11, x11, 4
# was:	addi	_tmp_30_, _tmp_30_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_30_
	sw	x18, 0(x19)
# was:	sw	_size_21_, 0(_write_char_arrres_20_)
	addi	x20, x19, 4
# was:	addi	_addrg_25_, _write_char_arrres_20_, 4
	mv	x21, x0
# was:	mv	_i_26_, x0
	addi	x22, x10, 4
# was:	addi	_elem_23_, _arr_22_, 4
l.loop_beg_27_:
	bge	x21, x18, l.loop_end_28_
# was:	bge	_i_26_, _size_21_, l.loop_end_28_
	lbu	x10, 0(x22)
# was:	lbu	_res_24_, 0(_elem_23_)
	addi	x22, x22, 1
# was:	addi	_elem_23_, _elem_23_, 1
# 	mv	x10,_res_24_
	jal	f.write_char
# was:	jal	f.write_char, x10
# 	mv	_tmp_29_,x10
# 	mv	_res_24_,_tmp_29_
	sb	x10, 0(x20)
# was:	sb	_res_24_, 0(_addrg_25_)
	addi	x20, x20, 1
# was:	addi	_addrg_25_, _addrg_25_, 1
	addi	x21, x21, 1
# was:	addi	_i_26_, _i_26_, 1
	j	l.loop_beg_27_
l.loop_end_28_:
	mv	x10, x19
# was:	mv	x10, _write_char_arrres_20_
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
	sw	x25, -36(x2)
	sw	x24, -32(x2)
	sw	x23, -28(x2)
	sw	x22, -24(x2)
	sw	x21, -20(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -36
	addi	x2, x2, 36
# was:	addi	x2, x2, 36
	addi	x2, x2, -36
# was:	addi	x2, x2, -36
	li	x11, 10
# was:	li	_size_33_, 10
	bge	x11, x0, l.safe_34_
# was:	bge	_size_33_, x0, l.safe_34_
	li	x10, 7
# was:	li	x10, 7
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_34_:
	mv	x17, x3
# was:	mv	_let_cphinp1_1_32_, x3
	slli	x10, x11, 2
# was:	slli	_tmp_39_, _size_33_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_39_, _tmp_39_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_39_
	sw	x11, 0(x17)
# was:	sw	_size_33_, 0(_let_cphinp1_1_32_)
	addi	x10, x17, 4
# was:	addi	_addr_35_, _let_cphinp1_1_32_, 4
	mv	x12, x0
# was:	mv	_i_36_, x0
l.loop_beg_37_:
	bge	x12, x11, l.loop_end_38_
# was:	bge	_i_36_, _size_33_, l.loop_end_38_
	sw	x12, 0(x10)
# was:	sw	_i_36_, 0(_addr_35_)
	addi	x10, x10, 4
# was:	addi	_addr_35_, _addr_35_, 4
	addi	x12, x12, 1
# was:	addi	_i_36_, _i_36_, 1
	j	l.loop_beg_37_
l.loop_end_38_:
# 	mv	_len_arr_52_,_let_cphinp1_1_32_
	lw	x11, 0(x17)
# was:	lw	_times_L_50_, 0(_len_arr_52_)
	li	x10, 1
# was:	li	_times_R_51_, 1
	mul	x11, x11, x10
# was:	mul	_size_49_, _times_L_50_, _times_R_51_
	bge	x11, x0, l.safe_53_
# was:	bge	_size_49_, x0, l.safe_53_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_53_:
	mv	x10, x3
# was:	mv	_arr_46_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_58_, _size_49_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_58_, _tmp_58_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_58_
	sw	x11, 0(x10)
# was:	sw	_size_49_, 0(_arr_46_)
	addi	x13, x10, 4
# was:	addi	_addr_54_, _arr_46_, 4
	mv	x12, x0
# was:	mv	_i_55_, x0
l.loop_beg_56_:
	bge	x12, x11, l.loop_end_57_
# was:	bge	_i_55_, _size_49_, l.loop_end_57_
	sw	x12, 0(x13)
# was:	sw	_i_55_, 0(_addr_54_)
	addi	x13, x13, 4
# was:	addi	_addr_54_, _addr_54_, 4
	addi	x12, x12, 1
# was:	addi	_i_55_, _i_55_, 1
	j	l.loop_beg_56_
l.loop_end_57_:
	lw	x13, 0(x10)
# was:	lw	_size_45_, 0(_arr_46_)
	mv	x12, x3
# was:	mv	_arr_42_, x3
	slli	x11, x13, 2
# was:	slli	_tmp_87_, _size_45_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_87_, _tmp_87_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_87_
	sw	x13, 0(x12)
# was:	sw	_size_45_, 0(_arr_42_)
	addi	x15, x12, 4
# was:	addi	_addrg_59_, _arr_42_, 4
	mv	x14, x0
# was:	mv	_i_60_, x0
	addi	x16, x10, 4
# was:	addi	_elem_47_, _arr_46_, 4
l.loop_beg_61_:
	bge	x14, x13, l.loop_end_62_
# was:	bge	_i_60_, _size_45_, l.loop_end_62_
	lw	x19, 0(x16)
# was:	lw	_res_48_, 0(_elem_47_)
	addi	x16, x16, 4
# was:	addi	_elem_47_, _elem_47_, 4
	li	x10, 1
# was:	li	_divide_R_69_, 1
	bne	x10, x0, l.safe_70_
# was:	bne	_divide_R_69_, x0, l.safe_70_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_70_:
# 	mv	_divide_L_68_,_res_48_
	div	x18, x19, x10
# was:	div	_minus_L_66_, _divide_L_68_, _divide_R_69_
# 	mv	_len_arr_78_,_let_cphinp1_1_32_
	lw	x11, 0(x17)
# was:	lw	_divide_R_74_, 0(_len_arr_78_)
	bne	x11, x0, l.safe_79_
# was:	bne	_divide_R_74_, x0, l.safe_79_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_79_:
	li	x10, 1
# was:	li	_divide_R_76_, 1
	bne	x10, x0, l.safe_77_
# was:	bne	_divide_R_76_, x0, l.safe_77_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_77_:
# 	mv	_divide_L_75_,_res_48_
	div	x10, x19, x10
# was:	div	_divide_L_73_, _divide_L_75_, _divide_R_76_
	div	x11, x10, x11
# was:	div	_times_L_71_, _divide_L_73_, _divide_R_74_
# 	mv	_len_arr_80_,_let_cphinp1_1_32_
	lw	x10, 0(x17)
# was:	lw	_times_R_72_, 0(_len_arr_80_)
	mul	x10, x11, x10
# was:	mul	_minus_R_67_, _times_L_71_, _times_R_72_
	sub	x18, x18, x10
# was:	sub	_arr_ind_65_, _minus_L_66_, _minus_R_67_
	addi	x10, x17, 4
# was:	addi	_arr_data_81_, _let_cphinp1_1_32_, 4
	bge	x18, x0, l.nonneg_84_
# was:	bge	_arr_ind_65_, x0, l.nonneg_84_
l.error_83_:
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_84_:
	lw	x11, 0(x17)
# was:	lw	_size_82_, 0(_let_cphinp1_1_32_)
	bge	x18, x11, l.error_83_
# was:	bge	_arr_ind_65_, _size_82_, l.error_83_
	slli	x18, x18, 2
# was:	slli	_arr_ind_65_, _arr_ind_65_, 2
	add	x10, x10, x18
# was:	add	_arr_data_81_, _arr_data_81_, _arr_ind_65_
	lw	x10, 0(x10)
# was:	lw	_let_v_64_, 0(_arr_data_81_)
# 	mv	_times_L_85_,_let_v_64_
	mv	x11, x10
# was:	mv	_times_R_86_, _let_v_64_
	mul	x19, x10, x11
# was:	mul	_fun_arg_res_63_, _times_L_85_, _times_R_86_
# 	mv	_res_48_,_fun_arg_res_63_
	sw	x19, 0(x15)
# was:	sw	_res_48_, 0(_addrg_59_)
	addi	x15, x15, 4
# was:	addi	_addrg_59_, _addrg_59_, 4
	addi	x14, x14, 1
# was:	addi	_i_60_, _i_60_, 1
	j	l.loop_beg_61_
l.loop_end_62_:
	lw	x14, 0(x12)
# was:	lw	_size_41_, 0(_arr_42_)
	mv	x13, x3
# was:	mv	_let_array_cph1_40_, x3
	slli	x10, x14, 2
# was:	slli	_tmp_98_, _size_41_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_98_, _tmp_98_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_98_
	sw	x14, 0(x13)
# was:	sw	_size_41_, 0(_let_array_cph1_40_)
	addi	x11, x13, 4
# was:	addi	_addrg_88_, _let_array_cph1_40_, 4
	mv	x10, x0
# was:	mv	_i_89_, x0
	addi	x15, x12, 4
# was:	addi	_elem_43_, _arr_42_, 4
l.loop_beg_90_:
	bge	x10, x14, l.loop_end_91_
# was:	bge	_i_89_, _size_41_, l.loop_end_91_
	lw	x12, 0(x15)
# was:	lw	_res_44_, 0(_elem_43_)
	addi	x15, x15, 4
# was:	addi	_elem_43_, _elem_43_, 4
# 	mv	_minus_L_93_,_res_44_
	li	x16, 2
# was:	li	_divide_R_96_, 2
	bne	x16, x0, l.safe_97_
# was:	bne	_divide_R_96_, x0, l.safe_97_
	li	x10, 8
# was:	li	x10, 8
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_97_:
	mv	x17, x12
# was:	mv	_divide_L_95_, _res_44_
	div	x16, x17, x16
# was:	div	_minus_R_94_, _divide_L_95_, _divide_R_96_
	sub	x12, x12, x16
# was:	sub	_fun_arg_res_92_, _minus_L_93_, _minus_R_94_
# 	mv	_res_44_,_fun_arg_res_92_
	sw	x12, 0(x11)
# was:	sw	_res_44_, 0(_addrg_88_)
	addi	x11, x11, 4
# was:	addi	_addrg_88_, _addrg_88_, 4
	addi	x10, x10, 1
# was:	addi	_i_89_, _i_89_, 1
	j	l.loop_beg_90_
l.loop_end_91_:
	mv	x10, x13
# was:	mv	_arg_100_, _let_array_cph1_40_
# 	mv	x10,_arg_100_
	jal	f.write_int_arr
# was:	jal	f.write_int_arr, x10
# 	mv	_let_output1_99_,x10
	li	x10, 10
# was:	li	_tmp_102_, 10
# 	mv	_let_newline1_101_,_tmp_102_
# 	mv	x10,_let_newline1_101_
	jal	p.putchar
# was:	jal	p.putchar, x10
	li	x12, 10
# was:	li	_size_108_, 10
	bge	x12, x0, l.safe_109_
# was:	bge	_size_108_, x0, l.safe_109_
	li	x10, 12
# was:	li	x10, 12
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_109_:
	mv	x10, x3
# was:	mv	_arr_105_, x3
	slli	x11, x12, 2
# was:	slli	_tmp_114_, _size_108_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_114_, _tmp_114_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_114_
	sw	x12, 0(x10)
# was:	sw	_size_108_, 0(_arr_105_)
	addi	x13, x10, 4
# was:	addi	_addr_110_, _arr_105_, 4
	mv	x11, x0
# was:	mv	_i_111_, x0
l.loop_beg_112_:
	bge	x11, x12, l.loop_end_113_
# was:	bge	_i_111_, _size_108_, l.loop_end_113_
	sw	x11, 0(x13)
# was:	sw	_i_111_, 0(_addr_110_)
	addi	x13, x13, 4
# was:	addi	_addr_110_, _addr_110_, 4
	addi	x11, x11, 1
# was:	addi	_i_111_, _i_111_, 1
	j	l.loop_beg_112_
l.loop_end_113_:
	lw	x13, 0(x10)
# was:	lw	_size_104_, 0(_arr_105_)
	mv	x15, x3
# was:	mv	_let_cphinp2_1_103_, x3
	slli	x11, x13, 2
# was:	slli	_tmp_122_, _size_104_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_122_, _tmp_122_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_122_
	sw	x13, 0(x15)
# was:	sw	_size_104_, 0(_let_cphinp2_1_103_)
	addi	x11, x15, 4
# was:	addi	_addrg_115_, _let_cphinp2_1_103_, 4
	mv	x12, x0
# was:	mv	_i_116_, x0
	addi	x14, x10, 4
# was:	addi	_elem_106_, _arr_105_, 4
l.loop_beg_117_:
	bge	x12, x13, l.loop_end_118_
# was:	bge	_i_116_, _size_104_, l.loop_end_118_
	lw	x10, 0(x14)
# was:	lw	_res_107_, 0(_elem_106_)
	addi	x14, x14, 4
# was:	addi	_elem_106_, _elem_106_, 4
	mv	x16, x10
# was:	mv	_times_L_120_, _res_107_
# 	mv	_times_R_121_,_res_107_
	mul	x10, x16, x10
# was:	mul	_fun_arg_res_119_, _times_L_120_, _times_R_121_
# 	mv	_res_107_,_fun_arg_res_119_
	sw	x10, 0(x11)
# was:	sw	_res_107_, 0(_addrg_115_)
	addi	x11, x11, 4
# was:	addi	_addrg_115_, _addrg_115_, 4
	addi	x12, x12, 1
# was:	addi	_i_116_, _i_116_, 1
	j	l.loop_beg_117_
l.loop_end_118_:
	li	x11, 4
# was:	li	_size_124_, 4
	bge	x11, x0, l.safe_125_
# was:	bge	_size_124_, x0, l.safe_125_
	li	x10, 13
# was:	li	x10, 13
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_125_:
	mv	x16, x3
# was:	mv	_let_cphinp2_2_123_, x3
	slli	x10, x11, 2
# was:	slli	_tmp_130_, _size_124_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_130_, _tmp_130_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_130_
	sw	x11, 0(x16)
# was:	sw	_size_124_, 0(_let_cphinp2_2_123_)
	addi	x10, x16, 4
# was:	addi	_addr_126_, _let_cphinp2_2_123_, 4
	mv	x12, x0
# was:	mv	_i_127_, x0
l.loop_beg_128_:
	bge	x12, x11, l.loop_end_129_
# was:	bge	_i_127_, _size_124_, l.loop_end_129_
	sw	x12, 0(x10)
# was:	sw	_i_127_, 0(_addr_126_)
	addi	x10, x10, 4
# was:	addi	_addr_126_, _addr_126_, 4
	addi	x12, x12, 1
# was:	addi	_i_127_, _i_127_, 1
	j	l.loop_beg_128_
l.loop_end_129_:
	li	x12, 2
# was:	li	_size_136_, 2
	bge	x12, x0, l.safe_137_
# was:	bge	_size_136_, x0, l.safe_137_
	li	x10, 14
# was:	li	x10, 14
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_137_:
	mv	x10, x3
# was:	mv	_arr_133_, x3
	slli	x11, x12, 2
# was:	slli	_tmp_142_, _size_136_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_142_, _tmp_142_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_142_
	sw	x12, 0(x10)
# was:	sw	_size_136_, 0(_arr_133_)
	addi	x11, x10, 4
# was:	addi	_addr_138_, _arr_133_, 4
	mv	x13, x0
# was:	mv	_i_139_, x0
l.loop_beg_140_:
	bge	x13, x12, l.loop_end_141_
# was:	bge	_i_139_, _size_136_, l.loop_end_141_
	sw	x13, 0(x11)
# was:	sw	_i_139_, 0(_addr_138_)
	addi	x11, x11, 4
# was:	addi	_addr_138_, _addr_138_, 4
	addi	x13, x13, 1
# was:	addi	_i_139_, _i_139_, 1
	j	l.loop_beg_140_
l.loop_end_141_:
	lw	x11, 0(x10)
# was:	lw	_size_132_, 0(_arr_133_)
	mv	x17, x3
# was:	mv	_let_cphinp2_3_131_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_152_, _size_132_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_152_, _tmp_152_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_152_
	sw	x11, 0(x17)
# was:	sw	_size_132_, 0(_let_cphinp2_3_131_)
	addi	x12, x17, 4
# was:	addi	_addrg_143_, _let_cphinp2_3_131_, 4
	mv	x13, x0
# was:	mv	_i_144_, x0
	addi	x10, x10, 4
# was:	addi	_elem_134_, _arr_133_, 4
l.loop_beg_145_:
	bge	x13, x11, l.loop_end_146_
# was:	bge	_i_144_, _size_132_, l.loop_end_146_
	lw	x18, 0(x10)
# was:	lw	_res_135_, 0(_elem_134_)
	addi	x10, x10, 4
# was:	addi	_elem_134_, _elem_134_, 4
# 	mv	_times_L_150_,_res_135_
	mv	x14, x18
# was:	mv	_times_R_151_, _res_135_
	mul	x14, x18, x14
# was:	mul	_times_L_148_, _times_L_150_, _times_R_151_
# 	mv	_times_R_149_,_res_135_
	mul	x18, x14, x18
# was:	mul	_fun_arg_res_147_, _times_L_148_, _times_R_149_
# 	mv	_res_135_,_fun_arg_res_147_
	sw	x18, 0(x12)
# was:	sw	_res_135_, 0(_addrg_143_)
	addi	x12, x12, 4
# was:	addi	_addrg_143_, _addrg_143_, 4
	addi	x13, x13, 1
# was:	addi	_i_144_, _i_144_, 1
	j	l.loop_beg_145_
l.loop_end_146_:
# 	mv	_len_arr_165_,_let_cphinp2_1_103_
	lw	x10, 0(x15)
# was:	lw	_times_L_163_, 0(_len_arr_165_)
# 	mv	_len_arr_168_,_let_cphinp2_2_123_
	lw	x11, 0(x16)
# was:	lw	_times_L_166_, 0(_len_arr_168_)
# 	mv	_len_arr_171_,_let_cphinp2_3_131_
	lw	x13, 0(x17)
# was:	lw	_times_L_169_, 0(_len_arr_171_)
	li	x12, 1
# was:	li	_times_R_170_, 1
	mul	x12, x13, x12
# was:	mul	_times_R_167_, _times_L_169_, _times_R_170_
	mul	x11, x11, x12
# was:	mul	_times_R_164_, _times_L_166_, _times_R_167_
	mul	x10, x10, x11
# was:	mul	_size_162_, _times_L_163_, _times_R_164_
	bge	x10, x0, l.safe_172_
# was:	bge	_size_162_, x0, l.safe_172_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_172_:
	mv	x14, x3
# was:	mv	_arr_159_, x3
	slli	x11, x10, 2
# was:	slli	_tmp_177_, _size_162_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_177_, _tmp_177_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_177_
	sw	x10, 0(x14)
# was:	sw	_size_162_, 0(_arr_159_)
	addi	x12, x14, 4
# was:	addi	_addr_173_, _arr_159_, 4
	mv	x11, x0
# was:	mv	_i_174_, x0
l.loop_beg_175_:
	bge	x11, x10, l.loop_end_176_
# was:	bge	_i_174_, _size_162_, l.loop_end_176_
	sw	x11, 0(x12)
# was:	sw	_i_174_, 0(_addr_173_)
	addi	x12, x12, 4
# was:	addi	_addr_173_, _addr_173_, 4
	addi	x11, x11, 1
# was:	addi	_i_174_, _i_174_, 1
	j	l.loop_beg_175_
l.loop_end_176_:
	lw	x11, 0(x14)
# was:	lw	_size_158_, 0(_arr_159_)
	mv	x10, x3
# was:	mv	_arr_155_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_276_, _size_158_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_276_, _tmp_276_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_276_
	sw	x11, 0(x10)
# was:	sw	_size_158_, 0(_arr_155_)
	addi	x12, x10, 4
# was:	addi	_addrg_178_, _arr_155_, 4
	mv	x13, x0
# was:	mv	_i_179_, x0
	addi	x14, x14, 4
# was:	addi	_elem_160_, _arr_159_, 4
l.loop_beg_180_:
	bge	x13, x11, l.loop_end_181_
# was:	bge	_i_179_, _size_158_, l.loop_end_181_
	lw	x23, 0(x14)
# was:	lw	_res_161_, 0(_elem_160_)
	addi	x14, x14, 4
# was:	addi	_elem_160_, _elem_160_, 4
# 	mv	_len_arr_191_,_let_cphinp2_2_123_
	lw	x19, 0(x16)
# was:	lw	_times_L_189_, 0(_len_arr_191_)
# 	mv	_len_arr_194_,_let_cphinp2_3_131_
	lw	x20, 0(x17)
# was:	lw	_times_L_192_, 0(_len_arr_194_)
	li	x18, 1
# was:	li	_times_R_193_, 1
	mul	x18, x20, x18
# was:	mul	_times_R_190_, _times_L_192_, _times_R_193_
	mul	x18, x19, x18
# was:	mul	_divide_R_188_, _times_L_189_, _times_R_190_
	bne	x18, x0, l.safe_195_
# was:	bne	_divide_R_188_, x0, l.safe_195_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_195_:
# 	mv	_divide_L_187_,_res_161_
	div	x19, x23, x18
# was:	div	_minus_L_185_, _divide_L_187_, _divide_R_188_
# 	mv	_len_arr_209_,_let_cphinp2_1_103_
	lw	x20, 0(x15)
# was:	lw	_divide_R_199_, 0(_len_arr_209_)
	bne	x20, x0, l.safe_210_
# was:	bne	_divide_R_199_, x0, l.safe_210_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_210_:
# 	mv	_len_arr_204_,_let_cphinp2_2_123_
	lw	x21, 0(x16)
# was:	lw	_times_L_202_, 0(_len_arr_204_)
# 	mv	_len_arr_207_,_let_cphinp2_3_131_
	lw	x22, 0(x17)
# was:	lw	_times_L_205_, 0(_len_arr_207_)
	li	x18, 1
# was:	li	_times_R_206_, 1
	mul	x18, x22, x18
# was:	mul	_times_R_203_, _times_L_205_, _times_R_206_
	mul	x18, x21, x18
# was:	mul	_divide_R_201_, _times_L_202_, _times_R_203_
	bne	x18, x0, l.safe_208_
# was:	bne	_divide_R_201_, x0, l.safe_208_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_208_:
# 	mv	_divide_L_200_,_res_161_
	div	x18, x23, x18
# was:	div	_divide_L_198_, _divide_L_200_, _divide_R_201_
	div	x18, x18, x20
# was:	div	_times_L_196_, _divide_L_198_, _divide_R_199_
# 	mv	_len_arr_211_,_let_cphinp2_1_103_
	lw	x20, 0(x15)
# was:	lw	_times_R_197_, 0(_len_arr_211_)
	mul	x18, x18, x20
# was:	mul	_minus_R_186_, _times_L_196_, _times_R_197_
	sub	x18, x19, x18
# was:	sub	_arr_ind_184_, _minus_L_185_, _minus_R_186_
	addi	x19, x15, 4
# was:	addi	_arr_data_212_, _let_cphinp2_1_103_, 4
	bge	x18, x0, l.nonneg_215_
# was:	bge	_arr_ind_184_, x0, l.nonneg_215_
l.error_214_:
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_215_:
	lw	x20, 0(x15)
# was:	lw	_size_213_, 0(_let_cphinp2_1_103_)
	bge	x18, x20, l.error_214_
# was:	bge	_arr_ind_184_, _size_213_, l.error_214_
	slli	x18, x18, 2
# was:	slli	_arr_ind_184_, _arr_ind_184_, 2
	add	x19, x19, x18
# was:	add	_arr_data_212_, _arr_data_212_, _arr_ind_184_
	lw	x18, 0(x19)
# was:	lw	_let_a_183_, 0(_arr_data_212_)
# 	mv	_len_arr_224_,_let_cphinp2_3_131_
	lw	x20, 0(x17)
# was:	lw	_times_L_222_, 0(_len_arr_224_)
	li	x19, 1
# was:	li	_times_R_223_, 1
	mul	x19, x20, x19
# was:	mul	_divide_R_221_, _times_L_222_, _times_R_223_
	bne	x19, x0, l.safe_225_
# was:	bne	_divide_R_221_, x0, l.safe_225_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_225_:
# 	mv	_divide_L_220_,_res_161_
	div	x20, x23, x19
# was:	div	_minus_L_218_, _divide_L_220_, _divide_R_221_
# 	mv	_len_arr_236_,_let_cphinp2_2_123_
	lw	x21, 0(x16)
# was:	lw	_divide_R_229_, 0(_len_arr_236_)
	bne	x21, x0, l.safe_237_
# was:	bne	_divide_R_229_, x0, l.safe_237_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_237_:
# 	mv	_len_arr_234_,_let_cphinp2_3_131_
	lw	x19, 0(x17)
# was:	lw	_times_L_232_, 0(_len_arr_234_)
	li	x22, 1
# was:	li	_times_R_233_, 1
	mul	x19, x19, x22
# was:	mul	_divide_R_231_, _times_L_232_, _times_R_233_
	bne	x19, x0, l.safe_235_
# was:	bne	_divide_R_231_, x0, l.safe_235_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_235_:
# 	mv	_divide_L_230_,_res_161_
	div	x19, x23, x19
# was:	div	_divide_L_228_, _divide_L_230_, _divide_R_231_
	div	x21, x19, x21
# was:	div	_times_L_226_, _divide_L_228_, _divide_R_229_
# 	mv	_len_arr_238_,_let_cphinp2_2_123_
	lw	x19, 0(x16)
# was:	lw	_times_R_227_, 0(_len_arr_238_)
	mul	x19, x21, x19
# was:	mul	_minus_R_219_, _times_L_226_, _times_R_227_
	sub	x19, x20, x19
# was:	sub	_arr_ind_217_, _minus_L_218_, _minus_R_219_
	addi	x20, x16, 4
# was:	addi	_arr_data_239_, _let_cphinp2_2_123_, 4
	bge	x19, x0, l.nonneg_242_
# was:	bge	_arr_ind_217_, x0, l.nonneg_242_
l.error_241_:
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_242_:
	lw	x21, 0(x16)
# was:	lw	_size_240_, 0(_let_cphinp2_2_123_)
	bge	x19, x21, l.error_241_
# was:	bge	_arr_ind_217_, _size_240_, l.error_241_
	slli	x19, x19, 2
# was:	slli	_arr_ind_217_, _arr_ind_217_, 2
	add	x20, x20, x19
# was:	add	_arr_data_239_, _arr_data_239_, _arr_ind_217_
	lw	x19, 0(x20)
# was:	lw	_let_b_216_, 0(_arr_data_239_)
	li	x20, 1
# was:	li	_divide_R_248_, 1
	bne	x20, x0, l.safe_249_
# was:	bne	_divide_R_248_, x0, l.safe_249_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_249_:
# 	mv	_divide_L_247_,_res_161_
	div	x20, x23, x20
# was:	div	_minus_L_245_, _divide_L_247_, _divide_R_248_
# 	mv	_len_arr_257_,_let_cphinp2_3_131_
	lw	x21, 0(x17)
# was:	lw	_divide_R_253_, 0(_len_arr_257_)
	bne	x21, x0, l.safe_258_
# was:	bne	_divide_R_253_, x0, l.safe_258_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_258_:
	li	x22, 1
# was:	li	_divide_R_255_, 1
	bne	x22, x0, l.safe_256_
# was:	bne	_divide_R_255_, x0, l.safe_256_
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_256_:
# 	mv	_divide_L_254_,_res_161_
	div	x22, x23, x22
# was:	div	_divide_L_252_, _divide_L_254_, _divide_R_255_
	div	x22, x22, x21
# was:	div	_times_L_250_, _divide_L_252_, _divide_R_253_
# 	mv	_len_arr_259_,_let_cphinp2_3_131_
	lw	x21, 0(x17)
# was:	lw	_times_R_251_, 0(_len_arr_259_)
	mul	x21, x22, x21
# was:	mul	_minus_R_246_, _times_L_250_, _times_R_251_
	sub	x20, x20, x21
# was:	sub	_arr_ind_244_, _minus_L_245_, _minus_R_246_
	addi	x21, x17, 4
# was:	addi	_arr_data_260_, _let_cphinp2_3_131_, 4
	bge	x20, x0, l.nonneg_263_
# was:	bge	_arr_ind_244_, x0, l.nonneg_263_
l.error_262_:
	li	x10, 15
# was:	li	x10, 15
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_263_:
	lw	x22, 0(x17)
# was:	lw	_size_261_, 0(_let_cphinp2_3_131_)
	bge	x20, x22, l.error_262_
# was:	bge	_arr_ind_244_, _size_261_, l.error_262_
	slli	x20, x20, 2
# was:	slli	_arr_ind_244_, _arr_ind_244_, 2
	add	x21, x21, x20
# was:	add	_arr_data_260_, _arr_data_260_, _arr_ind_244_
	lw	x20, 0(x21)
# was:	lw	_let_c_243_, 0(_arr_data_260_)
# 	mv	_times_L_268_,_let_a_183_
	mv	x21, x18
# was:	mv	_times_R_269_, _let_a_183_
	mul	x21, x18, x21
# was:	mul	_plus_L_266_, _times_L_268_, _times_R_269_
# 	mv	_times_L_270_,_let_b_216_
# 	mv	_times_R_271_,_let_a_183_
	mul	x22, x19, x18
# was:	mul	_plus_R_267_, _times_L_270_, _times_R_271_
	add	x21, x21, x22
# was:	add	_minus_L_264_, _plus_L_266_, _plus_R_267_
# 	mv	_times_L_274_,_let_a_183_
# 	mv	_times_R_275_,_let_b_216_
	mul	x18, x18, x19
# was:	mul	_times_L_272_, _times_L_274_, _times_R_275_
# 	mv	_times_R_273_,_let_c_243_
	mul	x18, x18, x20
# was:	mul	_minus_R_265_, _times_L_272_, _times_R_273_
	sub	x23, x21, x18
# was:	sub	_fun_arg_res_182_, _minus_L_264_, _minus_R_265_
# 	mv	_res_161_,_fun_arg_res_182_
	sw	x23, 0(x12)
# was:	sw	_res_161_, 0(_addrg_178_)
	addi	x12, x12, 4
# was:	addi	_addrg_178_, _addrg_178_, 4
	addi	x13, x13, 1
# was:	addi	_i_179_, _i_179_, 1
	j	l.loop_beg_180_
l.loop_end_181_:
	lw	x12, 0(x10)
# was:	lw	_size_154_, 0(_arr_155_)
	mv	x13, x3
# was:	mv	_let_array_cph2_153_, x3
	slli	x11, x12, 2
# was:	slli	_tmp_284_, _size_154_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_284_, _tmp_284_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_284_
	sw	x12, 0(x13)
# was:	sw	_size_154_, 0(_let_array_cph2_153_)
	addi	x11, x13, 4
# was:	addi	_addrg_277_, _let_array_cph2_153_, 4
	mv	x14, x0
# was:	mv	_i_278_, x0
	addi	x15, x10, 4
# was:	addi	_elem_156_, _arr_155_, 4
l.loop_beg_279_:
	bge	x14, x12, l.loop_end_280_
# was:	bge	_i_278_, _size_154_, l.loop_end_280_
	lw	x10, 0(x15)
# was:	lw	_res_157_, 0(_elem_156_)
	addi	x15, x15, 4
# was:	addi	_elem_156_, _elem_156_, 4
# 	mv	_times_L_282_,_res_157_
	li	x16, 2
# was:	li	_times_R_283_, 2
	mul	x10, x10, x16
# was:	mul	_fun_arg_res_281_, _times_L_282_, _times_R_283_
# 	mv	_res_157_,_fun_arg_res_281_
	sw	x10, 0(x11)
# was:	sw	_res_157_, 0(_addrg_277_)
	addi	x11, x11, 4
# was:	addi	_addrg_277_, _addrg_277_, 4
	addi	x14, x14, 1
# was:	addi	_i_278_, _i_278_, 1
	j	l.loop_beg_279_
l.loop_end_280_:
	mv	x10, x13
# was:	mv	_arg_286_, _let_array_cph2_153_
# 	mv	x10,_arg_286_
	jal	f.write_int_arr
# was:	jal	f.write_int_arr, x10
# 	mv	_let_output2_285_,x10
	li	x10, 10
# was:	li	_tmp_288_, 10
# 	mv	_let_newline2_287_,_tmp_288_
# 	mv	x10,_let_newline2_287_
	jal	p.putchar
# was:	jal	p.putchar, x10
	li	x12, 26
# was:	li	_size_294_, 26
	bge	x12, x0, l.safe_295_
# was:	bge	_size_294_, x0, l.safe_295_
	li	x10, 19
# was:	li	x10, 19
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_295_:
	mv	x10, x3
# was:	mv	_arr_291_, x3
	slli	x11, x12, 2
# was:	slli	_tmp_300_, _size_294_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_300_, _tmp_300_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_300_
	sw	x12, 0(x10)
# was:	sw	_size_294_, 0(_arr_291_)
	addi	x13, x10, 4
# was:	addi	_addr_296_, _arr_291_, 4
	mv	x11, x0
# was:	mv	_i_297_, x0
l.loop_beg_298_:
	bge	x11, x12, l.loop_end_299_
# was:	bge	_i_297_, _size_294_, l.loop_end_299_
	sw	x11, 0(x13)
# was:	sw	_i_297_, 0(_addr_296_)
	addi	x13, x13, 4
# was:	addi	_addr_296_, _addr_296_, 4
	addi	x11, x11, 1
# was:	addi	_i_297_, _i_297_, 1
	j	l.loop_beg_298_
l.loop_end_299_:
	lw	x21, 0(x10)
# was:	lw	_size_290_, 0(_arr_291_)
	mv	x18, x3
# was:	mv	_let_dif_type_cphinp1_289_, x3
	addi	x11, x21, 3
# was:	addi	_tmp_309_, _size_290_, 3
	andi	x11, x11, -4
# was:	andi	_tmp_309_, _tmp_309_, -4
	addi	x11, x11, 4
# was:	addi	_tmp_309_, _tmp_309_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_309_
	sw	x21, 0(x18)
# was:	sw	_size_290_, 0(_let_dif_type_cphinp1_289_)
	addi	x20, x18, 4
# was:	addi	_addrg_301_, _let_dif_type_cphinp1_289_, 4
	mv	x19, x0
# was:	mv	_i_302_, x0
	addi	x22, x10, 4
# was:	addi	_elem_292_, _arr_291_, 4
l.loop_beg_303_:
	bge	x19, x21, l.loop_end_304_
# was:	bge	_i_302_, _size_290_, l.loop_end_304_
	lw	x10, 0(x22)
# was:	lw	_res_293_, 0(_elem_292_)
	addi	x22, x22, 4
# was:	addi	_elem_292_, _elem_292_, 4
# 	mv	_plus_L_307_,_res_293_
	li	x11, 65
# was:	li	_plus_R_308_, 65
	add	x10, x10, x11
# was:	add	_arg_306_, _plus_L_307_, _plus_R_308_
# 	mv	x10,_arg_306_
	jal	f.chr
# was:	jal	f.chr, x10
# 	mv	_fun_arg_res_305_,x10
# 	mv	_res_293_,_fun_arg_res_305_
	sb	x10, 0(x20)
# was:	sb	_res_293_, 0(_addrg_301_)
	addi	x20, x20, 1
# was:	addi	_addrg_301_, _addrg_301_, 1
	addi	x19, x19, 1
# was:	addi	_i_302_, _i_302_, 1
	j	l.loop_beg_303_
l.loop_end_304_:
	li	x11, 2
# was:	li	_size_315_, 2
	bge	x11, x0, l.safe_316_
# was:	bge	_size_315_, x0, l.safe_316_
	li	x10, 20
# was:	li	x10, 20
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_316_:
	mv	x10, x3
# was:	mv	_arr_312_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_321_, _size_315_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_321_, _tmp_321_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_321_
	sw	x11, 0(x10)
# was:	sw	_size_315_, 0(_arr_312_)
	addi	x12, x10, 4
# was:	addi	_addr_317_, _arr_312_, 4
	mv	x13, x0
# was:	mv	_i_318_, x0
l.loop_beg_319_:
	bge	x13, x11, l.loop_end_320_
# was:	bge	_i_318_, _size_315_, l.loop_end_320_
	sw	x13, 0(x12)
# was:	sw	_i_318_, 0(_addr_317_)
	addi	x12, x12, 4
# was:	addi	_addr_317_, _addr_317_, 4
	addi	x13, x13, 1
# was:	addi	_i_318_, _i_318_, 1
	j	l.loop_beg_319_
l.loop_end_320_:
	lw	x15, 0(x10)
# was:	lw	_size_311_, 0(_arr_312_)
	mv	x25, x3
# was:	mv	_let_dif_type_cphinp2_310_, x3
	slli	x11, x15, 2
# was:	slli	_tmp_331_, _size_311_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_331_, _tmp_331_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_331_
	sw	x15, 0(x25)
# was:	sw	_size_311_, 0(_let_dif_type_cphinp2_310_)
	addi	x14, x25, 4
# was:	addi	_addrg_322_, _let_dif_type_cphinp2_310_, 4
	mv	x13, x0
# was:	mv	_i_323_, x0
	addi	x12, x10, 4
# was:	addi	_elem_313_, _arr_312_, 4
l.loop_beg_324_:
	bge	x13, x15, l.loop_end_325_
# was:	bge	_i_323_, _size_311_, l.loop_end_325_
	lw	x11, 0(x12)
# was:	lw	_res_314_, 0(_elem_313_)
	addi	x12, x12, 4
# was:	addi	_elem_313_, _elem_313_, 4
# 	mv	_times_L_327_,_res_314_
	li	x16, 97
# was:	li	_minus_L_329_, 97
	li	x10, 65
# was:	li	_minus_R_330_, 65
	sub	x10, x16, x10
# was:	sub	_times_R_328_, _minus_L_329_, _minus_R_330_
	mul	x11, x11, x10
# was:	mul	_fun_arg_res_326_, _times_L_327_, _times_R_328_
# 	mv	_res_314_,_fun_arg_res_326_
	sw	x11, 0(x14)
# was:	sw	_res_314_, 0(_addrg_322_)
	addi	x14, x14, 4
# was:	addi	_addrg_322_, _addrg_322_, 4
	addi	x13, x13, 1
# was:	addi	_i_323_, _i_323_, 1
	j	l.loop_beg_324_
l.loop_end_325_:
# 	mv	_len_arr_344_,_let_dif_type_cphinp1_289_
	lw	x11, 0(x18)
# was:	lw	_times_L_342_, 0(_len_arr_344_)
# 	mv	_len_arr_347_,_let_dif_type_cphinp2_310_
	lw	x10, 0(x25)
# was:	lw	_times_L_345_, 0(_len_arr_347_)
	li	x12, 1
# was:	li	_times_R_346_, 1
	mul	x10, x10, x12
# was:	mul	_times_R_343_, _times_L_345_, _times_R_346_
	mul	x11, x11, x10
# was:	mul	_size_341_, _times_L_342_, _times_R_343_
	bge	x11, x0, l.safe_348_
# was:	bge	_size_341_, x0, l.safe_348_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_348_:
	mv	x10, x3
# was:	mv	_arr_338_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_353_, _size_341_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_353_, _tmp_353_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_353_
	sw	x11, 0(x10)
# was:	sw	_size_341_, 0(_arr_338_)
	addi	x13, x10, 4
# was:	addi	_addr_349_, _arr_338_, 4
	mv	x12, x0
# was:	mv	_i_350_, x0
l.loop_beg_351_:
	bge	x12, x11, l.loop_end_352_
# was:	bge	_i_350_, _size_341_, l.loop_end_352_
	sw	x12, 0(x13)
# was:	sw	_i_350_, 0(_addr_349_)
	addi	x13, x13, 4
# was:	addi	_addr_349_, _addr_349_, 4
	addi	x12, x12, 1
# was:	addi	_i_350_, _i_350_, 1
	j	l.loop_beg_351_
l.loop_end_352_:
	lw	x23, 0(x10)
# was:	lw	_size_337_, 0(_arr_338_)
	mv	x20, x3
# was:	mv	_arr_334_, x3
	slli	x11, x23, 2
# was:	slli	_tmp_410_, _size_337_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_410_, _tmp_410_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_410_
	sw	x23, 0(x20)
# was:	sw	_size_337_, 0(_arr_334_)
	addi	x22, x20, 4
# was:	addi	_addrg_354_, _arr_334_, 4
	mv	x21, x0
# was:	mv	_i_355_, x0
	addi	x24, x10, 4
# was:	addi	_elem_339_, _arr_338_, 4
l.loop_beg_356_:
	bge	x21, x23, l.loop_end_357_
# was:	bge	_i_355_, _size_337_, l.loop_end_357_
	lw	x14, 0(x24)
# was:	lw	_res_340_, 0(_elem_339_)
	addi	x24, x24, 4
# was:	addi	_elem_339_, _elem_339_, 4
# 	mv	_len_arr_367_,_let_dif_type_cphinp2_310_
	lw	x10, 0(x25)
# was:	lw	_times_L_365_, 0(_len_arr_367_)
	li	x11, 1
# was:	li	_times_R_366_, 1
	mul	x10, x10, x11
# was:	mul	_divide_R_364_, _times_L_365_, _times_R_366_
	bne	x10, x0, l.safe_368_
# was:	bne	_divide_R_364_, x0, l.safe_368_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_368_:
# 	mv	_divide_L_363_,_res_340_
	div	x12, x14, x10
# was:	div	_minus_L_361_, _divide_L_363_, _divide_R_364_
# 	mv	_len_arr_379_,_let_dif_type_cphinp1_289_
	lw	x11, 0(x18)
# was:	lw	_divide_R_372_, 0(_len_arr_379_)
	bne	x11, x0, l.safe_380_
# was:	bne	_divide_R_372_, x0, l.safe_380_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_380_:
# 	mv	_len_arr_377_,_let_dif_type_cphinp2_310_
	lw	x13, 0(x25)
# was:	lw	_times_L_375_, 0(_len_arr_377_)
	li	x10, 1
# was:	li	_times_R_376_, 1
	mul	x10, x13, x10
# was:	mul	_divide_R_374_, _times_L_375_, _times_R_376_
	bne	x10, x0, l.safe_378_
# was:	bne	_divide_R_374_, x0, l.safe_378_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_378_:
# 	mv	_divide_L_373_,_res_340_
	div	x10, x14, x10
# was:	div	_divide_L_371_, _divide_L_373_, _divide_R_374_
	div	x10, x10, x11
# was:	div	_times_L_369_, _divide_L_371_, _divide_R_372_
# 	mv	_len_arr_381_,_let_dif_type_cphinp1_289_
	lw	x11, 0(x18)
# was:	lw	_times_R_370_, 0(_len_arr_381_)
	mul	x10, x10, x11
# was:	mul	_minus_R_362_, _times_L_369_, _times_R_370_
	sub	x11, x12, x10
# was:	sub	_arr_ind_360_, _minus_L_361_, _minus_R_362_
	addi	x10, x18, 4
# was:	addi	_arr_data_382_, _let_dif_type_cphinp1_289_, 4
	bge	x11, x0, l.nonneg_385_
# was:	bge	_arr_ind_360_, x0, l.nonneg_385_
l.error_384_:
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_385_:
	lw	x12, 0(x18)
# was:	lw	_size_383_, 0(_let_dif_type_cphinp1_289_)
	bge	x11, x12, l.error_384_
# was:	bge	_arr_ind_360_, _size_383_, l.error_384_
	add	x10, x10, x11
# was:	add	_arr_data_382_, _arr_data_382_, _arr_ind_360_
	lbu	x10, 0(x10)
# was:	lbu	_let_base_letter_359_, 0(_arr_data_382_)
	li	x11, 1
# was:	li	_divide_R_391_, 1
	bne	x11, x0, l.safe_392_
# was:	bne	_divide_R_391_, x0, l.safe_392_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_392_:
# 	mv	_divide_L_390_,_res_340_
	div	x13, x14, x11
# was:	div	_minus_L_388_, _divide_L_390_, _divide_R_391_
# 	mv	_len_arr_400_,_let_dif_type_cphinp2_310_
	lw	x12, 0(x25)
# was:	lw	_divide_R_396_, 0(_len_arr_400_)
	bne	x12, x0, l.safe_401_
# was:	bne	_divide_R_396_, x0, l.safe_401_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_401_:
	li	x11, 1
# was:	li	_divide_R_398_, 1
	bne	x11, x0, l.safe_399_
# was:	bne	_divide_R_398_, x0, l.safe_399_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.DivZero
# was:	la	x11, m.DivZero
	j	p.RuntimeError
l.safe_399_:
# 	mv	_divide_L_397_,_res_340_
	div	x11, x14, x11
# was:	div	_divide_L_395_, _divide_L_397_, _divide_R_398_
	div	x11, x11, x12
# was:	div	_times_L_393_, _divide_L_395_, _divide_R_396_
# 	mv	_len_arr_402_,_let_dif_type_cphinp2_310_
	lw	x12, 0(x25)
# was:	lw	_times_R_394_, 0(_len_arr_402_)
	mul	x11, x11, x12
# was:	mul	_minus_R_389_, _times_L_393_, _times_R_394_
	sub	x11, x13, x11
# was:	sub	_arr_ind_387_, _minus_L_388_, _minus_R_389_
	addi	x12, x25, 4
# was:	addi	_arr_data_403_, _let_dif_type_cphinp2_310_, 4
	bge	x11, x0, l.nonneg_406_
# was:	bge	_arr_ind_387_, x0, l.nonneg_406_
l.error_405_:
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_406_:
	lw	x13, 0(x25)
# was:	lw	_size_404_, 0(_let_dif_type_cphinp2_310_)
	bge	x11, x13, l.error_405_
# was:	bge	_arr_ind_387_, _size_404_, l.error_405_
	slli	x11, x11, 2
# was:	slli	_arr_ind_387_, _arr_ind_387_, 2
	add	x12, x12, x11
# was:	add	_arr_data_403_, _arr_data_403_, _arr_ind_387_
	lw	x19, 0(x12)
# was:	lw	_let_small_or_upper_386_, 0(_arr_data_403_)
# 	mv	_arg_409_,_let_base_letter_359_
# 	mv	x10,_arg_409_
	jal	f.ord
# was:	jal	f.ord, x10
# 	mv	_plus_L_407_,x10
# 	mv	_plus_R_408_,_let_small_or_upper_386_
	add	x14, x10, x19
# was:	add	_fun_arg_res_358_, _plus_L_407_, _plus_R_408_
# 	mv	_res_340_,_fun_arg_res_358_
	sw	x14, 0(x22)
# was:	sw	_res_340_, 0(_addrg_354_)
	addi	x22, x22, 4
# was:	addi	_addrg_354_, _addrg_354_, 4
	addi	x21, x21, 1
# was:	addi	_i_355_, _i_355_, 1
	j	l.loop_beg_356_
l.loop_end_357_:
	lw	x18, 0(x20)
# was:	lw	_size_333_, 0(_arr_334_)
	mv	x19, x3
# was:	mv	_let_dif_type_array_cph_332_, x3
	addi	x10, x18, 3
# was:	addi	_tmp_417_, _size_333_, 3
	andi	x10, x10, -4
# was:	andi	_tmp_417_, _tmp_417_, -4
	addi	x10, x10, 4
# was:	addi	_tmp_417_, _tmp_417_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_417_
	sw	x18, 0(x19)
# was:	sw	_size_333_, 0(_let_dif_type_array_cph_332_)
	addi	x21, x19, 4
# was:	addi	_addrg_411_, _let_dif_type_array_cph_332_, 4
	mv	x22, x0
# was:	mv	_i_412_, x0
	addi	x20, x20, 4
# was:	addi	_elem_335_, _arr_334_, 4
l.loop_beg_413_:
	bge	x22, x18, l.loop_end_414_
# was:	bge	_i_412_, _size_333_, l.loop_end_414_
	lw	x10, 0(x20)
# was:	lw	_res_336_, 0(_elem_335_)
	addi	x20, x20, 4
# was:	addi	_elem_335_, _elem_335_, 4
# 	mv	_arg_416_,_res_336_
# 	mv	x10,_arg_416_
	jal	f.chr
# was:	jal	f.chr, x10
# 	mv	_fun_arg_res_415_,x10
# 	mv	_res_336_,_fun_arg_res_415_
	sb	x10, 0(x21)
# was:	sb	_res_336_, 0(_addrg_411_)
	addi	x21, x21, 1
# was:	addi	_addrg_411_, _addrg_411_, 1
	addi	x22, x22, 1
# was:	addi	_i_412_, _i_412_, 1
	j	l.loop_beg_413_
l.loop_end_414_:
	mv	x10, x19
# was:	mv	_arg_419_, _let_dif_type_array_cph_332_
# 	mv	x10,_arg_419_
	jal	f.write_char_arr
# was:	jal	f.write_char_arr, x10
	mv	x18, x10
# was:	mv	_let_output3_418_, x10
	li	x10, 10
# was:	li	_tmp_421_, 10
# 	mv	_let_newline3_420_,_tmp_421_
# 	mv	x10,_let_newline3_420_
	jal	p.putchar
# was:	jal	p.putchar, x10
	mv	x10, x18
# was:	mv	_mainres_31_, _let_output3_418_
# 	mv	x10,_mainres_31_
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