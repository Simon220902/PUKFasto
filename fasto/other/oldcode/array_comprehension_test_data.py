cphinp1_1 = [i for i in range(10)]
array_cph1 = list(map(lambda k: k-(k//2), [v*v for v in cphinp1_1]))
print(f"Array cph1: {array_cph1}")

cphinp2_1 = [i*i for i in range(10)]
cphinp2_2 = [i for i in range(4)]
cphinp2_3 = [i*i*i for i in range(2)]
array_cph2 = list(map(lambda k: k*2,
                      [a*a+b*a-a*b*c for a in cphinp2_1
                                     for b in cphinp2_2
                                     for c in cphinp2_3]))
print(f"Array cph2: {array_cph2}")

dif_type_cphinp1 = [chr(i+65) for i in range(26)]
dif_type_cphinp2 = [i*(97-65) for i in range(2)]
dif_type_array_cph = list(map(chr, [ ord(base_letter)+small_or_upper
                                    for base_letter in dif_type_cphinp1
                                    for small_or_upper in dif_type_cphinp2]))
print(f"Dif type array cph: {dif_type_array_cph}")

shadowing_chpinp1 = [i for i in range(3)]
shadowing_chpinp2 = [i+100 for i in range(3)]
shadowing_array_cph = [i for i in shadowing_chpinp1
                         for i in shadowing_chpinp2]
print(f"Shadowing array cph: {shadowing_array_cph}")

print("EXPECTED TEST OUTPUT:")
for i in array_cph1: print(i)
print("\n")
for i in array_cph2: print(i)
print("\n")
for i in dif_type_array_cph: print(i)
print("\n")