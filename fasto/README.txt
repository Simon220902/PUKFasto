# The Fasto Compiler (v1.0, 2024-04-28)

The report-pdf, `IPS_report` by Simon Lykke Andersen, explaining the 
implementation prior to the new extensions can be found the folder `doc` along 
with the assignment-description pdf `GroupProj-2024.pdf` for that project.

This is the compiler for the extended Fasto programming language, now
with Algebraic DataTypes, Polymorphism, Type Aliases and +8 function
arguments and return values.  

The source code resides in the `Fasto` directory.

Note that you need the .NET 8.0 SDK (*not* a Mono-based F#) installed
on your machine, with the `dotnet` executable in your search path.
Additionally, you should have `bash` to execute the various test
scripts, and the Java Runtime Environment (full SDK not needed) to run
the RARS simulator.

To build the compiler, run `make` (or just `dotnet build Fasto`).

To interpret, compile, or optimize a Fasto program, run `bin/fasto.sh`.

To execute a compiled program (in RISC-V assembly), run `bin/rars.sh`.

To compile and immediately execute a Fasto program, run `bin/compilerun.sh`.

To run all tests from the `tests` directory (or some other), run
`bin/runtests.sh`. Use `-i` to run in interpreted mode, and `-o` to
turn on the optimizations in the compiler.

To run all tests in the repository, run `bin/runalltests.sh`. 
This runs all tests in the folders newtests and tests 
compiled, compiled with optimizations and interpreted.

In the folder other/ExpandingTypesExperiment the project for running 
property-based testing on our Expanding Types algorithm can be found.
