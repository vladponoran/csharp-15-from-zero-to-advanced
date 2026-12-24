// Listing 33.2: operators that keep state: a sliding window, repeated keys, and a median
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string[] visits = ["Ana", "Ion", "Ana", "Maria", "Dan", "Ion", "Ana", "Elena"];

int reads = 0;
IEnumerable<string> Counted()
{
    foreach (string visit in visits)
    {
        reads++;
        yield return visit;
    }
}

// Window(3) keeps the last three items: it must read three before its first result
foreach (string[] window in Counted().Window(3).Take(2))
{
    Console.WriteLine($"window [{string.Join(", ", window)}] after {reads} reads");
}

// Repeats() remembers every key it has seen, but streams: a result as soon as a key comes back
reads = 0;
Console.WriteLine($"first repeat: {Counted().Repeats(v => v).First()} after {reads} reads");
reads = 0;
Console.WriteLine($"all repeats:  {string.Join(", ", Counted().Repeats(v => v))} after {reads} reads");

// Median is immediate and buffering: one value, computed from all the items
int[] pages = [412, 474, 387, 249, 1820, 304];
Console.WriteLine($"median of {pages.Length} books: {pages.Median()}, of 5: {pages.Take(5).Median()}");
try
{
    Console.WriteLine(Array.Empty<int>().Median());
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"median of nothing: {e.Message}");
}

static class StatefulOperators
{
    extension<T>(IEnumerable<T> source)
    {
        // Every run of `size` consecutive items, as a new array each time
        public IEnumerable<T[]> Window(int size)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
            return WindowIterator(source, size);

            static IEnumerable<T[]> WindowIterator(IEnumerable<T> source, int size)
            {
                var buffer = new Queue<T>(size);
                foreach (T item in source)
                {
                    buffer.Enqueue(item);
                    if (buffer.Count > size)
                    {
                        buffer.Dequeue();
                    }
                    if (buffer.Count == size)
                    {
                        yield return buffer.ToArray();    // a copy: the caller may keep it
                    }
                }
            }
        }

        // The items whose key has appeared before, at their second appearance only
        public IEnumerable<T> Repeats<TKey>(Func<T, TKey> keySelector, IEqualityComparer<TKey>? comparer = null) where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(keySelector);
            return RepeatsIterator(source, keySelector, comparer);

            static IEnumerable<T> RepeatsIterator(IEnumerable<T> source, Func<T, TKey> keySelector, IEqualityComparer<TKey>? comparer)
            {
                var counts = new Dictionary<TKey, int>(comparer);
                foreach (T item in source)
                {
                    TKey key = keySelector(item);
                    counts[key] = counts.GetValueOrDefault(key) + 1;
                    if (counts[key] == 2)
                    {
                        yield return item;
                    }
                }
            }
        }
    }

    extension(IEnumerable<int> source)
    {
        // The middle value, or the mean of the two middle values; immediate, like Average
        public double Median()
        {
            ArgumentNullException.ThrowIfNull(source);
            int[] sorted = [.. source.Order()];
            if (sorted.Length == 0)
            {
                throw new InvalidOperationException("Sequence contains no elements");
            }
            int middle = sorted.Length / 2;
            return sorted.Length % 2 == 1 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2.0;
        }
    }
}
