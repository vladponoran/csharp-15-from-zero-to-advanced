// Listing 6.23: the cost of building a string in a loop
using System.Text;

const int Count = 10_000;

long before = GC.GetAllocatedBytesForCurrentThread();
string concatenated = "";
for (int i = 0; i < Count; i++)
{
    concatenated += "x";
}
long concatBytes = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
StringBuilder builder = new();
for (int i = 0; i < Count; i++)
{
    builder.Append('x');
}
string built = builder.ToString();
long builderBytes = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
string repeated = new string('x', Count);
long directBytes = GC.GetAllocatedBytesForCurrentThread() - before;

Console.WriteLine($"Same result: {concatenated == built && built == repeated}, length {built.Length}");
Console.WriteLine($"+= in a loop:   about {concatBytes / 1_000_000.0:F0} MB allocated");
Console.WriteLine($"StringBuilder:  about {builderBytes / 1000.0:F0} KB allocated");
Console.WriteLine($"new string(...): about {directBytes / 1000.0:F0} KB allocated");
