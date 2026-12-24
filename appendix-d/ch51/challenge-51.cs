#:property PublishAot=false
// Challenge 51: a small BenchmarkDotNet
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string[] words = [.. Enumerable.Range(0, 200).Select(i => $"word{i}")];
int[] numbers = [.. Enumerable.Range(0, 1_000)];
double number = 1234.5;

Console.WriteLine($"{"what",-22} {"calls",11} {"mean",12} {"margin",11} {"bytes",9}");
Bench.Measure("nothing", () => 0);
Bench.Measure("square root", () => Math.Sqrt(number));
Bench.Measure("sum of 1,000 numbers", () => numbers.Sum());
Bench.Measure("200 words with Join", () => string.Join("", words));
Bench.Measure("200 words with +=", () =>
{
    string text = "";
    foreach (string word in words)
    {
        text += word;
    }
    return text;
});

public static class Bench
{
    private const int Rounds = 15;
    private static readonly TimeSpan roundTime = TimeSpan.FromMilliseconds(100);

    public static void Measure<T>(string what, Func<T> work)
    {
        // 1. How many calls fill a round? Doubling them until it is long enough warms the method up at the same time.
        long calls = 1;
        while (Time(work, calls) < roundTime.TotalNanoseconds / 2)
        {
            calls *= 2;
        }
        // 2. Wait until the JIT compiler has finished: three rounds in a row that do not become clearly faster
        double best = double.MaxValue;
        for (int quiet = 0; quiet < 3;)
        {
            double time = Time(work, calls);
            quiet = time > best * 0.97 ? quiet + 1 : 0;
            best = Math.Min(best, time);
        }
        // 3. The measurement itself: many calls per round, several rounds, and the empty loop subtracted
        double[] results = new double[Rounds];
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < Rounds; i++)
        {
            results[i] = Time(work, calls) / calls;
        }
        double bytes = (GC.GetAllocatedBytesForCurrentThread() - before) / (double)(calls * Rounds);
        double empty = Enumerable.Range(0, 5).Min(_ => Time(Empty<T>.Call, calls)) / calls;

        // 4. The mean, and a margin that says how far the truth may be away: 2.98 belongs to 15 rounds and 99 %
        double mean = results.Average();
        double deviation = Math.Sqrt(results.Sum(r => (r - mean) * (r - mean)) / (Rounds - 1));
        double margin = 2.98 * deviation / Math.Sqrt(Rounds);
        Console.WriteLine($"{what,-22} {calls,11:N0} {Math.Max(0, mean - empty),9:N2} ns {margin,8:N2} ns {bytes,9:N0}");
    }

    // Nanoseconds for all the calls together. The results are given to a method that the JIT compiler cannot look into.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static double Time<T>(Func<T> work, long calls)
    {
        long start = Stopwatch.GetTimestamp();
        for (long i = 0; i < calls; i++)
        {
            Keep(work());
        }
        return Stopwatch.GetElapsedTime(start).TotalNanoseconds;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Keep<T>(T value) { }

    private static class Empty<T>
    {
        public static readonly Func<T?> Call = static () => default;
    }
}
