// Listing 39.15: any calculation as an atomic step: read, calculate, and store only if nobody was faster
using System.Collections.Immutable;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

double price = 100;
await ManyAsync(_ => Atomic.Update(ref price, p => p * 1.001));
Console.WriteLine($"1000 increases of 0.1 %: {price:F6}, expected {100 * Math.Pow(1.001, 1000):F6}");

int highest = 0;
await ManyAsync(n => Atomic.Max(ref highest, n * 37 % 1009));
Console.WriteLine($"highest: {highest}, expected {Enumerable.Range(0, 1000).Max(n => n * 37 % 1009)}");

ImmutableList<int> visitors = [];
await ManyAsync(n => ImmutableInterlocked.Update(ref visitors, list => list.Add(n)));
Console.WriteLine($"visitors: {visitors.Count}, different: {visitors.Distinct().Count()}");

// Calls the action 1000 times, from ten tasks
static Task ManyAsync(Action<int> action) => Task.WhenAll(Enumerable.Range(0, 10).Select(t => Task.Run(() =>
{
    for (int i = 0; i < 100; i++)
    {
        action(t * 100 + i);
    }
})));

static class Atomic
{
    public static double Update(ref double location, Func<double, double> change)
    {
        double seen = Volatile.Read(ref location);
        while (true)
        {
            double wanted = change(seen);                      // may be calculated more than once
            double found = Interlocked.CompareExchange(ref location, wanted, seen);
            if (BitConverter.DoubleToInt64Bits(found) == BitConverter.DoubleToInt64Bits(seen))
            {
                return wanted;                                 // nobody had changed it: stored
            }
            seen = found;                                      // somebody was faster: again, with the new value
        }
    }

    public static void Max(ref int location, int candidate)
    {
        int seen = Volatile.Read(ref location);
        while (candidate > seen)                               // nothing to do if the present value is larger
        {
            int found = Interlocked.CompareExchange(ref location, candidate, seen);
            if (found == seen)
            {
                return;
            }
            seen = found;
        }
    }
}
