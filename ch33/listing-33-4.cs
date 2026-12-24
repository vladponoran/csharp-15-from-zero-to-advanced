// Listing 33.4: a shortcut for lists, as LINQ's own operators have, and cleanup when a query stops early
var shelf = new CountingList<string>(["Dune", "Emma", "Kim", "Ulysses", "Beloved"]);

// Middle() on a list: one read through the indexer, no enumeration at all
Console.WriteLine($"list:     {shelf.Middle()}  (enumerations: {shelf.Enumerations}, indexer calls: {shelf.IndexerCalls})");

// The same operator on a query, which has no indexer: it must buffer the items first
Console.WriteLine($"query:    {shelf.Where(t => t.Length > 3).Middle()}  (enumerations: {shelf.Enumerations}, indexer calls: {shelf.IndexerCalls})");

// An operator that stops early must let its source clean up: foreach disposes the enumerator
IEnumerable<string> Lines()
{
    try
    {
        Console.WriteLine("  (file opened)");
        yield return "line 1";
        yield return "line 2";
        yield return "line 3";
    }
    finally
    {
        Console.WriteLine("  (file closed)");
    }
}
Console.WriteLine($"first two: {string.Join(", ", Lines().TakeUntil(l => l == "line 2"))}");
Console.WriteLine($"First():   {Lines().TakeUntil(_ => false).First()}");

static class ShortcutOperators
{
    extension<T>(IEnumerable<T> source)
    {
        // The item in the middle (the later of the two for an even count); immediate
        public T Middle()
        {
            ArgumentNullException.ThrowIfNull(source);
            IReadOnlyList<T> items = source as IReadOnlyList<T> ?? [.. source];   // the shortcut
            if (items.Count == 0)
            {
                throw new InvalidOperationException("Sequence contains no elements");
            }
            return items[items.Count / 2];
        }

        // The items up to and including the first that satisfies the predicate
        public IEnumerable<T> TakeUntil(Func<T, bool> predicate)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(predicate);
            return TakeUntilIterator(source, predicate);

            static IEnumerable<T> TakeUntilIterator(IEnumerable<T> source, Func<T, bool> predicate)
            {
                foreach (T item in source)
                {
                    yield return item;
                    if (predicate(item))
                    {
                        yield break;            // leaving the foreach disposes the source's enumerator
                    }
                }
            }
        }
    }
}

// A list that counts how it is read
class CountingList<T>(IEnumerable<T> items) : IReadOnlyList<T>
{
    private readonly List<T> _items = [.. items];
    public int Enumerations { get; private set; }
    public int IndexerCalls { get; private set; }

    public int Count => _items.Count;
    public T this[int index]
    {
        get
        {
            IndexerCalls++;
            return _items[index];
        }
    }
    public IEnumerator<T> GetEnumerator()
    {
        Enumerations++;
        return _items.GetEnumerator();
    }
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}
