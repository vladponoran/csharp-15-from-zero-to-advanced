// Listing 43.17: how long did it take?
#:property Optimize=true
using System.Diagnostics;

long begin = Stopwatch.GetTimestamp();
await Task.Delay(200);
TimeSpan elapsed = Stopwatch.GetElapsedTime(begin);
Console.WriteLine($"a pause of 200 ms took {elapsed.TotalMilliseconds:0.0} ms");

// The smallest steps in which each clock moves
Console.WriteLine($"steps of DateTime.UtcNow:           {SmallestStep(() => DateTime.UtcNow.Ticks) / 10.0:0.0} microseconds");
Console.WriteLine($"steps of Stopwatch.GetTimestamp:    {SmallestStep(Stopwatch.GetTimestamp) * 1e6 / Stopwatch.Frequency:0.0} microseconds");
Console.WriteLine($"steps of Environment.TickCount64:   {SmallestStep(() => Environment.TickCount64)} milliseconds");

static long SmallestStep(Func<long> clock)
{
    long smallest = long.MaxValue;
    for (int i = 0; i < 20; i++)
    {
        long first = clock(), next;
        while ((next = clock()) == first)
        {
        }
        smallest = Math.Min(smallest, next - first);
    }
    return smallest;
}
