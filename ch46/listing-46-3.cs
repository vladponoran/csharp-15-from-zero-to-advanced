#!/usr/bin/env dotnet
#:property Optimize=true
// Listing 46.3: objects that die young, and objects that stay
using System.Globalization;
using System.Runtime.CompilerServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
const int Count = 5_000_000;
var kept = new Position[Count];

Measure("5 million that die at once", () =>
{
    for (int i = 0; i < Count; i++)
    {
        Use(new Position(i, i));
    }
});
Measure("5 million that stay", () =>
{
    for (int i = 0; i < Count; i++)
    {
        kept[i] = new Position(i, i);
    }
});
GC.KeepAlive(kept);

static void Measure(string name, Action work)
{
    int gen0 = GC.CollectionCount(0), gen1 = GC.CollectionCount(1), gen2 = GC.CollectionCount(2);
    long bytes = GC.GetAllocatedBytesForCurrentThread();
    TimeSpan pause = GC.GetTotalPauseDuration();
    work();
    Console.WriteLine($"{name}: {(GC.GetAllocatedBytesForCurrentThread() - bytes) / 1_000_000} MB");
    // The counter of a generation includes the collections of the higher ones
    Console.WriteLine($"  collections: {GC.CollectionCount(0) - gen0} in all, {GC.CollectionCount(1) - gen1} of them also of generation 1, {GC.CollectionCount(2) - gen2} also of generation 2");
    Console.WriteLine($"  the program stood still for {(GC.GetTotalPauseDuration() - pause).TotalMilliseconds:F1} ms");
}

[MethodImpl(MethodImplOptions.NoInlining)]                     // so that the compiler really creates the object
static void Use(Position p) { }

sealed record Position(int X, int Y);
