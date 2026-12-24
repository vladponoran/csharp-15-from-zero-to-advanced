// Listing 27.21: an immutable collection with a builder method
using System.Collections;
using System.Runtime.CompilerServices;

TagSet tags = ["sf", "classic", "sf", "award"];                 // TagSet.Create(span)
TagSet loose = [with(StringComparer.OrdinalIgnoreCase), "SF", "sf", "Classic", "classic"];
TagSet none = [];
TagSet both = [.. tags, "poetry"];

Console.WriteLine($"tags:  {tags} ({tags.Count})");
Console.WriteLine($"loose: {loose} ({loose.Count})");
Console.WriteLine($"none:  {none} ({none.Count})");
Console.WriteLine($"both:  {both}, has 'award': {both.Contains("award")}, has 'Award': {both.Contains("Award")}");

[CollectionBuilder(typeof(TagSet), nameof(Create))]
sealed class TagSet : IEnumerable<string>
{
    private readonly SortedSet<string> tags;

    private TagSet(SortedSet<string> tags) => this.tags = tags;

    public int Count => tags.Count;
    public bool Contains(string tag) => tags.Contains(tag);

    public static TagSet Create(ReadOnlySpan<string> items) => Create(StringComparer.Ordinal, items);

    public static TagSet Create(IComparer<string> comparer, ReadOnlySpan<string> items)  // with(comparer)
    {
        var sorted = new SortedSet<string>(comparer);
        foreach (string item in items)                          // a span can be walked with foreach
        {
            sorted.Add(item);
        }
        return new TagSet(sorted);
    }

    public IEnumerator<string> GetEnumerator() => tags.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public override string ToString() => Count == 0 ? "(no tags)" : string.Join(" ", tags);
}
