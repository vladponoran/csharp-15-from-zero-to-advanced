// Exercise 33.2: TopBy, the n largest items in one pass with a PriorityQueue
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var random = new Random(7);
(string Title, int Loans)[] books = [.. Enumerable.Range(1, 100_000).Select(i => ($"Book {i}", random.Next(1_000_000)))];

long comparisons = 0;
var counting = Comparer<int>.Create((x, y) =>
{
    comparisons++;
    return x.CompareTo(y);
});

foreach (int n in new[] { 1, 10, 1000 })
{
    comparisons = 0;
    var top = books.TopBy(n, b => b.Loans, counting);
    long ours = comparisons;

    comparisons = 0;
    var linq = books.OrderByDescending(b => b.Loans, counting).Take(n).ToList();
    long theirs = comparisons;

    Console.WriteLine($"n = {n,4}: TopBy {ours,9:N0} comparisons, OrderByDescending().Take() {theirs,9:N0}; same items: {top.SequenceEqual(linq)}");
}
Console.WriteLine($"top 3: {string.Join(", ", books.TopBy(3, b => b.Loans).Select(b => $"{b.Title} ({b.Loans})"))}");
Console.WriteLine($"top 5 of 3: {string.Join(", ", new[] { 4, 9, 1 }.TopBy(5, x => x))}");

static class TopOperators
{
    extension<T>(IEnumerable<T> source)
    {
        // The n items with the largest keys, largest first; equal keys keep the order of the source
        public List<T> TopBy<TKey>(int count, Func<T, TKey> keySelector, IComparer<TKey>? comparer = null)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(keySelector);
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            IComparer<TKey> keys = comparer ?? Comparer<TKey>.Default;

            // The queue keeps the n best so far; its root is the worst of them: the smallest key, the latest position
            var best = new PriorityQueue<T, (TKey Key, int Position)>(Comparer<(TKey Key, int Position)>.Create((x, y) =>
            {
                int byKey = keys.Compare(x.Key, y.Key);
                return byKey != 0 ? byKey : y.Position.CompareTo(x.Position);
            }));
            int position = 0;
            foreach (T item in source)
            {
                var priority = (keySelector(item), position++);
                if (best.Count < count)
                {
                    best.Enqueue(item, priority);
                }
                else if (count > 0)
                {
                    best.TryPeek(out _, out var worst);
                    if (keys.Compare(priority.Item1, worst.Key) > 0)
                    {
                        best.DequeueEnqueue(item, priority);
                    }
                }
            }
            var result = new List<T>(best.Count);
            while (best.Count > 0)
            {
                result.Add(best.Dequeue());               // worst first...
            }
            result.Reverse();                             // ...so reverse: best first
            return result;
        }
    }
}
