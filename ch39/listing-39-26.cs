// Listing 39.26: a LINQ query on several processors
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int[] numbers = [.. Enumerable.Range(1, 12)];
var watch = Stopwatch.StartNew();
Console.WriteLine($"LINQ:      {string.Join(" ", numbers.Select(Slow))}  about {About(watch),4} ms");
watch.Restart();
Console.WriteLine($"PLINQ:     {string.Join(" ", numbers.AsParallel().Select(Slow))}  about {About(watch),4} ms");
watch.Restart();
Console.WriteLine($"AsOrdered: {string.Join(" ", numbers.AsParallel().AsOrdered().Select(Slow))}  about {About(watch),4} ms");

// Operators without side effects need no precautions, and the result does not depend on the order
var query = from n in Enumerable.Range(1, 200_000).AsParallel().WithDegreeOfParallelism(4)
            where n % 7 == 0
            group n by n % 10 into digit
            orderby digit.Key
            select $"{digit.Key}:{digit.Count()}";
Console.WriteLine($"grouped:   {string.Join(" ", query)}");

// A fold in parallel: a subtotal for each worker, and a function that combines the subtotals
var (count, sum) = Enumerable.Range(1, 1_000_000).AsParallel().Aggregate(
    () => (Count: 0, Sum: 0L),
    (part, n) => (part.Count + 1, part.Sum + n),
    (a, b) => (a.Count + b.Count, a.Sum + b.Sum),
    total => total);
Console.WriteLine($"average:   {sum / (double)count}");

try
{
    Console.WriteLine(numbers.AsParallel().Select(n => 10 / (n - 5)).Sum());
}
catch (AggregateException e)
{
    Console.WriteLine($"failure:   {e.GetType().Name}, {e.InnerException!.GetType().Name}");
}

static int Slow(int n)
{
    Thread.Sleep(n % 3 * 100 + 100);                            // some elements need more time than others
    return n * n;
}

static long About(Stopwatch watch) => (watch.ElapsedMilliseconds + 20) / 100 * 100;            // rounded
