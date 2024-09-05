	.text	0x00400000
	la	x3, d.heap
	jal	f.main
	jal	p.stop
# User functions
# Function read_int
f.read_int:
	sw	x1, -4(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -8
	addi	x2, x2, 8
# was:	addi	x2, x2, 8
	mv	x18, x10
# was:	mv	_param_i_1_, x10
	addi	x2, x2, -8
# was:	addi	x2, x2, -8
	li	x12, 17
# was:	li	_size_5_, 17
	mv	x10, x3
# was:	mv	_tmp_4_, x3
	addi	x11, x12, 3
# was:	addi	_tmp_8_, _size_5_, 3
	andi	x11, x11, -4
# was:	andi	_tmp_8_, _tmp_8_, -4
	addi	x11, x11, 4
# was:	addi	_tmp_8_, _tmp_8_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_8_
	sw	x12, 0(x10)
# was:	sw	_size_5_, 0(_tmp_4_)
	addi	x12, x10, 4
# was:	addi	_addr_6_, _tmp_4_, 4
	li	x11, 73
# was:	li	_tmp_7_, 73
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 110
# was:	li	_tmp_7_, 110
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 116
# was:	li	_tmp_7_, 116
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 114
# was:	li	_tmp_7_, 114
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 111
# was:	li	_tmp_7_, 111
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 100
# was:	li	_tmp_7_, 100
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 117
# was:	li	_tmp_7_, 117
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 99
# was:	li	_tmp_7_, 99
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 101
# was:	li	_tmp_7_, 101
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 32
# was:	li	_tmp_7_, 32
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 110
# was:	li	_tmp_7_, 110
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 117
# was:	li	_tmp_7_, 117
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 109
# was:	li	_tmp_7_, 109
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 98
# was:	li	_tmp_7_, 98
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 101
# was:	li	_tmp_7_, 101
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 114
# was:	li	_tmp_7_, 114
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
	li	x11, 32
# was:	li	_tmp_7_, 32
	sb	x11, 0(x12)
# was:	sb	_tmp_7_, 0(_addr_6_)
	addi	x12, x12, 1
# was:	addi	_addr_6_, _addr_6_, 1
# 	mv	_let_t_3_,_tmp_4_
# 	mv	x10,_tmp_4_
	jal	p.putstring
# was:	jal	p.putstring, x10
	mv	x10, x18
# was:	mv	_tmp_10_, _param_i_1_
# 	mv	_let_t_9_,_tmp_10_
# 	mv	x10,_let_t_9_
	jal	p.putint
# was:	jal	p.putint, x10
	li	x11, 2
# was:	li	_size_13_, 2
	mv	x10, x3
# was:	mv	_tmp_12_, x3
	addi	x12, x11, 3
# was:	addi	_tmp_16_, _size_13_, 3
	andi	x12, x12, -4
# was:	andi	_tmp_16_, _tmp_16_, -4
	addi	x12, x12, 4
# was:	addi	_tmp_16_, _tmp_16_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_16_
	sw	x11, 0(x10)
# was:	sw	_size_13_, 0(_tmp_12_)
	addi	x12, x10, 4
# was:	addi	_addr_14_, _tmp_12_, 4
	li	x11, 58
# was:	li	_tmp_15_, 58
	sb	x11, 0(x12)
# was:	sb	_tmp_15_, 0(_addr_14_)
	addi	x12, x12, 1
# was:	addi	_addr_14_, _addr_14_, 1
	li	x11, 32
# was:	li	_tmp_15_, 32
	sb	x11, 0(x12)
# was:	sb	_tmp_15_, 0(_addr_14_)
	addi	x12, x12, 1
# was:	addi	_addr_14_, _addr_14_, 1
# 	mv	_let_t_11_,_tmp_12_
# 	mv	x10,_tmp_12_
	jal	p.putstring
# was:	jal	p.putstring, x10
	jal	p.getint
# was:	jal	p.getint, 
	mv	x18, x10
# was:	mv	_let_m_17_, x10
	li	x10, 1
# was:	li	_size_20_, 1
	mv	x11, x3
# was:	mv	_tmp_19_, x3
	addi	x12, x10, 3
# was:	addi	_tmp_23_, _size_20_, 3
	andi	x12, x12, -4
# was:	andi	_tmp_23_, _tmp_23_, -4
	addi	x12, x12, 4
# was:	addi	_tmp_23_, _tmp_23_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_23_
	sw	x10, 0(x11)
# was:	sw	_size_20_, 0(_tmp_19_)
	addi	x10, x11, 4
# was:	addi	_addr_21_, _tmp_19_, 4
	li	x12, 10
# was:	li	_tmp_22_, 10
	sb	x12, 0(x10)
# was:	sb	_tmp_22_, 0(_addr_21_)
	addi	x10, x10, 1
# was:	addi	_addr_21_, _addr_21_, 1
# 	mv	_let_t_18_,_tmp_19_
	mv	x10, x11
# was:	mv	x10, _tmp_19_
	jal	p.putstring
# was:	jal	p.putstring, x10
	mv	x10, x18
# was:	mv	_read_intres_2_, _let_m_17_
# 	mv	x10,_read_intres_2_
	addi	x2, x2, 8
	lw	x18, -8(x2)
	lw	x1, -4(x2)
	jr	x1
# Function read_int_arr
f.read_int_arr:
	sw	x1, -4(x2)
	sw	x22, -24(x2)
	sw	x21, -20(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -24
	addi	x2, x2, 24
# was:	addi	x2, x2, 24
# 	mv	_param_n_24_,x10
	addi	x2, x2, -24
# was:	addi	x2, x2, -24
# 	mv	_size_27_,_param_n_24_
	bge	x10, x0, l.safe_28_
# was:	bge	_size_27_, x0, l.safe_28_
	li	x10, 10
# was:	li	x10, 10
	la	x11, m.BadSize
# was:	la	x11, m.BadSize
	j	p.RuntimeError
l.safe_28_:
	mv	x11, x3
# was:	mv	_let_itsp_26_, x3
	slli	x12, x10, 2
# was:	slli	_tmp_33_, _size_27_, 2
	addi	x12, x12, 4
# was:	addi	_tmp_33_, _tmp_33_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_33_
	sw	x10, 0(x11)
# was:	sw	_size_27_, 0(_let_itsp_26_)
	addi	x13, x11, 4
# was:	addi	_addr_29_, _let_itsp_26_, 4
	mv	x12, x0
# was:	mv	_i_30_, x0
l.loop_beg_31_:
	bge	x12, x10, l.loop_end_32_
# was:	bge	_i_30_, _size_27_, l.loop_end_32_
	sw	x12, 0(x13)
# was:	sw	_i_30_, 0(_addr_29_)
	addi	x13, x13, 4
# was:	addi	_addr_29_, _addr_29_, 4
	addi	x12, x12, 1
# was:	addi	_i_30_, _i_30_, 1
	j	l.loop_beg_31_
l.loop_end_32_:
	mv	x10, x11
# was:	mv	_arr_35_, _let_itsp_26_
	lw	x19, 0(x10)
# was:	lw	_size_34_, 0(_arr_35_)
	mv	x18, x3
# was:	mv	_read_int_arrres_25_, x3
	slli	x11, x19, 2
# was:	slli	_tmp_43_, _size_34_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_43_, _tmp_43_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_43_
	sw	x19, 0(x18)
# was:	sw	_size_34_, 0(_read_int_arrres_25_)
	addi	x20, x18, 4
# was:	addi	_addrg_38_, _read_int_arrres_25_, 4
	mv	x21, x0
# was:	mv	_i_39_, x0
	addi	x22, x10, 4
# was:	addi	_elem_36_, _arr_35_, 4
l.loop_beg_40_:
	bge	x21, x19, l.loop_end_41_
# was:	bge	_i_39_, _size_34_, l.loop_end_41_
	lw	x10, 0(x22)
# was:	lw	_res_37_, 0(_elem_36_)
	addi	x22, x22, 4
# was:	addi	_elem_36_, _elem_36_, 4
# 	mv	x10,_res_37_
	jal	f.read_int
# was:	jal	f.read_int, x10
# 	mv	_tmp_42_,x10
# 	mv	_res_37_,_tmp_42_
	sw	x10, 0(x20)
# was:	sw	_res_37_, 0(_addrg_38_)
	addi	x20, x20, 4
# was:	addi	_addrg_38_, _addrg_38_, 4
	addi	x21, x21, 1
# was:	addi	_i_39_, _i_39_, 1
	j	l.loop_beg_40_
l.loop_end_41_:
	mv	x10, x18
# was:	mv	x10, _read_int_arrres_25_
	addi	x2, x2, 24
	lw	x22, -24(x2)
	lw	x21, -20(x2)
	lw	x20, -16(x2)
	lw	x19, -12(x2)
	lw	x18, -8(x2)
	lw	x1, -4(x2)
	jr	x1
# Function write_int
f.write_int:
	sw	x1, -4(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -8
	addi	x2, x2, 8
# was:	addi	x2, x2, 8
# 	mv	_param_i_44_,x10
	addi	x2, x2, -8
# was:	addi	x2, x2, -8
# 	mv	_tmp_46_,_param_i_44_
	mv	x18, x10
# was:	mv	_write_intres_45_, _tmp_46_
	mv	x10, x18
# was:	mv	x10, _write_intres_45_
	jal	p.putint
# was:	jal	p.putint, x10
	mv	x10, x18
# was:	mv	x10, _write_intres_45_
	addi	x2, x2, 8
	lw	x18, -8(x2)
	lw	x1, -4(x2)
	jr	x1
# Function write_int_arr
f.write_int_arr:
	sw	x1, -4(x2)
	sw	x21, -20(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -20
	addi	x2, x2, 20
# was:	addi	x2, x2, 20
	mv	x18, x10
# was:	mv	_param_arr_47_, x10
	addi	x2, x2, -20
# was:	addi	x2, x2, -20
	li	x10, 3
# was:	li	_size_51_, 3
	mv	x11, x3
# was:	mv	_tmp_50_, x3
	addi	x12, x10, 3
# was:	addi	_tmp_54_, _size_51_, 3
	andi	x12, x12, -4
# was:	andi	_tmp_54_, _tmp_54_, -4
	addi	x12, x12, 4
# was:	addi	_tmp_54_, _tmp_54_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_54_
	sw	x10, 0(x11)
# was:	sw	_size_51_, 0(_tmp_50_)
	addi	x12, x11, 4
# was:	addi	_addr_52_, _tmp_50_, 4
	li	x10, 32
# was:	li	_tmp_53_, 32
	sb	x10, 0(x12)
# was:	sb	_tmp_53_, 0(_addr_52_)
	addi	x12, x12, 1
# was:	addi	_addr_52_, _addr_52_, 1
	li	x10, 123
# was:	li	_tmp_53_, 123
	sb	x10, 0(x12)
# was:	sb	_tmp_53_, 0(_addr_52_)
	addi	x12, x12, 1
# was:	addi	_addr_52_, _addr_52_, 1
	li	x10, 32
# was:	li	_tmp_53_, 32
	sb	x10, 0(x12)
# was:	sb	_tmp_53_, 0(_addr_52_)
	addi	x12, x12, 1
# was:	addi	_addr_52_, _addr_52_, 1
# 	mv	_let_a_49_,_tmp_50_
	mv	x10, x11
# was:	mv	x10, _tmp_50_
	jal	p.putstring
# was:	jal	p.putstring, x10
	mv	x10, x18
# was:	mv	_arr_57_, _param_arr_47_
	lw	x18, 0(x10)
# was:	lw	_size_56_, 0(_arr_57_)
	mv	x12, x3
# was:	mv	_let_v_55_, x3
	slli	x11, x18, 2
# was:	slli	_tmp_65_, _size_56_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_65_, _tmp_65_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_65_
	sw	x18, 0(x12)
# was:	sw	_size_56_, 0(_let_v_55_)
	addi	x19, x12, 4
# was:	addi	_addrg_60_, _let_v_55_, 4
	mv	x20, x0
# was:	mv	_i_61_, x0
	addi	x21, x10, 4
# was:	addi	_elem_58_, _arr_57_, 4
l.loop_beg_62_:
	bge	x20, x18, l.loop_end_63_
# was:	bge	_i_61_, _size_56_, l.loop_end_63_
	lw	x10, 0(x21)
# was:	lw	_res_59_, 0(_elem_58_)
	addi	x21, x21, 4
# was:	addi	_elem_58_, _elem_58_, 4
# 	mv	x10,_res_59_
	jal	f.write_int
# was:	jal	f.write_int, x10
# 	mv	_tmp_64_,x10
# 	mv	_res_59_,_tmp_64_
	sw	x10, 0(x19)
# was:	sw	_res_59_, 0(_addrg_60_)
	addi	x19, x19, 4
# was:	addi	_addrg_60_, _addrg_60_, 4
	addi	x20, x20, 1
# was:	addi	_i_61_, _i_61_, 1
	j	l.loop_beg_62_
l.loop_end_63_:
	li	x11, 3
# was:	li	_size_68_, 3
	mv	x10, x3
# was:	mv	_tmp_67_, x3
	addi	x12, x11, 3
# was:	addi	_tmp_71_, _size_68_, 3
	andi	x12, x12, -4
# was:	andi	_tmp_71_, _tmp_71_, -4
	addi	x12, x12, 4
# was:	addi	_tmp_71_, _tmp_71_, 4
	add	x3, x3, x12
# was:	add	x3, x3, _tmp_71_
	sw	x11, 0(x10)
# was:	sw	_size_68_, 0(_tmp_67_)
	addi	x11, x10, 4
# was:	addi	_addr_69_, _tmp_67_, 4
	li	x12, 32
# was:	li	_tmp_70_, 32
	sb	x12, 0(x11)
# was:	sb	_tmp_70_, 0(_addr_69_)
	addi	x11, x11, 1
# was:	addi	_addr_69_, _addr_69_, 1
	li	x12, 125
# was:	li	_tmp_70_, 125
	sb	x12, 0(x11)
# was:	sb	_tmp_70_, 0(_addr_69_)
	addi	x11, x11, 1
# was:	addi	_addr_69_, _addr_69_, 1
	li	x12, 10
# was:	li	_tmp_70_, 10
	sb	x12, 0(x11)
# was:	sb	_tmp_70_, 0(_addr_69_)
	addi	x11, x11, 1
# was:	addi	_addr_69_, _addr_69_, 1
# 	mv	_let_a_66_,_tmp_67_
# 	mv	x10,_tmp_67_
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x10, 1
# was:	li	_write_int_arrres_48_, 1
# 	mv	x10,_write_int_arrres_48_
	addi	x2, x2, 20
	lw	x21, -20(x2)
	lw	x20, -16(x2)
	lw	x19, -12(x2)
	lw	x18, -8(x2)
	lw	x1, -4(x2)
	jr	x1
# Function max
f.max:
	sw	x1, -4(x2)
	addi	x2, x2, -4
	addi	x2, x2, 4
# was:	addi	x2, x2, 4
# 	mv	_param_x_72_,x10
# 	mv	_param_y_73_,x11
	addi	x2, x2, -4
# was:	addi	x2, x2, -4
# 	mv	_lt_L_79_,_param_x_72_
# 	mv	_lt_R_80_,_param_y_73_
	slt	x12, x10, x11
# was:	slt	_cond_78_, _lt_L_79_, _lt_R_80_
	bne	x12, x0, l.then_75_
# was:	bne	_cond_78_, x0, l.then_75_
	j	l.else_76_
l.then_75_:
	mv	x10, x11
# was:	mv	_maxres_74_, _param_y_73_
	j	l.endif_77_
l.else_76_:
# 	mv	_maxres_74_,_param_x_72_
l.endif_77_:
# 	mv	x10,_maxres_74_
	addi	x2, x2, 4
	lw	x1, -4(x2)
	jr	x1
# Function mapper
f.mapper:
	sw	x1, -4(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -8
	addi	x2, x2, 8
# was:	addi	x2, x2, 8
	mv	x18, x10
# was:	mv	_param_x_81_, x10
	addi	x2, x2, -8
# was:	addi	x2, x2, -8
	mv	x10, x18
# was:	mv	_arg_84_, _param_x_81_
	li	x11, 0
# was:	li	_arg_85_, 0
# 	mv	x10,_arg_84_
# 	mv	x11,_arg_85_
	jal	f.max
# was:	jal	f.max, x10 x11
	mv	x11, x10
# was:	mv	_let_xm_83_, x10
	li	x12, 4
# was:	li	_size_86_, 4
	mv	x10, x3
# was:	mv	_mapperres_82_, x3
	slli	x13, x12, 2
# was:	slli	_tmp_89_, _size_86_, 2
	addi	x13, x13, 4
# was:	addi	_tmp_89_, _tmp_89_, 4
	add	x3, x3, x13
# was:	add	x3, x3, _tmp_89_
	sw	x12, 0(x10)
# was:	sw	_size_86_, 0(_mapperres_82_)
	addi	x12, x10, 4
# was:	addi	_addr_87_, _mapperres_82_, 4
# 	mv	_tmp_88_,_let_xm_83_
	sw	x11, 0(x12)
# was:	sw	_tmp_88_, 0(_addr_87_)
	addi	x12, x12, 4
# was:	addi	_addr_87_, _addr_87_, 4
# 	mv	_tmp_88_,_let_xm_83_
	sw	x11, 0(x12)
# was:	sw	_tmp_88_, 0(_addr_87_)
	addi	x12, x12, 4
# was:	addi	_addr_87_, _addr_87_, 4
# 	mv	_tmp_88_,_let_xm_83_
	sw	x11, 0(x12)
# was:	sw	_tmp_88_, 0(_addr_87_)
	addi	x12, x12, 4
# was:	addi	_addr_87_, _addr_87_, 4
	mv	x11, x18
# was:	mv	_tmp_88_, _param_x_81_
	sw	x11, 0(x12)
# was:	sw	_tmp_88_, 0(_addr_87_)
	addi	x12, x12, 4
# was:	addi	_addr_87_, _addr_87_, 4
# 	mv	x10,_mapperres_82_
	addi	x2, x2, 8
	lw	x18, -8(x2)
	lw	x1, -4(x2)
	jr	x1
# Function reducer
f.reducer:
	sw	x1, -4(x2)
	sw	x21, -20(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -20
	addi	x2, x2, 20
# was:	addi	x2, x2, 20
	mv	x18, x10
# was:	mv	_param_a_90_, x10
	mv	x19, x11
# was:	mv	_param_b_91_, x11
	addi	x2, x2, -20
# was:	addi	x2, x2, -20
	li	x11, 0
# was:	li	_arr_ind_96_, 0
	addi	x12, x18, 4
# was:	addi	_arr_data_97_, _param_a_90_, 4
	bge	x11, x0, l.nonneg_100_
# was:	bge	_arr_ind_96_, x0, l.nonneg_100_
l.error_99_:
	li	x10, 28
# was:	li	x10, 28
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_100_:
	lw	x10, 0(x18)
# was:	lw	_size_98_, 0(_param_a_90_)
	bge	x11, x10, l.error_99_
# was:	bge	_arr_ind_96_, _size_98_, l.error_99_
	slli	x11, x11, 2
# was:	slli	_arr_ind_96_, _arr_ind_96_, 2
	add	x12, x12, x11
# was:	add	_arr_data_97_, _arr_data_97_, _arr_ind_96_
	lw	x10, 0(x12)
# was:	lw	_arg_95_, 0(_arr_data_97_)
	li	x13, 0
# was:	li	_arr_ind_102_, 0
	addi	x12, x19, 4
# was:	addi	_arr_data_103_, _param_b_91_, 4
	bge	x13, x0, l.nonneg_106_
# was:	bge	_arr_ind_102_, x0, l.nonneg_106_
l.error_105_:
	li	x10, 28
# was:	li	x10, 28
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_106_:
	lw	x11, 0(x19)
# was:	lw	_size_104_, 0(_param_b_91_)
	bge	x13, x11, l.error_105_
# was:	bge	_arr_ind_102_, _size_104_, l.error_105_
	slli	x13, x13, 2
# was:	slli	_arr_ind_102_, _arr_ind_102_, 2
	add	x12, x12, x13
# was:	add	_arr_data_103_, _arr_data_103_, _arr_ind_102_
	lw	x11, 0(x12)
# was:	lw	_arg_101_, 0(_arr_data_103_)
# 	mv	x10,_arg_95_
# 	mv	x11,_arg_101_
	jal	f.max
# was:	jal	f.max, x10 x11
# 	mv	_arg_94_,x10
	li	x13, 2
# was:	li	_arr_ind_110_, 2
	addi	x11, x18, 4
# was:	addi	_arr_data_111_, _param_a_90_, 4
	bge	x13, x0, l.nonneg_114_
# was:	bge	_arr_ind_110_, x0, l.nonneg_114_
l.error_113_:
	li	x10, 28
# was:	li	x10, 28
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_114_:
	lw	x12, 0(x18)
# was:	lw	_size_112_, 0(_param_a_90_)
	bge	x13, x12, l.error_113_
# was:	bge	_arr_ind_110_, _size_112_, l.error_113_
	slli	x13, x13, 2
# was:	slli	_arr_ind_110_, _arr_ind_110_, 2
	add	x11, x11, x13
# was:	add	_arr_data_111_, _arr_data_111_, _arr_ind_110_
	lw	x11, 0(x11)
# was:	lw	_plus_L_108_, 0(_arr_data_111_)
	li	x14, 1
# was:	li	_arr_ind_115_, 1
	addi	x13, x19, 4
# was:	addi	_arr_data_116_, _param_b_91_, 4
	bge	x14, x0, l.nonneg_119_
# was:	bge	_arr_ind_115_, x0, l.nonneg_119_
l.error_118_:
	li	x10, 28
# was:	li	x10, 28
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_119_:
	lw	x12, 0(x19)
# was:	lw	_size_117_, 0(_param_b_91_)
	bge	x14, x12, l.error_118_
# was:	bge	_arr_ind_115_, _size_117_, l.error_118_
	slli	x14, x14, 2
# was:	slli	_arr_ind_115_, _arr_ind_115_, 2
	add	x13, x13, x14
# was:	add	_arr_data_116_, _arr_data_116_, _arr_ind_115_
	lw	x12, 0(x13)
# was:	lw	_plus_R_109_, 0(_arr_data_116_)
	add	x11, x11, x12
# was:	add	_arg_107_, _plus_L_108_, _plus_R_109_
# 	mv	x10,_arg_94_
# 	mv	x11,_arg_107_
	jal	f.max
# was:	jal	f.max, x10 x11
	mv	x20, x10
# was:	mv	_let_mss_93_, x10
	li	x10, 1
# was:	li	_arr_ind_122_, 1
	addi	x12, x18, 4
# was:	addi	_arr_data_123_, _param_a_90_, 4
	bge	x10, x0, l.nonneg_126_
# was:	bge	_arr_ind_122_, x0, l.nonneg_126_
l.error_125_:
	li	x10, 29
# was:	li	x10, 29
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_126_:
	lw	x11, 0(x18)
# was:	lw	_size_124_, 0(_param_a_90_)
	bge	x10, x11, l.error_125_
# was:	bge	_arr_ind_122_, _size_124_, l.error_125_
	slli	x10, x10, 2
# was:	slli	_arr_ind_122_, _arr_ind_122_, 2
	add	x12, x12, x10
# was:	add	_arr_data_123_, _arr_data_123_, _arr_ind_122_
	lw	x12, 0(x12)
# was:	lw	_arg_121_, 0(_arr_data_123_)
	li	x11, 3
# was:	li	_arr_ind_130_, 3
	addi	x10, x18, 4
# was:	addi	_arr_data_131_, _param_a_90_, 4
	bge	x11, x0, l.nonneg_134_
# was:	bge	_arr_ind_130_, x0, l.nonneg_134_
l.error_133_:
	li	x10, 29
# was:	li	x10, 29
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_134_:
	lw	x13, 0(x18)
# was:	lw	_size_132_, 0(_param_a_90_)
	bge	x11, x13, l.error_133_
# was:	bge	_arr_ind_130_, _size_132_, l.error_133_
	slli	x11, x11, 2
# was:	slli	_arr_ind_130_, _arr_ind_130_, 2
	add	x10, x10, x11
# was:	add	_arr_data_131_, _arr_data_131_, _arr_ind_130_
	lw	x13, 0(x10)
# was:	lw	_plus_L_128_, 0(_arr_data_131_)
	li	x10, 1
# was:	li	_arr_ind_135_, 1
	addi	x14, x19, 4
# was:	addi	_arr_data_136_, _param_b_91_, 4
	bge	x10, x0, l.nonneg_139_
# was:	bge	_arr_ind_135_, x0, l.nonneg_139_
l.error_138_:
	li	x10, 29
# was:	li	x10, 29
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_139_:
	lw	x11, 0(x19)
# was:	lw	_size_137_, 0(_param_b_91_)
	bge	x10, x11, l.error_138_
# was:	bge	_arr_ind_135_, _size_137_, l.error_138_
	slli	x10, x10, 2
# was:	slli	_arr_ind_135_, _arr_ind_135_, 2
	add	x14, x14, x10
# was:	add	_arr_data_136_, _arr_data_136_, _arr_ind_135_
	lw	x10, 0(x14)
# was:	lw	_plus_R_129_, 0(_arr_data_136_)
	add	x11, x13, x10
# was:	add	_arg_127_, _plus_L_128_, _plus_R_129_
	mv	x10, x12
# was:	mv	x10, _arg_121_
# 	mv	x11,_arg_127_
	jal	f.max
# was:	jal	f.max, x10 x11
	mv	x21, x10
# was:	mv	_let_mis_120_, x10
	li	x12, 2
# was:	li	_arr_ind_144_, 2
	addi	x11, x18, 4
# was:	addi	_arr_data_145_, _param_a_90_, 4
	bge	x12, x0, l.nonneg_148_
# was:	bge	_arr_ind_144_, x0, l.nonneg_148_
l.error_147_:
	li	x10, 30
# was:	li	x10, 30
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_148_:
	lw	x10, 0(x18)
# was:	lw	_size_146_, 0(_param_a_90_)
	bge	x12, x10, l.error_147_
# was:	bge	_arr_ind_144_, _size_146_, l.error_147_
	slli	x12, x12, 2
# was:	slli	_arr_ind_144_, _arr_ind_144_, 2
	add	x11, x11, x12
# was:	add	_arr_data_145_, _arr_data_145_, _arr_ind_144_
	lw	x12, 0(x11)
# was:	lw	_plus_L_142_, 0(_arr_data_145_)
	li	x10, 3
# was:	li	_arr_ind_149_, 3
	addi	x11, x19, 4
# was:	addi	_arr_data_150_, _param_b_91_, 4
	bge	x10, x0, l.nonneg_153_
# was:	bge	_arr_ind_149_, x0, l.nonneg_153_
l.error_152_:
	li	x10, 30
# was:	li	x10, 30
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_153_:
	lw	x13, 0(x19)
# was:	lw	_size_151_, 0(_param_b_91_)
	bge	x10, x13, l.error_152_
# was:	bge	_arr_ind_149_, _size_151_, l.error_152_
	slli	x10, x10, 2
# was:	slli	_arr_ind_149_, _arr_ind_149_, 2
	add	x11, x11, x10
# was:	add	_arr_data_150_, _arr_data_150_, _arr_ind_149_
	lw	x10, 0(x11)
# was:	lw	_plus_R_143_, 0(_arr_data_150_)
	add	x11, x12, x10
# was:	add	_arg_141_, _plus_L_142_, _plus_R_143_
	li	x10, 2
# was:	li	_arr_ind_155_, 2
	addi	x12, x19, 4
# was:	addi	_arr_data_156_, _param_b_91_, 4
	bge	x10, x0, l.nonneg_159_
# was:	bge	_arr_ind_155_, x0, l.nonneg_159_
l.error_158_:
	li	x10, 30
# was:	li	x10, 30
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_159_:
	lw	x13, 0(x19)
# was:	lw	_size_157_, 0(_param_b_91_)
	bge	x10, x13, l.error_158_
# was:	bge	_arr_ind_155_, _size_157_, l.error_158_
	slli	x10, x10, 2
# was:	slli	_arr_ind_155_, _arr_ind_155_, 2
	add	x12, x12, x10
# was:	add	_arr_data_156_, _arr_data_156_, _arr_ind_155_
	lw	x12, 0(x12)
# was:	lw	_arg_154_, 0(_arr_data_156_)
	mv	x10, x11
# was:	mv	x10, _arg_141_
	mv	x11, x12
# was:	mv	x11, _arg_154_
	jal	f.max
# was:	jal	f.max, x10 x11
# 	mv	_let_mcs_140_,x10
	li	x12, 3
# was:	li	_arr_ind_163_, 3
	addi	x11, x18, 4
# was:	addi	_arr_data_164_, _param_a_90_, 4
	bge	x12, x0, l.nonneg_167_
# was:	bge	_arr_ind_163_, x0, l.nonneg_167_
l.error_166_:
	li	x10, 31
# was:	li	x10, 31
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_167_:
	lw	x13, 0(x18)
# was:	lw	_size_165_, 0(_param_a_90_)
	bge	x12, x13, l.error_166_
# was:	bge	_arr_ind_163_, _size_165_, l.error_166_
	slli	x12, x12, 2
# was:	slli	_arr_ind_163_, _arr_ind_163_, 2
	add	x11, x11, x12
# was:	add	_arr_data_164_, _arr_data_164_, _arr_ind_163_
	lw	x11, 0(x11)
# was:	lw	_plus_L_161_, 0(_arr_data_164_)
	li	x13, 3
# was:	li	_arr_ind_168_, 3
	addi	x12, x19, 4
# was:	addi	_arr_data_169_, _param_b_91_, 4
	bge	x13, x0, l.nonneg_172_
# was:	bge	_arr_ind_168_, x0, l.nonneg_172_
l.error_171_:
	li	x10, 31
# was:	li	x10, 31
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_172_:
	lw	x14, 0(x19)
# was:	lw	_size_170_, 0(_param_b_91_)
	bge	x13, x14, l.error_171_
# was:	bge	_arr_ind_168_, _size_170_, l.error_171_
	slli	x13, x13, 2
# was:	slli	_arr_ind_168_, _arr_ind_168_, 2
	add	x12, x12, x13
# was:	add	_arr_data_169_, _arr_data_169_, _arr_ind_168_
	lw	x12, 0(x12)
# was:	lw	_plus_R_162_, 0(_arr_data_169_)
	add	x13, x11, x12
# was:	add	_let_ts_160_, _plus_L_161_, _plus_R_162_
	li	x14, 4
# was:	li	_size_173_, 4
	mv	x12, x3
# was:	mv	_reducerres_92_, x3
	slli	x11, x14, 2
# was:	slli	_tmp_176_, _size_173_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_176_, _tmp_176_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_176_
	sw	x14, 0(x12)
# was:	sw	_size_173_, 0(_reducerres_92_)
	addi	x11, x12, 4
# was:	addi	_addr_174_, _reducerres_92_, 4
# 	mv	_tmp_175_,_let_mss_93_
	sw	x20, 0(x11)
# was:	sw	_tmp_175_, 0(_addr_174_)
	addi	x11, x11, 4
# was:	addi	_addr_174_, _addr_174_, 4
	mv	x20, x21
# was:	mv	_tmp_175_, _let_mis_120_
	sw	x20, 0(x11)
# was:	sw	_tmp_175_, 0(_addr_174_)
	addi	x11, x11, 4
# was:	addi	_addr_174_, _addr_174_, 4
	mv	x20, x10
# was:	mv	_tmp_175_, _let_mcs_140_
	sw	x20, 0(x11)
# was:	sw	_tmp_175_, 0(_addr_174_)
	addi	x11, x11, 4
# was:	addi	_addr_174_, _addr_174_, 4
	mv	x20, x13
# was:	mv	_tmp_175_, _let_ts_160_
	sw	x20, 0(x11)
# was:	sw	_tmp_175_, 0(_addr_174_)
	addi	x11, x11, 4
# was:	addi	_addr_174_, _addr_174_, 4
	mv	x10, x12
# was:	mv	x10, _reducerres_92_
	addi	x2, x2, 20
	lw	x21, -20(x2)
	lw	x20, -16(x2)
	lw	x19, -12(x2)
	lw	x18, -8(x2)
	lw	x1, -4(x2)
	jr	x1
# Function mssp
f.mssp:
	sw	x1, -4(x2)
	sw	x22, -24(x2)
	sw	x21, -20(x2)
	sw	x20, -16(x2)
	sw	x19, -12(x2)
	sw	x18, -8(x2)
	addi	x2, x2, -24
	addi	x2, x2, 24
# was:	addi	x2, x2, 24
# 	mv	_param_n_177_,x10
	addi	x2, x2, -24
# was:	addi	x2, x2, -24
# 	mv	_arg_180_,_param_n_177_
# 	mv	x10,_arg_180_
	jal	f.read_int_arr
# was:	jal	f.read_int_arr, x10
# 	mv	_let_in_arr_179_,x10
# 	mv	_arr_183_,_let_in_arr_179_
	lw	x19, 0(x10)
# was:	lw	_size_182_, 0(_arr_183_)
	mv	x18, x3
# was:	mv	_let_map_arr_181_, x3
	slli	x11, x19, 2
# was:	slli	_tmp_191_, _size_182_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_191_, _tmp_191_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_191_
	sw	x19, 0(x18)
# was:	sw	_size_182_, 0(_let_map_arr_181_)
	addi	x20, x18, 4
# was:	addi	_addrg_186_, _let_map_arr_181_, 4
	mv	x21, x0
# was:	mv	_i_187_, x0
	addi	x22, x10, 4
# was:	addi	_elem_184_, _arr_183_, 4
l.loop_beg_188_:
	bge	x21, x19, l.loop_end_189_
# was:	bge	_i_187_, _size_182_, l.loop_end_189_
	lw	x10, 0(x22)
# was:	lw	_res_185_, 0(_elem_184_)
	addi	x22, x22, 4
# was:	addi	_elem_184_, _elem_184_, 4
# 	mv	x10,_res_185_
	jal	f.mapper
# was:	jal	f.mapper, x10
# 	mv	_tmp_190_,x10
# 	mv	_res_185_,_tmp_190_
	sw	x10, 0(x20)
# was:	sw	_res_185_, 0(_addrg_186_)
	addi	x20, x20, 4
# was:	addi	_addrg_186_, _addrg_186_, 4
	addi	x21, x21, 1
# was:	addi	_i_187_, _i_187_, 1
	j	l.loop_beg_188_
l.loop_end_189_:
	li	x12, 4
# was:	li	_size_193_, 4
	mv	x10, x3
# was:	mv	_let_ne_192_, x3
	slli	x11, x12, 2
# was:	slli	_tmp_196_, _size_193_, 2
	addi	x11, x11, 4
# was:	addi	_tmp_196_, _tmp_196_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_196_
	sw	x12, 0(x10)
# was:	sw	_size_193_, 0(_let_ne_192_)
	addi	x12, x10, 4
# was:	addi	_addr_194_, _let_ne_192_, 4
	li	x11, 0
# was:	li	_tmp_195_, 0
	sw	x11, 0(x12)
# was:	sw	_tmp_195_, 0(_addr_194_)
	addi	x12, x12, 4
# was:	addi	_addr_194_, _addr_194_, 4
	li	x11, 0
# was:	li	_tmp_195_, 0
	sw	x11, 0(x12)
# was:	sw	_tmp_195_, 0(_addr_194_)
	addi	x12, x12, 4
# was:	addi	_addr_194_, _addr_194_, 4
	li	x11, 0
# was:	li	_tmp_195_, 0
	sw	x11, 0(x12)
# was:	sw	_tmp_195_, 0(_addr_194_)
	addi	x12, x12, 4
# was:	addi	_addr_194_, _addr_194_, 4
	li	x11, 0
# was:	li	_tmp_195_, 0
	sw	x11, 0(x12)
# was:	sw	_tmp_195_, 0(_addr_194_)
	addi	x12, x12, 4
# was:	addi	_addr_194_, _addr_194_, 4
	mv	x19, x18
# was:	mv	_arr_197_, _let_map_arr_181_
	lw	x18, 0(x19)
# was:	lw	_size_198_, 0(_arr_197_)
# 	mv	_msspres_178_,_let_ne_192_
	addi	x19, x19, 4
# was:	addi	_arr_197_, _arr_197_, 4
	mv	x20, x0
# was:	mv	_ind_var_199_, x0
l.loop_beg_201_:
	bge	x20, x18, l.loop_end_202_
# was:	bge	_ind_var_199_, _size_198_, l.loop_end_202_
	lw	x11, 0(x19)
# was:	lw	_tmp_200_, 0(_arr_197_)
	addi	x19, x19, 4
# was:	addi	_arr_197_, _arr_197_, 4
# 	mv	x10,_msspres_178_
# 	mv	x11,_tmp_200_
	jal	f.reducer
# was:	jal	f.reducer, x10 x11
# 	mv	_tmp_203_,x10
# 	mv	_msspres_178_,_tmp_203_
	addi	x20, x20, 1
# was:	addi	_ind_var_199_, _ind_var_199_, 1
	j	l.loop_beg_201_
l.loop_end_202_:
# 	mv	x10,_msspres_178_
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
	sw	x18, -8(x2)
	addi	x2, x2, -8
	addi	x2, x2, 8
# was:	addi	x2, x2, 8
	addi	x2, x2, -8
# was:	addi	x2, x2, -8
	li	x10, 8
# was:	li	_arg_206_, 8
# 	mv	x10,_arg_206_
	jal	f.mssp
# was:	jal	f.mssp, x10
	mv	x18, x10
# was:	mv	_let_arr_205_, x10
	li	x12, 18
# was:	li	_size_209_, 18
	mv	x10, x3
# was:	mv	_tmp_208_, x3
	addi	x11, x12, 3
# was:	addi	_tmp_212_, _size_209_, 3
	andi	x11, x11, -4
# was:	andi	_tmp_212_, _tmp_212_, -4
	addi	x11, x11, 4
# was:	addi	_tmp_212_, _tmp_212_, 4
	add	x3, x3, x11
# was:	add	x3, x3, _tmp_212_
	sw	x12, 0(x10)
# was:	sw	_size_209_, 0(_tmp_208_)
	addi	x11, x10, 4
# was:	addi	_addr_210_, _tmp_208_, 4
	li	x12, 10
# was:	li	_tmp_211_, 10
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 10
# was:	li	_tmp_211_, 10
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 77
# was:	li	_tmp_211_, 77
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 83
# was:	li	_tmp_211_, 83
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 83
# was:	li	_tmp_211_, 83
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 80
# was:	li	_tmp_211_, 80
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 32
# was:	li	_tmp_211_, 32
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 114
# was:	li	_tmp_211_, 114
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 101
# was:	li	_tmp_211_, 101
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 115
# was:	li	_tmp_211_, 115
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 117
# was:	li	_tmp_211_, 117
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 108
# was:	li	_tmp_211_, 108
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 116
# was:	li	_tmp_211_, 116
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 32
# was:	li	_tmp_211_, 32
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 105
# was:	li	_tmp_211_, 105
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 115
# was:	li	_tmp_211_, 115
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 58
# was:	li	_tmp_211_, 58
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
	li	x12, 32
# was:	li	_tmp_211_, 32
	sb	x12, 0(x11)
# was:	sb	_tmp_211_, 0(_addr_210_)
	addi	x11, x11, 1
# was:	addi	_addr_210_, _addr_210_, 1
# 	mv	_let_t_207_,_tmp_208_
# 	mv	x10,_tmp_208_
	jal	p.putstring
# was:	jal	p.putstring, x10
	li	x10, 0
# was:	li	_arr_ind_214_, 0
	addi	x11, x18, 4
# was:	addi	_arr_data_215_, _let_arr_205_, 4
	bge	x10, x0, l.nonneg_218_
# was:	bge	_arr_ind_214_, x0, l.nonneg_218_
l.error_217_:
	li	x10, 44
# was:	li	x10, 44
	la	x11, m.BadIndex
# was:	la	x11, m.BadIndex
	j	p.RuntimeError
l.nonneg_218_:
	lw	x12, 0(x18)
# was:	lw	_size_216_, 0(_let_arr_205_)
	bge	x10, x12, l.error_217_
# was:	bge	_arr_ind_214_, _size_216_, l.error_217_
	slli	x10, x10, 2
# was:	slli	_arr_ind_214_, _arr_ind_214_, 2
	add	x11, x11, x10
# was:	add	_arr_data_215_, _arr_data_215_, _arr_ind_214_
	lw	x18, 0(x11)
# was:	lw	_tmp_213_, 0(_arr_data_215_)
# 	mv	_mainres_204_,_tmp_213_
	mv	x10, x18
# was:	mv	x10, _mainres_204_
	jal	p.putint
# was:	jal	p.putint, x10
	mv	x10, x18
# was:	mv	x10, _mainres_204_
	addi	x2, x2, 8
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