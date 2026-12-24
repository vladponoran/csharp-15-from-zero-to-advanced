// Listing 19.19: what boxing costs: time and memory
using System.Diagnostics;

const int Size = 1_000_000;
const int Rounds = 20;

Stopwatch watch = Stopwatch.StartNew();
long before = GC.GetAllocatedBytesForCurrentThread();
long total = 0;
for (int round = 0; round < Rounds; round++)
{
    int[] values = new int[Size];
    for (int i = 0; i < Size; i++)
    {
        values[i] = i % 100;
    }
    for (int i = 0; i < Size; i++)
    {
        total += values[i];
    }
}
Report("int[]", watch, before, total);

watch.Restart();
before = GC.GetAllocatedBytesForCurrentThread();
total = 0;
for (int round = 0; round < Rounds; round++)
{
    object[] values = new object[Size];
    for (int i = 0; i < Size; i++)
    {
        values[i] = i % 100;                  // a box for every element
    }
    for (int i = 0; i < Size; i++)
    {
        total += (int)values[i];              // an unboxing for every element
    }
}
Report("object[]", watch, before, total);

static void Report(string label, Stopwatch watch, long before, long total)
{
    long megabytes = (GC.GetAllocatedBytesForCurrentThread() - before) / 1_000_000;
    Console.WriteLine($"{label,-9}{watch.ElapsedMilliseconds,6} ms {megabytes,6} MB allocated   (sum {total})");
}
