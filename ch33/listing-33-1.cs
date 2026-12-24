// Listing 33.1: an operator of our own: Scan, the running version of Aggregate, and Pairwise
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

decimal[] sales = [120m, 80m, 150m, 95m, 210m];

// Aggregate returns only the final total; Scan returns every intermediate total
Console.WriteLine($"Aggregate:      {sales.Aggregate(0m, (sum, s) => sum + s)}");
Console.WriteLine($"Scan:           {string.Join(" ", sales.Scan(0m, (sum, s) => sum + s))}");
Console.WriteLine($"Scan (max):     {string.Join(" ", sales.Scan(decimal.MinValue, Math.Max))}");
Console.WriteLine($"Pairwise:       {string.Join(" ", sales.Pairwise((a, b) => b - a))}");

// It composes with LINQ's operators like any other: the first day on which the total passes 300
var firstOver = sales.Scan(0m, (sum, s) => sum + s).Index().First(p => p.Item > 300m);
Console.WriteLine($"total > 300 on day {firstOver.Index + 1}, with {firstOver.Item}");

// Deferred and streaming: it reads one item for each result, so it works on an endless sequence
int reads = 0;
IEnumerable<int> Naturals()
{
    for (int n = 1; ; n++)
    {
        reads++;
        yield return n;
    }
}
var triangles = Naturals().Scan(0, (sum, n) => sum + n);
Console.WriteLine($"defined, reads so far: {reads}");
Console.WriteLine($"first 6:        {string.Join(" ", triangles.Take(6))}, reads: {reads}");

// The arguments are checked at the call, not at the first MoveNext
try
{
    var broken = sales.Scan(0m, null!);
    Console.WriteLine("no exception at the call");
}
catch (ArgumentNullException e)
{
    Console.WriteLine($"at the call:    {e.GetType().Name} for '{e.ParamName}'");
}

static class SequenceOperators
{
    extension<T>(IEnumerable<T> source)
    {
        // Every intermediate result of a left fold, starting from seed (which is not itself returned)
        public IEnumerable<TAccumulate> Scan<TAccumulate>(TAccumulate seed, Func<TAccumulate, T, TAccumulate> func)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(func);
            return ScanIterator(source, seed, func);

            static IEnumerable<TAccumulate> ScanIterator(IEnumerable<T> source, TAccumulate state, Func<TAccumulate, T, TAccumulate> func)
            {
                foreach (T item in source)
                {
                    state = func(state, item);
                    yield return state;
                }
            }
        }

        // Each item combined with the one before it: n items give n - 1 results
        public IEnumerable<TResult> Pairwise<TResult>(Func<T, T, TResult> selector)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(selector);
            return PairwiseIterator(source, selector);

            static IEnumerable<TResult> PairwiseIterator(IEnumerable<T> source, Func<T, T, TResult> selector)
            {
                bool hasPrevious = false;
                T previous = default!;
                foreach (T item in source)
                {
                    if (hasPrevious)
                    {
                        yield return selector(previous, item);
                    }
                    previous = item;
                    hasPrevious = true;
                }
            }
        }
    }
}
