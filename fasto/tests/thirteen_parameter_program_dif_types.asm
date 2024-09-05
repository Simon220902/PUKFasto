	.text	0x00400000
	la	x3, d.heap
	jal	f.main
	jal	p.stop
# User functions
# Function add
f.add:
	sw	x1, -4(x2)
	addi	x2, x2, -4
	addi	x2, x2, 4
# was:	addi	x2, x2, 4
# 	mv	_param_a_1_,x10
# 	mv	_param_b_2_,x11
	addi	x2, x2, -4
# was:	addi	x2, x2, -4
# 	mv	_plus_L_4_,_param_a_1_
# 	mv	_plus_R_5_,_param_b_2_
	add	x10, x10, x11
# was:	add	_addres_3_, _plus_L_4_, _plus_R_5_
# 	mv	x10,_addres_3_
	addi	x2, x2, 4
	lw	x1, -4(x2)
	jr	x1
# Function thirteen_parameter_func
f.thirteen_parameter_func:
	sw	x1, -4(x2)
	sw	x30, -56(x2)
	sw	x29, -52(x2)
	sw	x28, -48(x2)
	sw	x27, -44(x2)
	sw	x26, -40(x2)
	sw	x25, -36(x2)
	sw	x24, -32(x2)
	sw	x23, -28(x2)
	sw	x22, -24(x2)
	sw	x21, -20(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -56
	addi	x2, x2, 56
# was:	addi	x2, x2, 56
# 	mv	_param_a1_6_,x10
# 	mv	_param_a2_7_,x11
# 	mv	_param_a3_8_,x12
# 	mv	_param_a4_9_,x13
# 	mv	_param_a5_10_,x14
# 	mv	_param_a6_11_,x15
# 	mv	_param_a7_12_,x16
	mv	x19, x17
# was:	mv	_param_a8_13_, x17
	lw	x17, 0(x2)
# was:	lw	_param_a9_14_, 0(x2)
	lw	x21, 4(x2)
# was:	lw	_param_a10_15_, 4(x2)
	lw	x25, 8(x2)
# was:	lw	_param_a11_16_, 8(x2)
	lw	x23, 12(x2)
# was:	lw	_param_a12_17_, 12(x2)
	lw	x18, 16(x2)
# was:	lw	_param_a13_18_, 16(x2)
	addi	x2, x2, -56
# was:	addi	x2, x2, -56
# 	mv	_plus_L_33_,_param_a1_6_
# 	mv	_plus_R_34_,_param_a2_7_
	add	x10, x10, x11
# was:	add	_plus_L_31_, _plus_L_33_, _plus_R_34_
# 	mv	_plus_R_32_,_param_a3_8_
	add	x10, x10, x12
# was:	add	_plus_L_29_, _plus_L_31_, _plus_R_32_
# 	mv	_plus_R_30_,_param_a4_9_
	add	x10, x10, x13
# was:	add	_plus_L_27_, _plus_L_29_, _plus_R_30_
# 	mv	_plus_R_28_,_param_a5_10_
	add	x10, x10, x14
# was:	add	_plus_L_25_, _plus_L_27_, _plus_R_28_
# 	mv	_plus_R_26_,_param_a6_11_
	add	x10, x10, x15
# was:	add	_plus_L_23_, _plus_L_25_, _plus_R_26_
# 	mv	_plus_R_24_,_param_a7_12_
	add	x10, x10, x16
# was:	add	_plus_L_21_, _plus_L_23_, _plus_R_24_
# 	mv	_plus_R_22_,_param_a8_13_
	add	x19, x10, x19
# was:	add	_let_r1_20_, _plus_L_21_, _plus_R_22_
	mv	x10, x17
# was:	mv	_arg_36_, _param_a9_14_
# 	mv	x10,_arg_36_
	jal	f.ord
# was:	jal	f.ord, x10
	mv	x20, x10
# was:	mv	_let_r2_35_, x10
# 	mv	_cond_41_,_param_a10_15_
	bne	x21, x0, l.then_38_
# was:	bne	_cond_41_, x0, l.then_38_
	j	l.else_39_
l.then_38_:
	li	x21, 1
# was:	li	_let_r3_37_, 1
	j	l.endif_40_
l.else_39_:
	li	x21, 0
# was:	li	_let_r3_37_, 0
l.endif_40_:
# 	mv	_arr_43_,_param_a11_16_
	lw	x26, 0(x25)
# was:	lw	_size_44_, 0(_arr_43_)
	li	x22, 0
# was:	li	_let_r4_42_, 0
	addi	x25, x25, 4
# was:	addi	_arr_43_, _arr_43_, 4
	mv	x24, x0
# was:	mv	_ind_var_45_, x0
l.loop_beg_47_:
	bge	x24, x26, l.loop_end_48_
# was:	bge	_ind_var_45_, _size_44_, l.loop_end_48_
	lw	x11, 0(x25)
# was:	lw	_tmp_46_, 0(_arr_43_)
	addi	x25, x25, 4
# was:	addi	_arr_43_, _arr_43_, 4
	mv	x10, x22
# was:	mv	x10, _let_r4_42_
# 	mv	x11,_tmp_46_
	jal	f.add
# was:	jal	f.add, x10 x11
# 	mv	_tmp_49_,x10
	mv	x22, x10
# was:	mv	_let_r4_42_, _tmp_49_
	addi	x24, x24, 1
# was:	addi	_ind_var_45_, _ind_var_45_, 1
	j	l.loop_beg_47_
l.loop_end_48_:
	mv	x10, x23
# was:	mv	_arr_58_, _param_a12_17_
	lw	x24, 0(x10)
# was:	lw	_size_57_, 0(_arr_58_)
	mv	x23, x3
# was:	mv	_arr_51_, x3
	slli	x11, x24, 2
# was:	slli	_tmp_73_, _size_57_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_73_, _tmp_73_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_73_
	sw	x24, 0(x23)
# was:	sw	_size_57_, 0(_arr_51_)
	addi	x25, x23, 4
# was:	addi	_addrg_61_, _arr_51_, 4
	mv	x26, x0
# was:	mv	_i_62_, x0
	addi	x27, x10, 4
# was:	addi	_elem_59_, _arr_58_, 4
l.loop_beg_63_:
	bge	x26, x24, l.loop_end_64_
# was:	bge	_i_62_, _size_57_, l.loop_end_64_
	lw	x10, 0(x27)
# was:	lw	_res_60_, 0(_elem_59_)
	addi	x27, x27, 4
# was:	addi	_elem_59_, _elem_59_, 4
	mv	x29, x10
# was:	mv	_arr_66_, _res_60_
	lw	x30, 0(x29)
# was:	lw	_size_67_, 0(_arr_66_)
	li	x10, 0
# was:	li	_fun_arg_res_65_, 0
	addi	x29, x29, 4
# was:	addi	_arr_66_, _arr_66_, 4
	mv	x28, x0
# was:	mv	_ind_var_68_, x0
l.loop_beg_70_:
	bge	x28, x30, l.loop_end_71_
# was:	bge	_ind_var_68_, _size_67_, l.loop_end_71_
	lw	x11, 0(x29)
# was:	lw	_tmp_69_, 0(_arr_66_)
	addi	x29, x29, 4
# was:	addi	_arr_66_, _arr_66_, 4
# 	mv	x10,_fun_arg_res_65_
# 	mv	x11,_tmp_69_
	jal	f.add
# was:	jal	f.add, x10 x11
# 	mv	_tmp_72_,x10
# 	mv	_fun_arg_res_65_,_tmp_72_
	addi	x28, x28, 1
# was:	addi	_ind_var_68_, _ind_var_68_, 1
	j	l.loop_beg_70_
l.loop_end_71_:
# 	mv	_res_60_,_fun_arg_res_65_
	sw	x10, 0(x25)
# was:	sw	_res_60_, 0(_addrg_61_)
	addi	x25, x25, 4
# was:	addi	_addrg_61_, _addrg_61_, 4
	addi	x26, x26, 1
# was:	addi	_i_62_, _i_62_, 1
	j	l.loop_beg_63_
l.loop_end_64_:
	lw	x25, 0(x23)
# was:	lw	_size_52_, 0(_arr_51_)
	li	x24, 0
# was:	li	_let_r5_50_, 0
	addi	x23, x23, 4
# was:	addi	_arr_51_, _arr_51_, 4
	mv	x26, x0
# was:	mv	_ind_var_53_, x0
l.loop_beg_55_:
	bge	x26, x25, l.loop_end_56_
# was:	bge	_ind_var_53_, _size_52_, l.loop_end_56_
	lw	x11, 0(x23)
# was:	lw	_tmp_54_, 0(_arr_51_)
	addi	x23, x23, 4
# was:	addi	_arr_51_, _arr_51_, 4
	mv	x10, x24
# was:	mv	x10, _let_r5_50_
# 	mv	x11,_tmp_54_
	jal	f.add
# was:	jal	f.add, x10 x11
# 	mv	_tmp_74_,x10
	mv	x24, x10
# was:	mv	_let_r5_50_, _tmp_74_
	addi	x26, x26, 1
# was:	addi	_ind_var_53_, _ind_var_53_, 1
	j	l.loop_beg_55_
l.loop_end_56_:
	mv	x10, x18
# was:	mv	_arr_83_, _param_a13_18_
	lw	x18, 0(x10)
# was:	lw	_size_82_, 0(_arr_83_)
	mv	x23, x3
# was:	mv	_arr_76_, x3
	slli	x11, x18, 2
# was:	slli	_tmp_91_, _size_82_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_91_, _tmp_91_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_91_
	sw	x18, 0(x23)
# was:	sw	_size_82_, 0(_arr_76_)
	addi	x26, x23, 4
# was:	addi	_addrg_86_, _arr_76_, 4
	mv	x25, x0
# was:	mv	_i_87_, x0
	addi	x27, x10, 4
# was:	addi	_elem_84_, _arr_83_, 4
l.loop_beg_88_:
	bge	x25, x18, l.loop_end_89_
# was:	bge	_i_87_, _size_82_, l.loop_end_89_
	lbu	x10, 0(x27)
# was:	lbu	_res_85_, 0(_elem_84_)
	addi	x27, x27, 1
# was:	addi	_elem_84_, _elem_84_, 1
# 	mv	x10,_res_85_
	jal	f.ord
# was:	jal	f.ord, x10
# 	mv	_tmp_90_,x10
# 	mv	_res_85_,_tmp_90_
	sw	x10, 0(x26)
# was:	sw	_res_85_, 0(_addrg_86_)
	addi	x26, x26, 4
# was:	addi	_addrg_86_, _addrg_86_, 4
	addi	x25, x25, 1
# was:	addi	_i_87_, _i_87_, 1
	j	l.loop_beg_88_
l.loop_end_89_:
	lw	x18, 0(x23)
# was:	lw	_size_77_, 0(_arr_76_)
	li	x10, 0
# was:	li	_let_r6_75_, 0
	addi	x23, x23, 4
# was:	addi	_arr_76_, _arr_76_, 4
	mv	x25, x0
# was:	mv	_ind_var_78_, x0
l.loop_beg_80_:
	bge	x25, x18, l.loop_end_81_
# was:	bge	_ind_var_78_, _size_77_, l.loop_end_81_
	lw	x11, 0(x23)
# was:	lw	_tmp_79_, 0(_arr_76_)
	addi	x23, x23, 4
# was:	addi	_arr_76_, _arr_76_, 4
# 	mv	x10,_let_r6_75_
# 	mv	x11,_tmp_79_
	jal	f.add
# was:	jal	f.add, x10 x11
# 	mv	_tmp_92_,x10
# 	mv	_let_r6_75_,_tmp_92_
	addi	x25, x25, 1
# was:	addi	_ind_var_78_, _ind_var_78_, 1
	j	l.loop_beg_80_
l.loop_end_81_:
# 	mv	_plus_L_101_,_let_r1_20_
# 	mv	_plus_R_102_,_let_r2_35_
	add	x11, x19, x20
# was:	add	_plus_L_99_, _plus_L_101_, _plus_R_102_
# 	mv	_plus_R_100_,_let_r3_37_
	add	x11, x11, x21
# was:	add	_plus_L_97_, _plus_L_99_, _plus_R_100_
# 	mv	_plus_R_98_,_let_r4_42_
	add	x11, x11, x22
# was:	add	_plus_L_95_, _plus_L_97_, _plus_R_98_
# 	mv	_plus_R_96_,_let_r5_50_
	add	x11, x11, x24
# was:	add	_plus_L_93_, _plus_L_95_, _plus_R_96_
# 	mv	_plus_R_94_,_let_r6_75_
	add	x10, x11, x10
# was:	add	_thirteen_parameter_funcres_19_, _plus_L_93_, _plus_R_94_
# 	mv	x10,_thirteen_parameter_funcres_19_
	addi	x2, x2, 56
	lw	x30, -56(x2)
	lw	x29, -52(x2)
	lw	x28, -48(x2)
	lw	x27, -44(x2)
	lw	x26, -40(x2)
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
	li	x10, 0
# was:	li	_arg_105_, 0
	li	x11, 0
# was:	li	_arg_106_, 0
	li	x12, 0
# was:	li	_arg_107_, 0
	li	x13, 0
# was:	li	_arg_108_, 0
	li	x14, 0
# was:	li	_arg_109_, 0
	li	x15, 0
# was:	li	_arg_110_, 0
	li	x16, 0
# was:	li	_arg_111_, 0
	li	x17, 0
# was:	li	_arg_112_, 0
	li	x20, 97
# was:	li	_arg_113_, 97
	li	x19, 1
# was:	li	_arg_114_, 1
	li	x22, 3
# was:	li	_size_116_, 3
	mv	x18, x3
# was:	mv	_arg_115_, x3
	slli	x21, x22, 2
# was:	slli	_tmp_119_, _size_116_, 2
	addi	x21, x21, 4
# was:	addi	_tmp_119_, _tmp_119_, 4
	add	x3, x3, x21
# was:	add	x3, x3, _tmp_119_
	sw	x22, 0(x18)
# was:	sw	_size_116_, 0(_arg_115_)
	addi	x21, x18, 4
# was:	addi	_addr_117_, _arg_115_, 4
	li	x22, 1
# was:	li	_tmp_118_, 1
	sw	x22, 0(x21)
# was:	sw	_tmp_118_, 0(_addr_117_)
	addi	x21, x21, 4
# was:	addi	_addr_117_, _addr_117_, 4
	li	x22, 2
# was:	li	_tmp_118_, 2
	sw	x22, 0(x21)
# was:	sw	_tmp_118_, 0(_addr_117_)
	addi	x21, x21, 4
# was:	addi	_addr_117_, _addr_117_, 4
	li	x22, 3
# was:	li	_tmp_118_, 3
	sw	x22, 0(x21)
# was:	sw	_tmp_118_, 0(_addr_117_)
	addi	x21, x21, 4
# was:	addi	_addr_117_, _addr_117_, 4
	li	x23, 2
# was:	li	_size_121_, 2
	mv	x21, x3
# was:	mv	_arg_120_, x3
	slli	x22, x23, 2
# was:	slli	_tmp_124_, _size_121_, 2
	addi	x22, x22, 4
# was:	addi	_tmp_124_, _tmp_124_, 4
	add	x3, x3, x22
# was:	add	x3, x3, _tmp_124_
	sw	x23, 0(x21)
# was:	sw	_size_121_, 0(_arg_120_)
	addi	x22, x21, 4
# was:	addi	_addr_122_, _arg_120_, 4
	li	x25, 2
# was:	li	_size_125_, 2
	mv	x23, x3
# was:	mv	_tmp_123_, x3
	slli	x24, x25, 2
# was:	slli	_tmp_128_, _size_125_, 2
	addi	x24, x24, 4
# was:	addi	_tmp_128_, _tmp_128_, 4
	add	x3, x3, x24
# was:	add	x3, x3, _tmp_128_
	sw	x25, 0(x23)
# was:	sw	_size_125_, 0(_tmp_123_)
	addi	x25, x23, 4
# was:	addi	_addr_126_, _tmp_123_, 4
	li	x24, 1
# was:	li	_tmp_127_, 1
	sw	x24, 0(x25)
# was:	sw	_tmp_127_, 0(_addr_126_)
	addi	x25, x25, 4
# was:	addi	_addr_126_, _addr_126_, 4
	li	x24, 2
# was:	li	_tmp_127_, 2
	sw	x24, 0(x25)
# was:	sw	_tmp_127_, 0(_addr_126_)
	addi	x25, x25, 4
# was:	addi	_addr_126_, _addr_126_, 4
	sw	x23, 0(x22)
# was:	sw	_tmp_123_, 0(_addr_122_)
	addi	x22, x22, 4
# was:	addi	_addr_122_, _addr_122_, 4
	li	x25, 2
# was:	li	_size_129_, 2
	mv	x23, x3
# was:	mv	_tmp_123_, x3
	slli	x24, x25, 2
# was:	slli	_tmp_132_, _size_129_, 2
	addi	x24, x24, 4
# was:	addi	_tmp_132_, _tmp_132_, 4
	add	x3, x3, x24
# was:	add	x3, x3, _tmp_132_
	sw	x25, 0(x23)
# was:	sw	_size_129_, 0(_tmp_123_)
	addi	x25, x23, 4
# was:	addi	_addr_130_, _tmp_123_, 4
	li	x24, 3
# was:	li	_tmp_131_, 3
	sw	x24, 0(x25)
# was:	sw	_tmp_131_, 0(_addr_130_)
	addi	x25, x25, 4
# was:	addi	_addr_130_, _addr_130_, 4
	li	x24, 4
# was:	li	_tmp_131_, 4
	sw	x24, 0(x25)
# was:	sw	_tmp_131_, 0(_addr_130_)
	addi	x25, x25, 4
# was:	addi	_addr_130_, _addr_130_, 4
	sw	x23, 0(x22)
# was:	sw	_tmp_123_, 0(_addr_122_)
	addi	x22, x22, 4
# was:	addi	_addr_122_, _addr_122_, 4
	li	x23, 3
# was:	li	_size_134_, 3
	mv	x22, x3
# was:	mv	_arg_133_, x3
	addi	x24, x23, 3
# was:	addi	_tmp_137_, _size_134_, 3
	andi	x24, x24, -4
# was:	andi	_tmp_137_, _tmp_137_, -4
	addi	x24, x24, 4
# was:	addi	_tmp_137_, _tmp_137_, 4
	add	x3, x3, x24
# was:	add	x3, x3, _tmp_137_
	sw	x23, 0(x22)
# was:	sw	_size_134_, 0(_arg_133_)
	addi	x23, x22, 4
# was:	addi	_addr_135_, _arg_133_, 4
	li	x24, 97
# was:	li	_tmp_136_, 97
	sb	x24, 0(x23)
# was:	sb	_tmp_136_, 0(_addr_135_)
	addi	x23, x23, 1
# was:	addi	_addr_135_, _addr_135_, 1
	li	x24, 98
# was:	li	_tmp_136_, 98
	sb	x24, 0(x23)
# was:	sb	_tmp_136_, 0(_addr_135_)
	addi	x23, x23, 1
# was:	addi	_addr_135_, _addr_135_, 1
	li	x24, 99
# was:	li	_tmp_136_, 99
	sb	x24, 0(x23)
# was:	sb	_tmp_136_, 0(_addr_135_)
	addi	x23, x23, 1
# was:	addi	_addr_135_, _addr_135_, 1
# 	mv	x10,_arg_105_
# 	mv	x11,_arg_106_
# 	mv	x12,_arg_107_
# 	mv	x13,_arg_108_
# 	mv	x14,_arg_109_
# 	mv	x15,_arg_110_
# 	mv	x16,_arg_111_
# 	mv	x17,_arg_112_
	addi	x2, x2, -20
# was:	addi	x2, x2, -20
	sw	x20, 0(x2)
# was:	sw	_arg_113_, 0(x2)
	sw	x19, 4(x2)
# was:	sw	_arg_114_, 4(x2)
	sw	x18, 8(x2)
# was:	sw	_arg_115_, 8(x2)
	sw	x21, 12(x2)
# was:	sw	_arg_120_, 12(x2)
	sw	x22, 16(x2)
# was:	sw	_arg_133_, 16(x2)
	jal	f.thirteen_parameter_func
# was:	jal	f.thirteen_parameter_func, x10 x11 x12 x13 x14 x15 x16 x17
# 	mv	_tmp_104_,x10
	addi	x2, x2, 20
# was:	addi	x2, x2, 20
	mv	x18, x10
# was:	mv	_mainres_103_, _tmp_104_
	mv	x10, x18
# was:	mv	x10, _mainres_103_
	jal	p.putint
# was:	jal	p.putint, x10
	mv	x10, x18
# was:	mv	x10, _mainres_103_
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