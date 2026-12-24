// Listing 48.3: a symbol of this file
#define PRICES
#define PRICES                                          // a second time: no effect
#undef DISCOUNT                                         // never defined: no effect either
#undef DEBUG                                            // the build defines it, and this file does without it

#if PRICES
Console.WriteLine("PRICES is defined");
#endif
#if DISCOUNT
Console.WriteLine("DISCOUNT is defined");
#endif
#if DEBUG
Console.WriteLine("DEBUG is defined");
#else
Console.WriteLine("DEBUG is not defined here");
#endif
#if prices
Console.WriteLine("prices is defined");
#else
Console.WriteLine("prices is not defined: upper and lower case matter");
#endif

string PRICES = "a variable with the same name";        // no conflict: symbols live in a world of their own
Console.WriteLine(PRICES);
