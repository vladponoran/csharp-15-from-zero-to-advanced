// Listing 1.6: watching the JIT compiler work
using System.Runtime;

long before = JitInfo.GetCompiledMethodCount();
int result = Square(12);
long after = JitInfo.GetCompiledMethodCount();
Console.WriteLine($"Square(12) = {result}");
Console.WriteLine($"Methods compiled during the first call: {after - before}");

before = JitInfo.GetCompiledMethodCount();
result = Square(13);
after = JitInfo.GetCompiledMethodCount();
Console.WriteLine($"Square(13) = {result}");
Console.WriteLine($"Methods compiled during the second call: {after - before}");

static int Square(int n) => n * n;
