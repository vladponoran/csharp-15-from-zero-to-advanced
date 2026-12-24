#!/usr/bin/env dotnet
#:property Optimize=true
// Listing 46.5: why GC.Collect does not help
using System.Diagnostics;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string[] catalog = [.. Enumerable.Range(0, 1_000_000).Select(i => $"book {i}")];      // the data that the program needs all the time

Run("without help", collect: false);
Run("with GC.Collect after each request", collect: true);
GC.KeepAlive(catalog);

static void Run(string name, bool collect)
{
    GC.Collect();                                              // the same beginning for both
    int full = GC.CollectionCount(2), all = GC.CollectionCount(0);
    TimeSpan pause = GC.GetTotalPauseDuration();
    long start = Stopwatch.GetTimestamp();
    int length = 0;
    for (int request = 0; request < 200; request++)
    {
        for (int i = 0; i < 1_000; i++)
        {
            length += $"request {request}, line {i}".Length;   // garbage of a request
        }
        if (collect)
        {
            GC.Collect();
        }
    }
    Console.WriteLine($"{name}: {Stopwatch.GetElapsedTime(start).TotalMilliseconds:F0} ms, of which {(GC.GetTotalPauseDuration() - pause).TotalMilliseconds:F0} ms standing still");
    Console.WriteLine($"  {GC.CollectionCount(0) - all} collections, {GC.CollectionCount(2) - full} of them full ({length:N0} characters)");
}
