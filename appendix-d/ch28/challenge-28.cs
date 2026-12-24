// Challenge 28: merging two sorted sequences lazily
Console.WriteLine(string.Join(" ", Sorted.Merge([1, 4, 9, 12], [2, 3, 10], Comparer<int>.Default)));
Console.WriteLine(string.Join(" ", Sorted.Merge(["Dune", "emma"], ["Emma", "walden"], StringComparer.OrdinalIgnoreCase)));
Console.WriteLine($"[{string.Join(" ", Sorted.Merge([], [5, 6], Comparer<int>.Default))}]");

// Two endless sorted sequences: multiples of 3 and multiples of 5, merged, first 10.
int count = 0;
foreach (int n in Sorted.Merge(Traced("x3", 3), Traced("x5", 5), Comparer<int>.Default))
{
    Console.Write($"{n} ");
    if (++count == 10) break;                           // Dispose reaches both sources
}
Console.WriteLine();

static IEnumerable<int> Traced(string name, int step)
{
    try
    {
        for (int n = step; ; n += step) yield return n;
    }
    finally
    {
        Console.Write($"[{name} closed] ");
    }
}

static class Sorted
{
    public static IEnumerable<T> Merge<T>(IEnumerable<T> first, IEnumerable<T> second, IComparer<T> comparer)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        ArgumentNullException.ThrowIfNull(comparer);
        return MergeCore(first, second, comparer);
    }

    private static IEnumerable<T> MergeCore<T>(IEnumerable<T> first, IEnumerable<T> second, IComparer<T> comparer)
    {
        IEnumerator<T> a = first.GetEnumerator();
        try
        {
            IEnumerator<T> b = second.GetEnumerator();
            try
            {
                bool hasA = a.MoveNext(), hasB = b.MoveNext();
                while (hasA && hasB)
                {
                    if (comparer.Compare(a.Current, b.Current) <= 0)   // <=: equal elements of first come first
                    {
                        yield return a.Current;
                        hasA = a.MoveNext();
                    }
                    else
                    {
                        yield return b.Current;
                        hasB = b.MoveNext();
                    }
                }
                while (hasA)
                {
                    yield return a.Current;
                    hasA = a.MoveNext();
                }
                while (hasB)
                {
                    yield return b.Current;
                    hasB = b.MoveNext();
                }
            }
            finally
            {
                b.Dispose();
            }
        }
        finally
        {
            a.Dispose();
        }
    }
}
