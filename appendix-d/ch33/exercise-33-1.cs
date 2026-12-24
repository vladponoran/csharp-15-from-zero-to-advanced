// Exercise 33.1: operators of our own: ChunkBy, Interleave and IndexOf
string[] log = ["info", "info", "warn", "error", "error", "error", "info", "warn", "warn"];

// (a) ChunkBy: runs of consecutive items with the same key (unlike GroupBy, which collects all of them)
foreach (var (key, items) in log.ChunkBy(l => l))
{
    Console.Write($"{key}x{items.Length} ");
}
Console.WriteLine();
Console.WriteLine($"GroupBy for comparison: {string.Join(" ", log.GroupBy(l => l).Select(g => $"{g.Key}x{g.Count()}"))}");

// (b) Interleave: one item from each sequence in turn, then the rest of the longer one
Console.WriteLine($"Interleave: {string.Join(" ", new[] { 1, 3, 5, 7, 9 }.Interleave([2, 4]))}");

// (c) IndexOf: the position of the first match, or -1; immediate, and it stops at the match
Console.WriteLine($"first error at {log.IndexOf(l => l == "error")}, first debug at {log.IndexOf(l => l == "debug")}");

// (d) All three are lazy where they return sequences, so they work on endless sequences
IEnumerable<int> Naturals()
{
    for (int n = 1; ; n++)
    {
        yield return n;
    }
}
Console.WriteLine($"endless: {string.Join(" ", Naturals().ChunkBy(n => n / 4).Take(3).Select(c => $"[{string.Join(",", c.Items)}]"))}" +
                  $" {string.Join(" ", Naturals().Interleave(Naturals().Select(n => -n)).Take(6))}" +
                  $" {Naturals().IndexOf(n => n * n > 50)}");

// (e) The arguments are checked at the call
try
{
    var broken = log.ChunkBy<string, int>(null!);
}
catch (ArgumentNullException e)
{
    Console.WriteLine($"ChunkBy(null): {e.GetType().Name} at the call, for '{e.ParamName}'");
}

static class MoreOperators
{
    extension<T>(IEnumerable<T> source)
    {
        public IEnumerable<(TKey Key, T[] Items)> ChunkBy<TKey>(Func<T, TKey> keySelector, IEqualityComparer<TKey>? comparer = null)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(keySelector);
            return ChunkByIterator(source, keySelector, comparer ?? EqualityComparer<TKey>.Default);

            static IEnumerable<(TKey, T[])> ChunkByIterator(IEnumerable<T> source, Func<T, TKey> keySelector, IEqualityComparer<TKey> comparer)
            {
                List<T> run = [];
                TKey current = default!;
                foreach (T item in source)
                {
                    TKey key = keySelector(item);
                    if (run.Count > 0 && !comparer.Equals(key, current))
                    {
                        yield return (current, [.. run]);
                        run.Clear();
                    }
                    current = key;
                    run.Add(item);
                }
                if (run.Count > 0)
                {
                    yield return (current, [.. run]);
                }
            }
        }

        public IEnumerable<T> Interleave(IEnumerable<T> other)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(other);
            return InterleaveIterator(source, other);

            static IEnumerable<T> InterleaveIterator(IEnumerable<T> first, IEnumerable<T> second)
            {
                IEnumerator<T> a = first.GetEnumerator();
                IEnumerator<T> b = second.GetEnumerator();
                try
                {
                    bool hasA = a.MoveNext(), hasB = b.MoveNext();
                    while (hasA || hasB)
                    {
                        if (hasA)
                        {
                            yield return a.Current;
                            hasA = a.MoveNext();
                        }
                        if (hasB)
                        {
                            yield return b.Current;
                            hasB = b.MoveNext();
                        }
                    }
                }
                finally
                {
                    a.Dispose();
                    b.Dispose();
                }
            }
        }

        public int IndexOf(Func<T, bool> predicate)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(predicate);
            int index = 0;
            foreach (T item in source)
            {
                if (predicate(item))
                {
                    return index;
                }
                index++;
            }
            return -1;
        }
    }
}
