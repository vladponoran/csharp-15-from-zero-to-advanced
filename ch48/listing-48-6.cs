// Listing 48.6: a program that knows how it was built
#:property TargetFrameworks=net10.0;net11.0
using System.Reflection;

#if DEBUG
const string Configuration = "Debug";
#elif RELEASE
const string Configuration = "Release";
#else
const string Configuration = "something else";
#endif

#if NET11_0_OR_GREATER
const string Platform = ".NET 11 or later";
#elif NET10_0_OR_GREATER
const string Platform = ".NET 10";
#else
#error This program needs .NET 10 or later.
#endif

Console.WriteLine($"compiled for {Platform}, configuration {Configuration}");
Console.WriteLine($"running on .NET {Environment.Version.Major}");
Console.WriteLine($"a constant string: {Configuration.Length} characters, decided by the compiler");
Console.WriteLine($"in the metadata: {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration}");
