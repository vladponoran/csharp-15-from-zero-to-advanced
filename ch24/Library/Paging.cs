namespace Library;

public readonly record struct Page<T>(T[] Items, int Number, int TotalPages)
{
    public bool IsLast => Number == TotalPages;
}

public static class Paging
{
    public static Page<T> PageOf<T>(T[] all, int number, int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
        int totalPages = Math.Max(1, (all.Length + size - 1) / size);
        ArgumentOutOfRangeException.ThrowIfLessThan(number, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(number, totalPages);
        int start = (number - 1) * size;
        int end = Math.Min(start + size, all.Length);
        return new Page<T>(all[start..end], number, totalPages);
    }

    public static T[] SortedCopy<T>(T[] items, IComparer<T> comparer)
    {
        T[] copy = [.. items];
        Array.Sort(copy, comparer);
        return copy;
    }
}
