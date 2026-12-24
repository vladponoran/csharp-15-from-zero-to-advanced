// Listing 39.21: a loop whose rounds are divided among the processors
#:property Optimize=true
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int Limit = 5_000_000;
double sequential = 0;

Measure("for", () =>
{
    int found = 0;
    for (int n = 2; n < Limit; n++)
    {
        if (IsPrime(n))
        {
            found++;
        }
    }
    return found;
});

Measure("Parallel.For, Interlocked", () =>
{
    int found = 0;
    Parallel.For(2, Limit, n =>
    {
        if (IsPrime(n))
        {
            Interlocked.Increment(ref found);
        }
    });
    return found;
});

Measure("Parallel.For, subtotals", () =>
{
    int found = 0;
    Parallel.For(2, Limit,
        () => 0,                                               // the subtotal of a new worker
        (n, state, subtotal) => IsPrime(n) ? subtotal + 1 : subtotal,
        subtotal => Interlocked.Add(ref found, subtotal));     // once for each worker, at its end
    return found;
});

void Measure(string label, Func<int> count)
{
    count();                                                   // a first round, for the compiler
    var watch = Stopwatch.StartNew();
    int found = count();
    double time = watch.Elapsed.TotalMilliseconds;
    sequential = sequential == 0 ? time : sequential;
    Console.WriteLine($"{label,-26} {found:N0} primes, {time,5:F0} ms, {sequential / time,4:F1} times as fast");
}

static bool IsPrime(int n)
{
    for (int d = 2; d <= n / d; d++)
    {
        if (n % d == 0)
        {
            return false;
        }
    }
    return true;
}
