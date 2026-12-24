namespace Library;

public sealed class ByYear : IComparer<Publication>
{
    public int Compare(Publication? x, Publication? y)
    {
        if (x is null || y is null)
        {
            return x is null ? (y is null ? 0 : -1) : 1;
        }
        int byYear = x.Year.CompareTo(y.Year);
        return byYear != 0 ? byYear : string.Compare(x.Title, y.Title, StringComparison.Ordinal);
    }
}

public static class Ordering
{
    public static List<T> SortedCopy<T>(IEnumerable<T> items, IComparer<T> comparer)
    {
        List<T> copy = [.. items];
        copy.Sort(comparer);
        return copy;
    }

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

    public static SortedDictionary<int, List<string>> ByDecade(IEnumerable<Publication> items)
    {
        var decades = new SortedDictionary<int, List<string>>();
        foreach (Publication item in items)
        {
            int decade = item.Year / 10 * 10;
            if (!decades.TryGetValue(decade, out List<string>? titles))
            {
                titles = [];
                decades.Add(decade, titles);
            }
            titles.Add(item.Title);
        }
        return decades;
    }
}
