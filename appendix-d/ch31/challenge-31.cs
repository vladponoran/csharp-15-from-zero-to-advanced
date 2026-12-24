// Challenge 31: an ordered sequence of our own, which LINQ's ThenBy can extend
using System.Collections;

Book[] books =
[
    new("Persuasion", "Austen", 1817), new("Dune", "Herbert", 1965), new("Emma", "Austen", 1815),
    new("Sanditon", "Austen", 1817), new("Malafrena", "Le Guin", 1979), new("Lavinia", "Le Guin", 2008),
];

int keyCalls = 0;
string Author(Book b)
{
    keyCalls++;
    return b.Author;
}

// Our SortBy starts the sort; LINQ's ThenBy and ThenByDescending call our CreateOrderedEnumerable
IOrderedEnumerable<Book> sorted = books.SortBy(Author).ThenByDescending(b => b.Year);
Console.WriteLine($"type: {sorted.GetType().Name}, keys computed so far: {keyCalls}");
Console.WriteLine(string.Join(", ", sorted.Select(b => $"{b.Title}/{b.Author}/{b.Year}")));
Console.WriteLine($"keys computed by one enumeration: {keyCalls} for {books.Length} books");

// Stability: equal keys keep the order of the source (Persuasion before Sanditon)
Console.WriteLine(string.Join(", ", books.SortBy(b => b.Year / 100).Select(b => b.Title)));

// The same order as LINQ's own OrderBy, for comparison
Console.WriteLine(string.Join(", ", books.OrderBy(b => b.Author).ThenByDescending(b => b.Year).Select(b => b.Title)));

static class SortExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        public IOrderedEnumerable<T> SortBy<TKey>(Func<T, TKey> key, IComparer<TKey>? comparer = null) =>
            new SortedView<T>(source, [new KeyLevel<T, TKey>(key, comparer, descending: false)]);
    }
}

// One level of the order: computes all its keys at once, then compares by position
abstract class Level<T>
{
    public abstract Comparison<int> Prepare(T[] items);
}

sealed class KeyLevel<T, TKey>(Func<T, TKey> key, IComparer<TKey>? comparer, bool descending) : Level<T>
{
    public override Comparison<int> Prepare(T[] items)
    {
        TKey[] keys = new TKey[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            keys[i] = key(items[i]);                                  // once per item
        }
        IComparer<TKey> c = comparer ?? Comparer<TKey>.Default;
        return descending ? (x, y) => c.Compare(keys[y], keys[x]) : (x, y) => c.Compare(keys[x], keys[y]);
    }
}

sealed class SortedView<T>(IEnumerable<T> source, Level<T>[] levels) : IOrderedEnumerable<T>
{
    // LINQ's ThenBy(key) calls this: a new view with one more level, the source untouched
    public IOrderedEnumerable<T> CreateOrderedEnumerable<TKey>(Func<T, TKey> keySelector, IComparer<TKey>? comparer, bool descending) =>
        new SortedView<T>(source, [.. levels, new KeyLevel<T, TKey>(keySelector, comparer, descending)]);

    public IEnumerator<T> GetEnumerator()
    {
        T[] items = [.. source];                                      // buffered, at the first MoveNext
        Comparison<int>[] compare = new Comparison<int>[levels.Length];
        for (int l = 0; l < levels.Length; l++)
        {
            compare[l] = levels[l].Prepare(items);
        }
        int[] order = new int[items.Length];
        for (int i = 0; i < order.Length; i++)
        {
            order[i] = i;
        }
        Array.Sort(order, (x, y) =>
        {
            foreach (Comparison<int> c in compare)
            {
                int result = c(x, y);
                if (result != 0)
                {
                    return result;
                }
            }
            return x.CompareTo(y);                                    // the original position: a stable sort
        });
        foreach (int index in order)
        {
            yield return items[index];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

record Book(string Title, string Author, int Year);
