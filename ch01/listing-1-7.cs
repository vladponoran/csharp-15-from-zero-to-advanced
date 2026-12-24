// Listing 1.7: JIT or Native AOT?
using System.Runtime;

long jitted = JitInfo.GetCompiledMethodCount();
Console.WriteLine($"Methods compiled by the JIT so far: {jitted}");
Console.WriteLine(jitted > 0
    ? "This program is running on the JIT compiler."
    : "This program was compiled ahead of time to native code.");
