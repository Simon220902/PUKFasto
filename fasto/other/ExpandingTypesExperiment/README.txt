This project tests our Expanding Types algorithm using
property-based testing. The tests can be run by running
`dotnet run`. 

The number of tests run and the size of the
programs can be adjusted in main function of the file 
PropertyTesting.fasto by adjusting the arguments of 
`runPropertyBasedTestingN 100000 60 4 4 4`. 

The first argument is number of tests. 

Second argument is the limit for the monomorphizer when 
encountering a program with Expandning Types. 

The third, fourth and fifth argument are respectively 
the maximum number of functions, arity and number of 
function calls per function.
