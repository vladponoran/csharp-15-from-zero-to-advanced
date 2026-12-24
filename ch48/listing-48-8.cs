// Listing 48.8: the conditions of #if
#define A
#define B
#define FALSE

#if A && B && !C
Console.WriteLine("A and B, but not C");
#endif
#if A || B && C
Console.WriteLine("&& binds more tightly than ||");
#endif
#if (A || B) && C
Console.WriteLine("never: C is not defined");
#endif
#if A == true && C == false
Console.WriteLine("A == true and C == false: allowed, and unnecessary");
#endif
#if A == B && C != A
Console.WriteLine("== compares: both are defined, or neither of them");
#endif
#if !A == C
Console.WriteLine("! binds more tightly than ==");
#endif
#if Net11_0 || DEBUGG
Console.WriteLine("never: two typing errors");
#else
Console.WriteLine("an unknown name is false, without a warning");
#endif
#if FALSE
Console.WriteLine("never, although FALSE has been defined");
#else
Console.WriteLine("a symbol with the name FALSE is of no use");
#endif
