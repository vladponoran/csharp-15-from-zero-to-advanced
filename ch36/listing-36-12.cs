// Listing 36.12: one computation, split into tasks that share nothing
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int Limit = 6_000_000;
CountPrimes(0, 200_000);                                       // warm up the JIT compiler
Console.WriteLine($"processors: {Environment.ProcessorCount}, numbers below {Limit:N0}");

double baseline = 0;
foreach (int parts in new[] { 1, 2, 4, 8, 16, 64 })
{
    var watch = Stopwatch.StartNew();
    int size = Limit / parts;
    var tasks = new Task<int>[parts];
    for (int p = 0; p < parts; p++)
    {
        int from = p * size;                                   // declared in the loop: one pair per task
        int to = p == parts - 1 ? Limit : from + size;
        tasks[p] = Task.Run(() => CountPrimes(from, to));
    }
    Task.WaitAll(tasks);
    int total = tasks.Sum(t => t.Result);                      // combined by one thread, after the others
    double ms = watch.Elapsed.TotalMilliseconds;
    baseline = parts == 1 ? ms : baseline;
    Console.WriteLine($"{parts,3} task(s): {total:N0} primes in {ms,6:F0} ms, {baseline / ms:F1} times faster");
}

static int CountPrimes(int from, int to)
{
    int count = 0;                                             // local: each task counts in its own variable
    for (int n = Math.Max(from, 2); n < to; n++)
    {
        if (IsPrime(n))
        {
            count++;
        }
    }
    return count;
}

static bool IsPrime(int n)
{
    if (n % 2 == 0)
    {
        return n == 2;
    }
    for (int d = 3; d * d <= n; d += 2)
    {
        if (n % d == 0)
        {
            return false;
        }
    }
    return true;
}
