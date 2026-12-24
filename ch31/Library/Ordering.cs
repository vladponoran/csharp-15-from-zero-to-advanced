namespace Library;

public static class Ordering
{
    // Builds a comparison from a key: "compare books by their year".
    public static Comparison<T> By<T, TKey>(Func<T, TKey> key) where TKey : IComparable<TKey>
    {
        ArgumentNullException.ThrowIfNull(key);
        return (x, y) => key(x).CompareTo(key(y));
    }

    // Combines two comparisons: the second one decides only when the first one says "equal".
    public static Comparison<T> Then<T>(this Comparison<T> first, Comparison<T> second) =>
        (x, y) =>
        {
            int result = first(x, y);
            return result != 0 ? result : second(x, y);
        };

    public static Comparison<T> Descending<T>(this Comparison<T> comparison) =>
        (x, y) => comparison(y, x);

    public static readonly Comparison<Publication> ByYearThenTitle =
        By((Publication p) => p.Year).Then((x, y) => string.CompareOrdinal(x.Title, y.Title));

    public static IComparer<Publication> ByYear { get; } = Comparer<Publication>.Create(ByYearThenTitle);

    public static T Largest<T>(IReadOnlyList<T> items) where T : IComparable<T>
    {
        ArgumentOutOfRangeException.ThrowIfZero(items.Count);
        T best = items[0];
        for (int i = 1; i < items.Count; i++)
        {
            if (items[i].CompareTo(best) > 0)
            {
                best = items[i];
            }
        }
        return best;
    }

    // Groups by any key, not only by decade.
    public static SortedDictionary<TKey, List<string>> GroupTitles<T, TKey>(IEnumerable<T> items, Func<T, TKey> key)
        where T : Publication
        where TKey : notnull
    {
        var groups = new SortedDictionary<TKey, List<string>>();
        foreach (T item in items)
        {
            TKey k = key(item);
            if (!groups.TryGetValue(k, out List<string>? titles))
            {
                titles = [];
                groups.Add(k, titles);
            }
            titles.Add(item.Title);
        }
        return groups;
    }
}
