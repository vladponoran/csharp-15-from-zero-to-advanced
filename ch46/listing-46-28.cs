#!/usr/bin/env dotnet
#:property Optimize=true
// Listing 46.28: large structs without copies
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var readings = new Reading[1_000];
foreach (ref Reading r in readings.AsSpan())
{
    r.Temperature = 20;                                        // the element itself: with foreach over the array, this is error CS1654
}
Console.WriteLine($"one reading: {Unsafe.SizeOf<Reading>()} bytes, the last temperature: {readings[^1].Temperature}");

Time("by value", () =>
{
    double sum = 0;
    foreach (ref readonly Reading r in readings.AsSpan())
    {
        sum += ByValue(r);
    }
    return sum;
});
Time("with in", () =>
{
    double sum = 0;
    foreach (ref readonly Reading r in readings.AsSpan())
    {
        sum += ByReference(in r);
    }
    return sum;
});

// A copy that nobody has asked for
var clicker = new Clicker();
Click(ref clicker);
ClickIn(in clicker);
Console.WriteLine($"clicks after a call with ref and one with in: {clicker.Count}");

static void Click(ref Clicker c) => c.Click();
static void ClickIn(in Clicker c) => c.Click();                // Click could change c, so the compiler calls it on a copy

[MethodImpl(MethodImplOptions.NoInlining)]
static double ByValue(Reading r) => r.Temperature;

[MethodImpl(MethodImplOptions.NoInlining)]
static double ByReference(in Reading r) => r.Temperature;

static void Time(string name, Func<double> work)
{
    for (int i = 0; i < 1_000; i++)
    {
        work();                                                // the first calls are slower
    }
    Thread.Sleep(200);                                         // time for the runtime to optimize what runs often
    long start = Stopwatch.GetTimestamp();
    double sum = 0;
    for (int i = 0; i < 10_000; i++)
    {
        sum += work();
    }
    Console.WriteLine($"{name,-9} {Stopwatch.GetElapsedTime(start).TotalMilliseconds,4:F0} ms for ten million calls, sum {sum:N0}");
}

struct Clicker
{
    public int Count { get; private set; }

    public void Click() => Count++;
}

struct Reading
{
    public double Temperature { get; set; }
    public double Humidity { get; set; }
    public (decimal, decimal, decimal, decimal, decimal, decimal, decimal) Others { get; set; }      // seven more measurements
}
