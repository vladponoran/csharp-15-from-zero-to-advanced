// Challenge 27: an immutable list without duplicates, with a generic builder method
using System.Collections;
using System.Runtime.CompilerServices;

UniqueList<string> tags = ["sf", "classic", "sf", "award"];
UniqueList<string> loose = [with(StringComparer.OrdinalIgnoreCase), "SF", "sf", "Classic"];
UniqueList<string> more = tags.Add("poetry").Add("sf");
UniqueList<int> years = [1965, 1815, 1965];

Console.WriteLine($"tags:   {tags} ({tags.Count}), [1] = {tags[1]}");
Console.WriteLine($"loose:  {loose}");
Console.WriteLine($"more:   {more}; tags is still {tags}");
Console.WriteLine($"same:   {ReferenceEquals(more, more.Add("award"))}");
Console.WriteLine($"years:  {years}");

IReadOnlyList<object> asObjects = tags;                        // IReadOnlyList<out T> is covariant
Console.WriteLine($"object: {asObjects.Count} elements, first {asObjects[0]}");

[CollectionBuilder(typeof(UniqueList), nameof(UniqueList.Create))]
sealed class UniqueList<T> : IReadOnlyList<T>
{
    private readonly T[] items;
    private readonly HashSet<T> index;

    internal UniqueList(T[] items, HashSet<T> index)
    {
        this.items = items;
        this.index = index;
    }

    public int Count => items.Length;
    public T this[int position] => items[position];
    public bool Contains(T item) => index.Contains(item);

    public UniqueList<T> Add(T item)
    {
        if (index.Contains(item))
        {
            return this;                                       // nothing changes: no new object
        }
        var copy = new T[items.Length + 1];
        Array.Copy(items, copy, items.Length);
        copy[^1] = item;
        return new UniqueList<T>(copy, new HashSet<T>(index, index.Comparer) { item });
    }

    public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)items).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString() => $"[{string.Join(", ", items)}]";
}

static class UniqueList                                         // the builder type must not be generic
{
    public static UniqueList<T> Create<T>(ReadOnlySpan<T> items) => Create(null, items);

    public static UniqueList<T> Create<T>(IEqualityComparer<T>? comparer, ReadOnlySpan<T> items)
    {
        var index = new HashSet<T>(comparer);
        var kept = new List<T>(items.Length);
        foreach (T item in items)
        {
            if (index.Add(item))                               // keeps the first of equal items
            {
                kept.Add(item);
            }
        }
        return new UniqueList<T>(kept.ToArray(), index);
    }
}
