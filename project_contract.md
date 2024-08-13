# OPLYSNINGER OM PROJEKTETS FOKUS
## Projektets titel/emne:
Expanding the Fasto language with product types, sum types and polymorphism.

## Nærmere beskrivelse:
This project will consist of expanding the Fasto language (from the IPS course) to include product types, sum types, and polymorphism.

The Fasto language is a simple, strongly-typed, first-order functional language with second order array combinators but with limited expressivity due to the limited type system.
This expressiveness (in terms of the type system) is what we would like to expand in the Fasto language.

We will do this by adding features included in many other strongly-typed functional programming languages e.g. languages in the ML-family.


Initially the features listed will be prototyped in the interpreter before moving on to implement the features one-by-one in the compiler.

The order in which the features will be implemented is first the addition of product types alongside pattern matching on tuples to deconstruct them.
The second feature to be added can be either sum types or polymorphism.
The further addition of sum types and the associated expansion of pattern matching with case-of-statements will allow the user to express themselves and model their data much more precisely and effectively.
Polymorphism adds more expressiveness in both the modelling of data as well as in the design of functions since the same function can be used for different types. We intend to add polymorphism through monomorphization.

If time permits an obvious expansion to the plan above would be the addition of type inference.
Additionally adding garbage collection could make the language properly useful. Though this addition would be extensive and probably implausible within the time frame of the project. 




# OPLYSNINGER OM VEJLEDNINGSFORLØB
## Angiv hvor mange timer det forventes, at der vejledes:
15

## Angiv hvor ofte det forventes, at I skal mødes (fastlæg evt. en mødeplan):
En gang om ugen til hver anden uge.

## Angiv hvad der forventes af vejleder til møderne:
Det forventes at vejleder har læst planen for mødet sendt af de studerende og forberedt sig på planens indhold.

## Angiv hvad for forventes af de(n) studerende til møderne:
Det forventes at de studerende dagen før sender et oplæg for hvad de ønsker at mødet skal omhandle og hvad de studerende har formået siden sidste møde.

## Andet:
Kommunikation kommer til at foregå på mail og via github da projektet også består af en ikke triviel implementeringsdel.
