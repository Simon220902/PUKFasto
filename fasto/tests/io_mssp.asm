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
	li	x10, 8
# was:	li	_size_3_, 8
	bge	x10, x0, l.safe_4_
# was:	bge	_size_3_, x0, l.safe_4_
	li	x10, 10
# was:	li	x10, 10
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_4_:
	mv	x11, x3
# was:	mv	_let_itsp_2_, x3
	slli	x12, x10, 2
# was:	slli	_tmp_9_, _size_3_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_9_, _tmp_9_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_9_
	sw	x10, 0(x11)
# was:	sw	_size_3_, 0(_let_itsp_2_)
	addi	x12, x11, 4
# was:	addi	_addr_5_, _let_itsp_2_, 4
	mv	x13, x0
# was:	mv	_i_6_, x0
l.loop_beg_7_:
	bge	x13, x10, l.loop_end_8_
# was:	bge	_i_6_, _size_3_, l.loop_end_8_
	sw	x13, 0(x12)
# was:	sw	_i_6_, 0(_addr_5_)
	addi	x12, x12, 4
# was:	addi	_addr_5_, _addr_5_, 4
	addi	x13, x13, 1
# was:	addi	_i_6_, _i_6_, 1
	j	l.loop_beg_7_
l.loop_end_8_:
	mv	x10, x11
# was:	mv	_arr_12_, _let_itsp_2_
	lw	x21, 0(x10)
# was:	lw	_size_11_, 0(_arr_12_)
	mv	x18, x3
# was:	mv	_let_in_arr_10_, x3
	slli	x11, x21, 2
# was:	slli	_tmp_41_, _size_11_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_41_, _tmp_41_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_41_
	sw	x21, 0(x18)
# was:	sw	_size_11_, 0(_let_in_arr_10_)
	addi	x19, x18, 4
# was:	addi	_addrg_15_, _let_in_arr_10_, 4
	mv	x20, x0
# was:	mv	_i_16_, x0
	addi	x22, x10, 4
# was:	addi	_elem_13_, _arr_12_, 4
l.loop_beg_17_:
	bge	x20, x21, l.loop_end_18_
# was:	bge	_i_16_, _size_11_, l.loop_end_18_
	lw	x23, 0(x22)
# was:	lw	_res_14_, 0(_elem_13_)
	addi	x22, x22, 4
# was:	addi	_elem_13_, _elem_13_, 4
	li	x12, 17
# was:	li	_size_22_, 17
	mv	x11, x3
# was:	mv	_tmp_21_, x3
	addi	x10, x12, 3
# was:	addi	_tmp_25_, _size_22_, 3
	andi	x10, x10, -4
# was:	andi	_tmp_25_, _tmp_25_, -4
	addi	x10, x10, 4
# was:	addi	_tmp_25_, _tmp_25_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_25_
	sw	x12, 0(x11)
# was:	sw	_size_22_, 0(_tmp_21_)
	addi	x12, x11, 4
# was:	addi	_addr_23_, _tmp_21_, 4
	li	x10, 73
# was:	li	_tmp_24_, 73
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 110
# was:	li	_tmp_24_, 110
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 116
# was:	li	_tmp_24_, 116
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 114
# was:	li	_tmp_24_, 114
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 111
# was:	li	_tmp_24_, 111
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 100
# was:	li	_tmp_24_, 100
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 117
# was:	li	_tmp_24_, 117
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 99
# was:	li	_tmp_24_, 99
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 101
# was:	li	_tmp_24_, 101
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 32
# was:	li	_tmp_24_, 32
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 110
# was:	li	_tmp_24_, 110
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 117
# was:	li	_tmp_24_, 117
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 109
# was:	li	_tmp_24_, 109
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 98
# was:	li	_tmp_24_, 98
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 101
# was:	li	_tmp_24_, 101
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 114
# was:	li	_tmp_24_, 114
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
	li	x10, 32
# was:	li	_tmp_24_, 32
	sb	x10, 0(x12)
# was:	sb	_tmp_24_, 0(_addr_23_)
	addi	x12, x12, 1
# was:	addi	_addr_23_, _addr_23_, 1
# 	mv	_let_t_20_,_tmp_21_
	mv	x10, x11
# was:	mv	x10, _tmp_21_
	jal	p.putstring
# was:	jal	p.putstring, x10
# 	mv	_tmp_27_,_res_14_
	mv	x10, x23
# was:	mv	_let_t__26_, _tmp_27_
# 	mv	x10,_let_t__26_
	jal	p.putint
# was:	jal	p.putint, x10
	li	x11, 2
# was:	li	_size_30_, 2
	mv	x10, x3
# was:	mv	_tmp_29_, x3
	addi	x12, x11, 3
# was:	addi	_tmp_33_, _size_30_, 3
	andi	x12, x12, -4
# was:	andi	_tmp_33_, _tmp_33_, -4
	addi	x12, x12, 4
# was:	addi	_tmp_33_, _tmp_33_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_33_
	sw	x11, 0(x10)
# was:	sw	_size_30_, 0(_tmp_29_)
	addi	x11, x10, 4
# was:	addi	_addr_31_, _tmp_29_, 4
	li	x12, 58
# was:	li	_tmp_32_, 58
	sb	x12, 0(x11)
# was:	sb	_tmp_32_, 0(_addr_31_)
	addi	x11, x11, 1
# was:	addi	_addr_31_, _addr_31_, 1
	li	x12, 32
# was:	li	_tmp_32_, 32
	sb	x12, 0(x11)
# was:	sb	_tmp_32_, 0(_addr_31_)
	addi	x11, x11, 1
# was:	addi	_addr_31_, _addr_31_, 1
# 	mv	_let_t___28_,_tmp_29_
# 	mv	x10,_tmp_29_
	jal	p.putstring
# was:	jal	p.putstring, x10
	jal	p.getint
# was:	jal	p.getint, 
	mv	x23, x10
# was:	mv	_let_m_34_, x10
	li	x10, 1
# was:	li	_size_37_, 1
	mv	x11, x3
# was:	mv	_tmp_36_, x3
	addi	x12, x10, 3
# was:	addi	_tmp_40_, _size_37_, 3
	andi	x12, x12, -4
# was:	andi	_tmp_40_, _tmp_40_, -4
	addi	x12, x12, 4
# was:	addi	_tmp_40_, _tmp_40_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_40_
	sw	x10, 0(x11)
# was:	sw	_size_37_, 0(_tmp_36_)
	addi	x12, x11, 4
# was:	addi	_addr_38_, _tmp_36_, 4
	li	x10, 10
# was:	li	_tmp_39_, 10
	sb	x10, 0(x12)
# was:	sb	_tmp_39_, 0(_addr_38_)
	addi	x12, x12, 1
# was:	addi	_addr_38_, _addr_38_, 1
# 	mv	_let_t____35_,_tmp_36_
	mv	x10, x11
# was:	mv	x10, _tmp_36_
	jal	p.putstring
# was:	jal	p.putstring, x10
# 	mv	_fun_arg_res_19_,_let_m_34_
# 	mv	_res_14_,_fun_arg_res_19_
	sw	x23, 0(x19)
# was:	sw	_res_14_, 0(_addrg_15_)
	addi	x19, x19, 4
# was:	addi	_addrg_15_, _addrg_15_, 4
	addi	x20, x20, 1
# was:	addi	_i_16_, _i_16_, 1
	j	l.loop_beg_17_
l.loop_end_18_:
# 	mv	_arr_44_,_let_in_arr_10_
	lw	x13, 0(x18)
# was:	lw	_size_43_, 0(_arr_44_)
	mv	x16, x3
# was:	mv	_let_map_arr_42_, x3
	slli	x10, x13, 2
# was:	slli	_tmp_64_, _size_43_, 2
	addi	x10, x10, 4
# was:	addi	_tmp_64_, _tmp_64_, 4
	add	x3, x3, x10
# was:	add	x3, x3, _tmp_64_
	sw	x13, 0(x16)
# was:	sw	_size_43_, 0(_let_map_arr_42_)
	addi	x15, x16, 4
# was:	addi	_addrg_47_, _let_map_arr_42_, 4
	mv	x14, x0
# was:	mv	_i_48_, x0
	addi	x17, x18, 4
# was:	addi	_elem_45_, _arr_44_, 4
l.loop_beg_49_:
	bge	x14, x13, l.loop_end_50_
# was:	bge	_i_48_, _size_43_, l.loop_end_50_
	lw	x12, 0(x17)
# was:	lw	_res_46_, 0(_elem_45_)
	addi	x17, x17, 4
# was:	addi	_elem_45_, _elem_45_, 4
# 	mv	_let_x_52_,_res_46_
# 	mv	_lt_L_58_,_let_x_52_
	li	x10, 0
# was:	li	_lt_R_59_, 0
	slt	x10, x12, x10
# was:	slt	_cond_57_, _lt_L_58_, _lt_R_59_
	bne	x10, x0, l.then_54_
# was:	bne	_cond_57_, x0, l.then_54_
	j	l.else_55_
l.then_54_:
	li	x11, 0
# was:	li	_let_xm_53_, 0
	j	l.endif_56_
l.else_55_:
	mv	x11, x12
# was:	mv	_let_xm_53_, _let_x_52_
l.endif_56_:
	li	x10, 4
# was:	li	_size_60_, 4
	mv	x18, x3
# was:	mv	_fun_arg_res_51_, x3
	slli	x19, x10, 2
# was:	slli	_tmp_63_, _size_60_, 2
	addi	x19, x19, 4
# was:	addi	_tmp_63_, _tmp_63_, 4
	add	x3, x3, x19
# was:	add	x3, x3, _tmp_63_
	sw	x10, 0(x18)
# was:	sw	_size_60_, 0(_fun_arg_res_51_)
	addi	x10, x18, 4
# was:	addi	_addr_61_, _fun_arg_res_51_, 4
# 	mv	_tmp_62_,_let_xm_53_
	sw	x11, 0(x10)
# was:	sw	_tmp_62_, 0(_addr_61_)
	addi	x10, x10, 4
# was:	addi	_addr_61_, _addr_61_, 4
# 	mv	_tmp_62_,_let_xm_53_
	sw	x11, 0(x10)
# was:	sw	_tmp_62_, 0(_addr_61_)
	addi	x10, x10, 4
# was:	addi	_addr_61_, _addr_61_, 4
# 	mv	_tmp_62_,_let_xm_53_
	sw	x11, 0(x10)
# was:	sw	_tmp_62_, 0(_addr_61_)
	addi	x10, x10, 4
# was:	addi	_addr_61_, _addr_61_, 4
	mv	x11, x12
# was:	mv	_tmp_62_, _let_x_52_
	sw	x11, 0(x10)
# was:	sw	_tmp_62_, 0(_addr_61_)
	addi	x10, x10, 4
# was:	addi	_addr_61_, _addr_61_, 4
	mv	x12, x18
# was:	mv	_res_46_, _fun_arg_res_51_
	sw	x12, 0(x15)
# was:	sw	_res_46_, 0(_addrg_47_)
	addi	x15, x15, 4
# was:	addi	_addrg_47_, _addrg_47_, 4
	addi	x14, x14, 1
# was:	addi	_i_48_, _i_48_, 1
	j	l.loop_beg_49_
l.loop_end_50_:
	mv	x10, x16
# was:	mv	_arr_66_, _let_map_arr_42_
	lw	x11, 0(x10)
# was:	lw	_size_67_, 0(_arr_66_)
	li	x12, 4
# was:	li	_size_72_, 4
	mv	x18, x3
# was:	mv	_let_arr_65_, x3
	slli	x13, x12, 2
# was:	slli	_tmp_75_, _size_72_, 2
	addi	x13, x13, 4
# was:	addi	_tmp_75_, _tmp_75_, 4
	add	x3, x3, x13
# was:	add	x3, x3, _tmp_75_
	sw	x12, 0(x18)
# was:	sw	_size_72_, 0(_let_arr_65_)
	addi	x12, x18, 4
# was:	addi	_addr_73_, _let_arr_65_, 4
	li	x13, 0
# was:	li	_tmp_74_, 0
	sw	x13, 0(x12)
# was:	sw	_tmp_74_, 0(_addr_73_)
	addi	x12, x12, 4
# was:	addi	_addr_73_, _addr_73_, 4
	li	x13, 0
# was:	li	_tmp_74_, 0
	sw	x13, 0(x12)
# was:	sw	_tmp_74_, 0(_addr_73_)
	addi	x12, x12, 4
# was:	addi	_addr_73_, _addr_73_, 4
	li	x13, 0
# was:	li	_tmp_74_, 0
	sw	x13, 0(x12)
# was:	sw	_tmp_74_, 0(_addr_73_)
	addi	x12, x12, 4
# was:	addi	_addr_73_, _addr_73_, 4
	li	x13, 0
# was:	li	_tmp_74_, 0
	sw	x13, 0(x12)
# was:	sw	_tmp_74_, 0(_addr_73_)
	addi	x12, x12, 4
# was:	addi	_addr_73_, _addr_73_, 4
	addi	x10, x10, 4
# was:	addi	_arr_66_, _arr_66_, 4
	mv	x12, x0
# was:	mv	_ind_var_68_, x0
l.loop_beg_70_:
	bge	x12, x11, l.loop_end_71_
# was:	bge	_ind_var_68_, _size_67_, l.loop_end_71_
	lw	x14, 0(x10)
# was:	lw	_tmp_69_, 0(_arr_66_)
	addi	x10, x10, 4
# was:	addi	_arr_66_, _arr_66_, 4
	li	x13, 0
# was:	li	_arr_ind_78_, 0
	addi	x15, x18, 4
# was:	addi	_arr_data_79_, _let_arr_65_, 4
	bge	x13, x0, l.nonneg_82_
# was:	bge	_arr_ind_78_, x0, l.nonneg_82_
l.error_81_:
	li	x10, 28
# was:	li	x10, 28
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_82_:
	lw	x16, 0(x18)
# was:	lw	_size_80_, 0(_let_arr_65_)
	bge	x13, x16, l.error_81_
# was:	bge	_arr_ind_78_, _size_80_, l.error_81_
	slli	x13, x13, 2
# was:	slli	_arr_ind_78_, _arr_ind_78_, 2
	add	x15, x15, x13
# was:	add	_arr_data_79_, _arr_data_79_, _arr_ind_78_
	lw	x15, 0(x15)
# was:	lw	_let_x_I16_77_, 0(_arr_data_79_)
	li	x16, 0
# was:	li	_arr_ind_84_, 0
	addi	x13, x14, 4
# was:	addi	_arr_data_85_, _tmp_69_, 4
	bge	x16, x0, l.nonneg_88_
# was:	bge	_arr_ind_84_, x0, l.nonneg_88_
l.error_87_:
	li	x10, 28
# was:	li	x10, 28
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_88_:
	lw	x17, 0(x14)
# was:	lw	_size_86_, 0(_tmp_69_)
	bge	x16, x17, l.error_87_
# was:	bge	_arr_ind_84_, _size_86_, l.error_87_
	slli	x16, x16, 2
# was:	slli	_arr_ind_84_, _arr_ind_84_, 2
	add	x13, x13, x16
# was:	add	_arr_data_85_, _arr_data_85_, _arr_ind_84_
	lw	x13, 0(x13)
# was:	lw	_let_y_I16_83_, 0(_arr_data_85_)
# 	mv	_lt_L_94_,_let_x_I16_77_
# 	mv	_lt_R_95_,_let_y_I16_83_
	slt	x16, x15, x13
# was:	slt	_cond_93_, _lt_L_94_, _lt_R_95_
	bne	x16, x0, l.then_90_
# was:	bne	_cond_93_, x0, l.then_90_
	j	l.else_91_
l.then_90_:
	mv	x15, x13
# was:	mv	_let_x_I15_89_, _let_y_I16_83_
	j	l.endif_92_
l.else_91_:
# 	mv	_let_x_I15_89_,_let_x_I16_77_
l.endif_92_:
	li	x16, 2
# was:	li	_arr_ind_99_, 2
	addi	x13, x18, 4
# was:	addi	_arr_data_100_, _let_arr_65_, 4
	bge	x16, x0, l.nonneg_103_
# was:	bge	_arr_ind_99_, x0, l.nonneg_103_
l.error_102_:
	li	x10, 28
# was:	li	x10, 28
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_103_:
	lw	x17, 0(x18)
# was:	lw	_size_101_, 0(_let_arr_65_)
	bge	x16, x17, l.error_102_
# was:	bge	_arr_ind_99_, _size_101_, l.error_102_
	slli	x16, x16, 2
# was:	slli	_arr_ind_99_, _arr_ind_99_, 2
	add	x13, x13, x16
# was:	add	_arr_data_100_, _arr_data_100_, _arr_ind_99_
	lw	x16, 0(x13)
# was:	lw	_plus_L_97_, 0(_arr_data_100_)
	li	x19, 1
# was:	li	_arr_ind_104_, 1
	addi	x13, x14, 4
# was:	addi	_arr_data_105_, _tmp_69_, 4
	bge	x19, x0, l.nonneg_108_
# was:	bge	_arr_ind_104_, x0, l.nonneg_108_
l.error_107_:
	li	x10, 28
# was:	li	x10, 28
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_108_:
	lw	x17, 0(x14)
# was:	lw	_size_106_, 0(_tmp_69_)
	bge	x19, x17, l.error_107_
# was:	bge	_arr_ind_104_, _size_106_, l.error_107_
	slli	x19, x19, 2
# was:	slli	_arr_ind_104_, _arr_ind_104_, 2
	add	x13, x13, x19
# was:	add	_arr_data_105_, _arr_data_105_, _arr_ind_104_
	lw	x13, 0(x13)
# was:	lw	_plus_R_98_, 0(_arr_data_105_)
	add	x13, x16, x13
# was:	add	_let_y_I15_96_, _plus_L_97_, _plus_R_98_
# 	mv	_lt_L_114_,_let_x_I15_89_
# 	mv	_lt_R_115_,_let_y_I15_96_
	slt	x16, x15, x13
# was:	slt	_cond_113_, _lt_L_114_, _lt_R_115_
	bne	x16, x0, l.then_110_
# was:	bne	_cond_113_, x0, l.then_110_
	j	l.else_111_
l.then_110_:
# 	mv	_let_mss_109_,_let_y_I15_96_
	j	l.endif_112_
l.else_111_:
	mv	x13, x15
# was:	mv	_let_mss_109_, _let_x_I15_89_
l.endif_112_:
	li	x17, 1
# was:	li	_arr_ind_117_, 1
	addi	x15, x18, 4
# was:	addi	_arr_data_118_, _let_arr_65_, 4
	bge	x17, x0, l.nonneg_121_
# was:	bge	_arr_ind_117_, x0, l.nonneg_121_
l.error_120_:
	li	x10, 29
# was:	li	x10, 29
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_121_:
	lw	x16, 0(x18)
# was:	lw	_size_119_, 0(_let_arr_65_)
	bge	x17, x16, l.error_120_
# was:	bge	_arr_ind_117_, _size_119_, l.error_120_
	slli	x17, x17, 2
# was:	slli	_arr_ind_117_, _arr_ind_117_, 2
	add	x15, x15, x17
# was:	add	_arr_data_118_, _arr_data_118_, _arr_ind_117_
	lw	x15, 0(x15)
# was:	lw	_let_x_I17_116_, 0(_arr_data_118_)
	li	x16, 3
# was:	li	_arr_ind_125_, 3
	addi	x19, x18, 4
# was:	addi	_arr_data_126_, _let_arr_65_, 4
	bge	x16, x0, l.nonneg_129_
# was:	bge	_arr_ind_125_, x0, l.nonneg_129_
l.error_128_:
	li	x10, 29
# was:	li	x10, 29
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_129_:
	lw	x17, 0(x18)
# was:	lw	_size_127_, 0(_let_arr_65_)
	bge	x16, x17, l.error_128_
# was:	bge	_arr_ind_125_, _size_127_, l.error_128_
	slli	x16, x16, 2
# was:	slli	_arr_ind_125_, _arr_ind_125_, 2
	add	x19, x19, x16
# was:	add	_arr_data_126_, _arr_data_126_, _arr_ind_125_
	lw	x16, 0(x19)
# was:	lw	_plus_L_123_, 0(_arr_data_126_)
	li	x19, 1
# was:	li	_arr_ind_130_, 1
	addi	x17, x14, 4
# was:	addi	_arr_data_131_, _tmp_69_, 4
	bge	x19, x0, l.nonneg_134_
# was:	bge	_arr_ind_130_, x0, l.nonneg_134_
l.error_133_:
	li	x10, 29
# was:	li	x10, 29
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_134_:
	lw	x20, 0(x14)
# was:	lw	_size_132_, 0(_tmp_69_)
	bge	x19, x20, l.error_133_
# was:	bge	_arr_ind_130_, _size_132_, l.error_133_
	slli	x19, x19, 2
# was:	slli	_arr_ind_130_, _arr_ind_130_, 2
	add	x17, x17, x19
# was:	add	_arr_data_131_, _arr_data_131_, _arr_ind_130_
	lw	x17, 0(x17)
# was:	lw	_plus_R_124_, 0(_arr_data_131_)
	add	x19, x16, x17
# was:	add	_let_y_I17_122_, _plus_L_123_, _plus_R_124_
# 	mv	_lt_L_140_,_let_x_I17_116_
# 	mv	_lt_R_141_,_let_y_I17_122_
	slt	x16, x15, x19
# was:	slt	_cond_139_, _lt_L_140_, _lt_R_141_
	bne	x16, x0, l.then_136_
# was:	bne	_cond_139_, x0, l.then_136_
	j	l.else_137_
l.then_136_:
# 	mv	_let_mis_135_,_let_y_I17_122_
	j	l.endif_138_
l.else_137_:
	mv	x19, x15
# was:	mv	_let_mis_135_, _let_x_I17_116_
l.endif_138_:
	li	x15, 2
# was:	li	_arr_ind_145_, 2
	addi	x16, x18, 4
# was:	addi	_arr_data_146_, _let_arr_65_, 4
	bge	x15, x0, l.nonneg_149_
# was:	bge	_arr_ind_145_, x0, l.nonneg_149_
l.error_148_:
	li	x10, 30
# was:	li	x10, 30
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_149_:
	lw	x17, 0(x18)
# was:	lw	_size_147_, 0(_let_arr_65_)
	bge	x15, x17, l.error_148_
# was:	bge	_arr_ind_145_, _size_147_, l.error_148_
	slli	x15, x15, 2
# was:	slli	_arr_ind_145_, _arr_ind_145_, 2
	add	x16, x16, x15
# was:	add	_arr_data_146_, _arr_data_146_, _arr_ind_145_
	lw	x16, 0(x16)
# was:	lw	_plus_L_143_, 0(_arr_data_146_)
	li	x15, 3
# was:	li	_arr_ind_150_, 3
	addi	x20, x14, 4
# was:	addi	_arr_data_151_, _tmp_69_, 4
	bge	x15, x0, l.nonneg_154_
# was:	bge	_arr_ind_150_, x0, l.nonneg_154_
l.error_153_:
	li	x10, 30
# was:	li	x10, 30
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_154_:
	lw	x17, 0(x14)
# was:	lw	_size_152_, 0(_tmp_69_)
	bge	x15, x17, l.error_153_
# was:	bge	_arr_ind_150_, _size_152_, l.error_153_
	slli	x15, x15, 2
# was:	slli	_arr_ind_150_, _arr_ind_150_, 2
	add	x20, x20, x15
# was:	add	_arr_data_151_, _arr_data_151_, _arr_ind_150_
	lw	x15, 0(x20)
# was:	lw	_plus_R_144_, 0(_arr_data_151_)
	add	x16, x16, x15
# was:	add	_let_x_I18_142_, _plus_L_143_, _plus_R_144_
	li	x15, 2
# was:	li	_arr_ind_156_, 2
	addi	x20, x14, 4
# was:	addi	_arr_data_157_, _tmp_69_, 4
	bge	x15, x0, l.nonneg_160_
# was:	bge	_arr_ind_156_, x0, l.nonneg_160_
l.error_159_:
	li	x10, 30
# was:	li	x10, 30
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_160_:
	lw	x17, 0(x14)
# was:	lw	_size_158_, 0(_tmp_69_)
	bge	x15, x17, l.error_159_
# was:	bge	_arr_ind_156_, _size_158_, l.error_159_
	slli	x15, x15, 2
# was:	slli	_arr_ind_156_, _arr_ind_156_, 2
	add	x20, x20, x15
# was:	add	_arr_data_157_, _arr_data_157_, _arr_ind_156_
	lw	x15, 0(x20)
# was:	lw	_let_y_I18_155_, 0(_arr_data_157_)
# 	mv	_lt_L_166_,_let_x_I18_142_
# 	mv	_lt_R_167_,_let_y_I18_155_
	slt	x17, x16, x15
# was:	slt	_cond_165_, _lt_L_166_, _lt_R_167_
	bne	x17, x0, l.then_162_
# was:	bne	_cond_165_, x0, l.then_162_
	j	l.else_163_
l.then_162_:
	mv	x16, x15
# was:	mv	_let_mcs_161_, _let_y_I18_155_
	j	l.endif_164_
l.else_163_:
# 	mv	_let_mcs_161_,_let_x_I18_142_
l.endif_164_:
	li	x17, 3
# was:	li	_arr_ind_171_, 3
	addi	x15, x18, 4
# was:	addi	_arr_data_172_, _let_arr_65_, 4
	bge	x17, x0, l.nonneg_175_
# was:	bge	_arr_ind_171_, x0, l.nonneg_175_
l.error_174_:
	li	x10, 31
# was:	li	x10, 31
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_175_:
	lw	x18, 0(x18)
# was:	lw	_size_173_, 0(_let_arr_65_)
	bge	x17, x18, l.error_174_
# was:	bge	_arr_ind_171_, _size_173_, l.error_174_
	slli	x17, x17, 2
# was:	slli	_arr_ind_171_, _arr_ind_171_, 2
	add	x15, x15, x17
# was:	add	_arr_data_172_, _arr_data_172_, _arr_ind_171_
	lw	x18, 0(x15)
# was:	lw	_plus_L_169_, 0(_arr_data_172_)
	li	x17, 3
# was:	li	_arr_ind_176_, 3
	addi	x15, x14, 4
# was:	addi	_arr_data_177_, _tmp_69_, 4
	bge	x17, x0, l.nonneg_180_
# was:	bge	_arr_ind_176_, x0, l.nonneg_180_
l.error_179_:
	li	x10, 31
# was:	li	x10, 31
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_180_:
	lw	x14, 0(x14)
# was:	lw	_size_178_, 0(_tmp_69_)
	bge	x17, x14, l.error_179_
# was:	bge	_arr_ind_176_, _size_178_, l.error_179_
	slli	x17, x17, 2
# was:	slli	_arr_ind_176_, _arr_ind_176_, 2
	add	x15, x15, x17
# was:	add	_arr_data_177_, _arr_data_177_, _arr_ind_176_
	lw	x14, 0(x15)
# was:	lw	_plus_R_170_, 0(_arr_data_177_)
	add	x14, x18, x14
# was:	add	_let_ts_168_, _plus_L_169_, _plus_R_170_
	li	x17, 4
# was:	li	_size_181_, 4
	mv	x18, x3
# was:	mv	_fun_arg_res_76_, x3
	slli	x15, x17, 2
# was:	slli	_tmp_184_, _size_181_, 2
	addi	x15, x15, 4
# was:	addi	_tmp_184_, _tmp_184_, 4
	add	x3, x3, x15
# was:	add	x3, x3, _tmp_184_
	sw	x17, 0(x18)
# was:	sw	_size_181_, 0(_fun_arg_res_76_)
	addi	x15, x18, 4
# was:	addi	_addr_182_, _fun_arg_res_76_, 4
# 	mv	_tmp_183_,_let_mss_109_
	sw	x13, 0(x15)
# was:	sw	_tmp_183_, 0(_addr_182_)
	addi	x15, x15, 4
# was:	addi	_addr_182_, _addr_182_, 4
	mv	x13, x19
# was:	mv	_tmp_183_, _let_mis_135_
	sw	x13, 0(x15)
# was:	sw	_tmp_183_, 0(_addr_182_)
	addi	x15, x15, 4
# was:	addi	_addr_182_, _addr_182_, 4
	mv	x13, x16
# was:	mv	_tmp_183_, _let_mcs_161_
	sw	x13, 0(x15)
# was:	sw	_tmp_183_, 0(_addr_182_)
	addi	x15, x15, 4
# was:	addi	_addr_182_, _addr_182_, 4
	mv	x13, x14
# was:	mv	_tmp_183_, _let_ts_168_
	sw	x13, 0(x15)
# was:	sw	_tmp_183_, 0(_addr_182_)
	addi	x15, x15, 4
# was:	addi	_addr_182_, _addr_182_, 4
# 	mv	_let_arr_65_,_fun_arg_res_76_
	addi	x12, x12, 1
# was:	addi	_ind_var_68_, _ind_var_68_, 1
	j	l.loop_beg_70_
l.loop_end_71_:
	li	x11, 18
# was:	li	_size_187_, 18
	mv	x10, x3
# was:	mv	_tmp_186_, x3
	addi	x12, x11, 3
# was:	addi	_tmp_190_, _size_187_, 3
	andi	x12, x12, -4
# was:	andi	_tmp_190_, _tmp_190_, -4
	addi	x12, x12, 4
# was:	addi	_tmp_190_, _tmp_190_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_190_
	sw	x11, 0(x10)
# was:	sw	_size_187_, 0(_tmp_186_)
	addi	x12, x10, 4
# was:	addi	_addr_188_, _tmp_186_, 4
	li	x11, 10
# was:	li	_tmp_189_, 10
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 10
# was:	li	_tmp_189_, 10
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 77
# was:	li	_tmp_189_, 77
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 83
# was:	li	_tmp_189_, 83
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 83
# was:	li	_tmp_189_, 83
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 80
# was:	li	_tmp_189_, 80
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 32
# was:	li	_tmp_189_, 32
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 114
# was:	li	_tmp_189_, 114
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 101
# was:	li	_tmp_189_, 101
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 115
# was:	li	_tmp_189_, 115
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 117
# was:	li	_tmp_189_, 117
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 108
# was:	li	_tmp_189_, 108
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 116
# was:	li	_tmp_189_, 116
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 32
# was:	li	_tmp_189_, 32
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 105
# was:	li	_tmp_189_, 105
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 115
# was:	li	_tmp_189_, 115
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 58
# was:	li	_tmp_189_, 58
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
	li	x11, 32
# was:	li	_tmp_189_, 32
	sb	x11, 0(x12)
# was:	sb	_tmp_189_, 0(_addr_188_)
	addi	x12, x12, 1
# was:	addi	_addr_188_, _addr_188_, 1
# 	mv	_let_t_185_,_tmp_186_
# 	mv	x10,_tmp_186_
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x11, 0
# was:	li	_arr_ind_192_, 0
	addi	x10, x18, 4
# was:	addi	_arr_data_193_, _let_arr_65_, 4
	bge	x11, x0, l.nonneg_196_
# was:	bge	_arr_ind_192_, x0, l.nonneg_196_
l.error_195_:
	li	x10, 44
# was:	li	x10, 44
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_196_:
	lw	x12, 0(x18)
# was:	lw	_size_194_, 0(_let_arr_65_)
	bge	x11, x12, l.error_195_
# was:	bge	_arr_ind_192_, _size_194_, l.error_195_
	slli	x11, x11, 2
# was:	slli	_arr_ind_192_, _arr_ind_192_, 2
	add	x10, x10, x11
# was:	add	_arr_data_193_, _arr_data_193_, _arr_ind_192_
	lw	x18, 0(x10)
# was:	lw	_tmp_191_, 0(_arr_data_193_)
# 	mv	_mainres_1_,_tmp_191_
	mv	x10, x18
# was:	mv	x10, _mainres_1_
	jal	p.putint
# was:	jal	p.putint, x10
	mv	x10, x18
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