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
    public static T[] SortedCopy<T>(T[] items, IComparer<T> comparer)
    {
        T[] copy = [.. items];
        Array.Sort(copy, comparer);
        return copy;
    }

    public static T Largest<T>(T[] items) where T : IComparable<T>
    {
        ArgumentOutOfRangeException.ThrowIfZero(items.Length);
        T best = items[0];
        foreach (T item in items)
        {
            if (item.CompareTo(best) > 0)
            {
                best = item;
            }
        }
        return best;
    }
}
