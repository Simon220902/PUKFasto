module ExamplesProgs
open ExperimentAbSyn

// Filinski example:
// main<<0>> = {f<<int, int>>}
// f<<2>>    = {f<<int, [V0]>>}
let filinski_prog = [("main", 0, [("f", [C ("int", []); C ("int", [])])])
                    ;("f", 2, [("f", [C ("int", []); C ("arr", [V 0])])])]

// // Altered filinski example: (Which should fail)
// main<<0>> = {f<<int, int>>}
// f<<2>>    = {f<<V1, [V0]>>}
let altered_filinski_prog = [("main", 0, [("f", [C ("int", []); C ("int", [])])])
                            ;("f", 2, [("f", [V 1; C ("arr", [V 0])])])]

// Let pathological program
// main<<0>>  = {expTp<<int>>}
// expTp<<1>> = {expTp<<(V0, V0)>>}
let pathological_prog = [("expTp", 1, [("expTp", [C ("tuple", [V 0; V 0])])])
                        ;("main", 0, [("expTp", [C ("int", [])])])]

// Filinski example 2:
// main<0> = f<int>
// f<1> = g<[V0]>
// g<1> = g<[int]>
// This example is good because here no matter what type parameters are used in g it doesn't really matter.
let my_prog =
    [("main", 0, [("f", [C ("int", [])])]);
     ("f", 1, [("g", [C ("array", [V 0])])]);
     ("g", 1, [("g", [C ("array", [C ("int", [])])])])]

// main<<0>> = f1<<int, int>> | f2<<int, int, int>>

// f0<<3>> = f1<<TpVar(1), TpVar(0)>>

// f1<<2>> = f0<<arr<<TpVar(0)>>, TpVar(0), TpVar(1)>>

// f2<<3>> = f1<<opt<<arr<<opt<<TpVar(2)>>>>>>, arr<<TpVar(1)>>>>

// let prog = [("main",0, [("f1", [C ("int",[]) ; C ("int",[])])])
//             // ("main",0, [("f1", [C ("int",[]) ; C ("int",[])]) ; ("f2", [C ("int",[]) ; C ("int",[]) ; C ("int",[])])])
//            ;("f0", 3, [("f1", [V 1 ; V 0])])
//            ;("f1", 2, [("f0", [ C ("arr", [V 0]) ; V 0 ; V 1 ])])
//         //    ;("f2", 3, [("f1", [C ("opt", [C ("arr", [C ("opt", [V 2])])]) ; C ("arr", [V 1])])])
//            ;("f2", 3, [("f1", [C ("opt", [V 2]) ; C ("arr", [V 1])])])
//            ]

// f2<<2>> = f2<<TpVar(1), TpVar(0)>>
// f3<<2>> = f2<<Option<<List<<TpVar(1)>>>>, TpVar(1)>>
// main<<0>> = f3<<Int, Int>>
// let prog = [("f2", 2, [("f2", [V 1; V 0])]);
//             ("f3", 2, [("f2", [C ("Option", [C ("List", [V 1])]); V 1])]);
//             ("main", 0, [("f3", [C ("Int", []); C ("Int", [])])])]
// printfn "%s\n" (ppProg prog)
// propertyBasedTestProg prog


// The program with most functions after monomorphization was following with 369 functions: (arity max 4!!!)
// [("main", 0, [("f1", [C ("Int", []); C ("Int", []); C ("Int", [])])]);
//  ("f2", 3,
//   [("f1", [V 0; V 1; V 1]); ("f1", [V 1; V 1; V 2]);
//    ("f0", [V 2; C ("List", [V 1]); C ("List", [C ("List", [V 0])])])]);
//  ("f1", 3,
//   [("f0", [V 0; C ("Option", [C ("List", [C ("Option", [V 0])])]); V 0]);
//    ("f0", [C ("Option", [V 1]); C ("Option", [C ("List", [V 0])]); V 0])]);
//  ("f0", 3,
//   [("f2", [C ("List", [C ("Int", [])]); C ("Int", []); V 1]);
//    ("f2", [C ("List", [C ("Option", [C ("Int", [])])]); V 2; V 0]);
//    ("f0", [V 0; V 1; C ("List", [C ("Int", [])])])])]