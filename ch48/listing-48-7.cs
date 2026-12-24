// Listing 48.7: symbols from the build
#:property DefineConstants=$(DefineConstants);EVENING;SELF_SERVICE

#if EVENING
Console.WriteLine("EVENING: the lights are on");
#endif
#if SELF_SERVICE
Console.WriteLine("SELF_SERVICE: readers use the machine");
#endif
#if DEBUG
Console.WriteLine("DEBUG is still there");
#else
Console.WriteLine("DEBUG has disappeared");
#endif
