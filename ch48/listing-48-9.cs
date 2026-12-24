// Listing 48.9: conditions that the compiler refuses
#define VERSION

#if 1
#endif
#if VERSION >= 11
#endif
#if VERSION == 11
#endif
#if "DEBUG"
#endif
#if VERSION & DEBUG
#endif
#if (VERSION
#endif
#if defined(VERSION)
#endif
#if
#endif

Console.WriteLine("never built");
