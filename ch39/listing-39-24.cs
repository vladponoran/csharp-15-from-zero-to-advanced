// Listing 39.24: when the rounds are too small
#:property Optimize=true
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int[] pages = [.. Enumerable.Range(0, 20_000_000).Select(i => i % 700 + 100)];
double sequential = 0;

Measure("for", () =>
{
    long sum = 0;
    for (int i = 0; i < pages.Length; i++)
    {
        sum += pages[i];
    }
    return sum;
});

Measure("Parallel.For, one element per call", () =>
{
    long sum = 0;
    Parallel.For(0, pages.Length, () => 0L, (i, _, mine) => mine + pages[i], mine => Interlocked.Add(ref sum, mine));
    return sum;
});

Measure("Parallel.ForEach, a range per call", () =>
{
    long sum = 0;
    Parallel.ForEach(Partitioner.Create(0, pages.Length), range =>
    {
        long mine = 0;
        for (int i = range.Item1; i < range.Item2; i++)        // from Item1 up to, not including, Item2
        {
            mine += pages[i];
        }
        Interlocked.Add(ref sum, mine);
    });
    return sum;
});

void Measure(string label, Func<long> add)
{
    double best = double.MaxValue;
    long sum = 0;
    for (int round = 0; round < 20; round++)
    {
        var watch = Stopwatch.StartNew();
        sum = add();
        best = Math.Min(best, watch.Elapsed.TotalMilliseconds);
    }
    sequential = sequential == 0 ? best : sequential;
    Console.WriteLine($"{label,-35} {sum:N0}  {best,5:F1} ms, {sequential / best,4:F1} times as fast");
}
