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

    // LINQ's Max, which throws for an empty list of a value type but returns null for a reference type.
    public static T Largest<T>(IReadOnlyList<T> items) where T : IComparable<T>
    {
        ArgumentOutOfRangeException.ThrowIfZero(items.Count);
        return items.Max()!;
    }

    // Groups by any key with GroupBy; the sorted dictionary keeps the keys in order.
    public static SortedDictionary<TKey, List<string>> GroupTitles<T, TKey>(IEnumerable<T> items, Func<T, TKey> key)
        where T : Publication
        where TKey : notnull =>
        new(items.GroupBy(key, item => item.Title).ToDictionary(g => g.Key, g => g.ToList()));
}
