// Listing 27.10: what immutability costs: adding one element at a time, and reading by index
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
const int N = 20_000;
var stopwatch = Stopwatch.StartNew();

var list = new List<int>();
for (int i = 0; i < N; i++)
{
    list.Add(i);                                         // O(1) amortized
}
Report("List<T>.Add", stopwatch);

var immutableList = ImmutableList<int>.Empty;
for (int i = 0; i < N; i++)
{
    immutableList = immutableList.Add(i);                // O(log n): a new path through the tree
}
Report("ImmutableList<T>.Add", stopwatch);

var immutableArray = ImmutableArray<int>.Empty;
for (int i = 0; i < N; i++)
{
    immutableArray = immutableArray.Add(i);              // O(n): copies the whole array
}
Report("ImmutableArray<T>.Add", stopwatch);

var builder = ImmutableArray.CreateBuilder<int>(N);
for (int i = 0; i < N; i++)
{
    builder.Add(i);                                      // O(1), like a list
}
ImmutableArray<int> built = builder.MoveToImmutable();
Report("ImmutableArray<T>.Builder", stopwatch);

long sum = 0;
for (int round = 0; round < 100; round++)
{
    for (int i = 0; i < N; i++)
    {
        sum += list[i];
    }
}
Report("List<T> indexer, x100", stopwatch);

for (int round = 0; round < 100; round++)
{
    for (int i = 0; i < N; i++)
    {
        sum += built[i];                                 // O(1): an array access
    }
}
Report("ImmutableArray<T> indexer, x100", stopwatch);

for (int round = 0; round < 100; round++)
{
    for (int i = 0; i < N; i++)
    {
        sum += immutableList[i];                         // O(log n): walks down the tree
    }
}
Report("ImmutableList<T> indexer, x100", stopwatch);
Console.WriteLine($"checksum {sum}, lengths {list.Count} {immutableList.Count} {immutableArray.Length} {built.Length}");

static void Report(string what, Stopwatch stopwatch)
{
    Console.WriteLine($"{what,-34}{stopwatch.Elapsed.TotalMilliseconds,8:0.0} ms");
    stopwatch.Restart();
}
