// Listing 48.12: what the compiler still reads in the skipped part
#if NEVER
#ifdef OLD
#endif
#endif

#if NEVER
string sample = """
#endif
""";
#endif

Console.WriteLine("never built");
