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
	addi	x2, x2, 8
# was:	addi	x2, x2, 8
# 	mv	_param_x_1_,x10
# 	mv	_param_y_2_,x11
	addi	x2, x2, -8
# was:	addi	x2, x2, -8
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
# Function readInt
f.readInt:
	sw	x1, -4(x2)
	addi	x2, x2, -4
	addi	x2, x2, 4
# was:	addi	x2, x2, 4
# 	mv	_param_i_29_,x10
	addi	x2, x2, -4
# was:	addi	x2, x2, -4
	jal	p.getint
# was:	jal	p.getint, 
# 	mv	_readIntres_30_,x10
# 	mv	x10,_readIntres_30_
	addi	x2, x2, 4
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
	addi	x2, x2, 28
# was:	addi	x2, x2, 28
	addi	x2, x2, -28
# was:	addi	x2, x2, -28
	jal	p.getint
# was:	jal	p.getint, 
	mv	x19, x10
# was:	mv	_let_n_32_, x10
# 	mv	_lt_L_37_,_let_n_32_
	li	x10, 1
# was:	li	_lt_R_38_, 1
	slt	x10, x19, x10
# was:	slt	_cond_36_, _lt_L_37_, _lt_R_38_
	bne	x10, x0, l.then_33_
# was:	bne	_cond_36_, x0, l.then_33_
	j	l.else_34_
l.then_33_:
	li	x10, 16
# was:	li	_size_41_, 16
	mv	x11, x3
# was:	mv	_tmp_40_, x3
	addi	x12, x10, 3
# was:	addi	_tmp_44_, _size_41_, 3
	andi	x12, x12, -4
# was:	andi	_tmp_44_, _tmp_44_, -4
	addi	x12, x12, 4
# was:	addi	_tmp_44_, _tmp_44_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_44_
	sw	x10, 0(x11)
# was:	sw	_size_41_, 0(_tmp_40_)
	addi	x12, x11, 4
# was:	addi	_addr_42_, _tmp_40_, 4
	li	x10, 73
# was:	li	_tmp_43_, 73
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 110
# was:	li	_tmp_43_, 110
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 99
# was:	li	_tmp_43_, 99
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 111
# was:	li	_tmp_43_, 111
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 114
# was:	li	_tmp_43_, 114
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 114
# was:	li	_tmp_43_, 114
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 101
# was:	li	_tmp_43_, 101
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 99
# was:	li	_tmp_43_, 99
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 116
# was:	li	_tmp_43_, 116
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 32
# was:	li	_tmp_43_, 32
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 73
# was:	li	_tmp_43_, 73
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 110
# was:	li	_tmp_43_, 110
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 112
# was:	li	_tmp_43_, 112
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 117
# was:	li	_tmp_43_, 117
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 116
# was:	li	_tmp_43_, 116
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
	li	x10, 33
# was:	li	_tmp_43_, 33
	sb	x10, 0(x12)
# was:	sb	_tmp_43_, 0(_addr_42_)
	addi	x12, x12, 1
# was:	addi	_addr_42_, _addr_42_, 1
# 	mv	_let_trash_39_,_tmp_40_
	mv	x10, x11
# was:	mv	x10, _tmp_40_
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x18, 0
# was:	li	_mainres_31_, 0
	j	l.endif_35_
l.else_34_:
# 	mv	_size_50_,_let_n_32_
	bge	x19, x0, l.safe_51_
# was:	bge	_size_50_, x0, l.safe_51_
	li	x10, 17
# was:	li	x10, 17
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_51_:
	mv	x10, x3
# was:	mv	_arr_47_, x3
	slli	x11, x19, 2
# was:	slli	_tmp_56_, _size_50_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_56_, _tmp_56_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_56_
	sw	x19, 0(x10)
# was:	sw	_size_50_, 0(_arr_47_)
	addi	x11, x10, 4
# was:	addi	_addr_52_, _arr_47_, 4
	mv	x12, x0
# was:	mv	_i_53_, x0
l.loop_beg_54_:
	bge	x12, x19, l.loop_end_55_
# was:	bge	_i_53_, _size_50_, l.loop_end_55_
	sw	x12, 0(x11)
# was:	sw	_i_53_, 0(_addr_52_)
	addi	x11, x11, 4
# was:	addi	_addr_52_, _addr_52_, 4
	addi	x12, x12, 1
# was:	addi	_i_53_, _i_53_, 1
	j	l.loop_beg_54_
l.loop_end_55_:
	lw	x20, 0(x10)
# was:	lw	_size_46_, 0(_arr_47_)
	mv	x18, x3
# was:	mv	_let_arr_45_, x3
	slli	x11, x20, 2
# was:	slli	_tmp_62_, _size_46_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_62_, _tmp_62_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_62_
	sw	x20, 0(x18)
# was:	sw	_size_46_, 0(_let_arr_45_)
	addi	x21, x18, 4
# was:	addi	_addrg_57_, _let_arr_45_, 4
	mv	x22, x0
# was:	mv	_i_58_, x0
	addi	x23, x10, 4
# was:	addi	_elem_48_, _arr_47_, 4
l.loop_beg_59_:
	bge	x22, x20, l.loop_end_60_
# was:	bge	_i_58_, _size_46_, l.loop_end_60_
	lw	x10, 0(x23)
# was:	lw	_res_49_, 0(_elem_48_)
	addi	x23, x23, 4
# was:	addi	_elem_48_, _elem_48_, 4
# 	mv	x10,_res_49_
	jal	f.readInt
# was:	jal	f.readInt, x10
# 	mv	_tmp_61_,x10
# 	mv	_res_49_,_tmp_61_
	sw	x10, 0(x21)
# was:	sw	_res_49_, 0(_addrg_57_)
	addi	x21, x21, 4
# was:	addi	_addrg_57_, _addrg_57_, 4
	addi	x22, x22, 1
# was:	addi	_i_58_, _i_58_, 1
	j	l.loop_beg_59_
l.loop_end_60_:
# 	mv	_size_68_,_let_n_32_
	bge	x19, x0, l.safe_69_
# was:	bge	_size_68_, x0, l.safe_69_
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_69_:
	mv	x14, x3
# was:	mv	_arr_65_, x3
	slli	x10, x19, 2
# was:	slli	_tmp_74_, _size_68_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_74_, _tmp_74_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_74_
	sw	x19, 0(x14)
# was:	sw	_size_68_, 0(_arr_65_)
	addi	x11, x14, 4
# was:	addi	_addr_70_, _arr_65_, 4
	mv	x10, x0
# was:	mv	_i_71_, x0
l.loop_beg_72_:
	bge	x10, x19, l.loop_end_73_
# was:	bge	_i_71_, _size_68_, l.loop_end_73_
	sw	x10, 0(x11)
# was:	sw	_i_71_, 0(_addr_70_)
	addi	x11, x11, 4
# was:	addi	_addr_70_, _addr_70_, 4
	addi	x10, x10, 1
# was:	addi	_i_71_, _i_71_, 1
	j	l.loop_beg_72_
l.loop_end_73_:
	lw	x11, 0(x14)
# was:	lw	_size_64_, 0(_arr_65_)
	mv	x10, x3
# was:	mv	_let_difs_63_, x3
	slli	x12, x11, 2
# was:	slli	_tmp_115_, _size_64_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_115_, _tmp_115_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_115_
	sw	x11, 0(x10)
# was:	sw	_size_64_, 0(_let_difs_63_)
	addi	x13, x10, 4
# was:	addi	_addrg_75_, _let_difs_63_, 4
	mv	x12, x0
# was:	mv	_i_76_, x0
	addi	x14, x14, 4
# was:	addi	_elem_66_, _arr_65_, 4
l.loop_beg_77_:
	bge	x12, x11, l.loop_end_78_
# was:	bge	_i_76_, _size_64_, l.loop_end_78_
	lw	x16, 0(x14)
# was:	lw	_res_67_, 0(_elem_66_)
	addi	x14, x14, 4
# was:	addi	_elem_66_, _elem_66_, 4
# 	mv	_eq_L_84_,_res_67_
	li	x15, 0
# was:	li	_eq_R_85_, 0
	li	x17, 0
# was:	li	_cond_83_, 0
	bne	x16, x15, l.false_86_
# was:	bne	_eq_L_84_, _eq_R_85_, l.false_86_
	li	x17, 1
# was:	li	_cond_83_, 1
l.false_86_:
	bne	x17, x0, l.then_80_
# was:	bne	_cond_83_, x0, l.then_80_
	j	l.else_81_
l.then_80_:
	li	x17, 0
# was:	li	_arr_ind_89_, 0
	addi	x16, x18, 4
# was:	addi	_arr_data_90_, _let_arr_45_, 4
	bge	x17, x0, l.nonneg_93_
# was:	bge	_arr_ind_89_, x0, l.nonneg_93_
l.error_92_:
	li	x10, 20
# was:	li	x10, 20
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_93_:
	lw	x15, 0(x18)
# was:	lw	_size_91_, 0(_let_arr_45_)
	bge	x17, x15, l.error_92_
# was:	bge	_arr_ind_89_, _size_91_, l.error_92_
	slli	x17, x17, 2
# was:	slli	_arr_ind_89_, _arr_ind_89_, 2
	add	x16, x16, x17
# was:	add	_arr_data_90_, _arr_data_90_, _arr_ind_89_
	lw	x20, 0(x16)
# was:	lw	_minus_L_87_, 0(_arr_data_90_)
# 	mv	_minus_L_95_,_let_n_32_
	li	x15, 1
# was:	li	_minus_R_96_, 1
	sub	x16, x19, x15
# was:	sub	_arr_ind_94_, _minus_L_95_, _minus_R_96_
	addi	x15, x18, 4
# was:	addi	_arr_data_97_, _let_arr_45_, 4
	bge	x16, x0, l.nonneg_100_
# was:	bge	_arr_ind_94_, x0, l.nonneg_100_
l.error_99_:
	li	x10, 20
# was:	li	x10, 20
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_100_:
	lw	x17, 0(x18)
# was:	lw	_size_98_, 0(_let_arr_45_)
	bge	x16, x17, l.error_99_
# was:	bge	_arr_ind_94_, _size_98_, l.error_99_
	slli	x16, x16, 2
# was:	slli	_arr_ind_94_, _arr_ind_94_, 2
	add	x15, x15, x16
# was:	add	_arr_data_97_, _arr_data_97_, _arr_ind_94_
	lw	x15, 0(x15)
# was:	lw	_minus_R_88_, 0(_arr_data_97_)
	sub	x16, x20, x15
# was:	sub	_fun_arg_res_79_, _minus_L_87_, _minus_R_88_
	j	l.endif_82_
l.else_81_:
	mv	x17, x16
# was:	mv	_arr_ind_103_, _res_67_
	addi	x20, x18, 4
# was:	addi	_arr_data_104_, _let_arr_45_, 4
	bge	x17, x0, l.nonneg_107_
# was:	bge	_arr_ind_103_, x0, l.nonneg_107_
l.error_106_:
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_107_:
	lw	x15, 0(x18)
# was:	lw	_size_105_, 0(_let_arr_45_)
	bge	x17, x15, l.error_106_
# was:	bge	_arr_ind_103_, _size_105_, l.error_106_
	slli	x17, x17, 2
# was:	slli	_arr_ind_103_, _arr_ind_103_, 2
	add	x20, x20, x17
# was:	add	_arr_data_104_, _arr_data_104_, _arr_ind_103_
	lw	x15, 0(x20)
# was:	lw	_minus_L_101_, 0(_arr_data_104_)
	mv	x17, x16
# was:	mv	_minus_L_109_, _res_67_
	li	x16, 1
# was:	li	_minus_R_110_, 1
	sub	x17, x17, x16
# was:	sub	_arr_ind_108_, _minus_L_109_, _minus_R_110_
	addi	x20, x18, 4
# was:	addi	_arr_data_111_, _let_arr_45_, 4
	bge	x17, x0, l.nonneg_114_
# was:	bge	_arr_ind_108_, x0, l.nonneg_114_
l.error_113_:
	li	x10, 21
# was:	li	x10, 21
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_114_:
	lw	x16, 0(x18)
# was:	lw	_size_112_, 0(_let_arr_45_)
	bge	x17, x16, l.error_113_
# was:	bge	_arr_ind_108_, _size_112_, l.error_113_
	slli	x17, x17, 2
# was:	slli	_arr_ind_108_, _arr_ind_108_, 2
	add	x20, x20, x17
# was:	add	_arr_data_111_, _arr_data_111_, _arr_ind_108_
	lw	x16, 0(x20)
# was:	lw	_minus_R_102_, 0(_arr_data_111_)
	sub	x16, x15, x16
# was:	sub	_fun_arg_res_79_, _minus_L_101_, _minus_R_102_
l.endif_82_:
# 	mv	_res_67_,_fun_arg_res_79_
	sw	x16, 0(x13)
# was:	sw	_res_67_, 0(_addrg_75_)
	addi	x13, x13, 4
# was:	addi	_addrg_75_, _addrg_75_, 4
	addi	x12, x12, 1
# was:	addi	_i_76_, _i_76_, 1
	j	l.loop_beg_77_
l.loop_end_78_:
	mv	x19, x10
# was:	mv	_arr_117_, _let_difs_63_
	lw	x18, 0(x19)
# was:	lw	_size_118_, 0(_arr_117_)
	li	x20, 0
# was:	li	_let_res_116_, 0
	addi	x19, x19, 4
# was:	addi	_arr_117_, _arr_117_, 4
	mv	x21, x0
# was:	mv	_ind_var_119_, x0
l.loop_beg_121_:
	bge	x21, x18, l.loop_end_122_
# was:	bge	_ind_var_119_, _size_118_, l.loop_end_122_
	lw	x11, 0(x19)
# was:	lw	_tmp_120_, 0(_arr_117_)
	addi	x19, x19, 4
# was:	addi	_arr_117_, _arr_117_, 4
# 	mv	_plus_L_124_,_let_res_116_
	mv	x10, x11
# was:	mv	_arg_126_, _tmp_120_
# 	mv	_arg_127_,_tmp_120_
# 	mv	x10,_arg_126_
# 	mv	x11,_arg_127_
	jal	f.mul
# was:	jal	f.mul, x10 x11
# 	mv	_plus_R_125_,x10
	add	x20, x20, x10
# was:	add	_fun_arg_res_123_, _plus_L_124_, _plus_R_125_
# 	mv	_let_res_116_,_fun_arg_res_123_
	addi	x21, x21, 1
# was:	addi	_ind_var_119_, _ind_var_119_, 1
	j	l.loop_beg_121_
l.loop_end_122_:
	mv	x18, x20
# was:	mv	_tmp_128_, _let_res_116_
# 	mv	_mainres_31_,_tmp_128_
	mv	x10, x18
# was:	mv	x10, _mainres_31_
	jal	p.putint
# was:	jal	p.putint, x10
l.endif_35_:
	mv	x10, x18
# was:	mv	x10, _mainres_31_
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