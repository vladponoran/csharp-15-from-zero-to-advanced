// Listing 25.14: several constraints, and a generic interface as a constraint
var books = new KeyedShelf<string, Book>();
books.Add(new Book("978-0441013593", "Dune"));
books.Add(new Book("978-0141439587", "Emma"));

var members = new KeyedShelf<int, Member>();
members.Add(new Member(7, "Ada"));

Console.WriteLine($"find Emma:     {books.Find("978-0141439587")?.Title ?? "(none)"}");
Console.WriteLine($"find missing:  {books.Find("000")?.Title ?? "(none)"}");
Console.WriteLine($"find member 7: {members.Find(7)?.Name ?? "(none)"}");
Console.WriteLine($"key of a book: {Keys.Of(new Book("978-0061054884", "The Dispossessed"))}");

interface IHasKey<TKey>
{
    TKey Key { get; }
}

record Book(string Isbn, string Title) : IHasKey<string>
{
    public string Key => Isbn;
}

record Member(int Id, string Name) : IHasKey<int>
{
    public int Key => Id;
}

class KeyedShelf<TKey, TItem>
    where TKey : notnull, IEquatable<TKey>
    where TItem : class, IHasKey<TKey>
{
    private TItem[] items = new TItem[4];
    private int count;

    public void Add(TItem item)
    {
        if (count == items.Length)
        {
            Array.Resize(ref items, count * 2);
        }
        items[count++] = item;
    }

    public TItem? Find(TKey key)
    {
        for (int i = 0; i < count; i++)
        {
            if (items[i].Key.Equals(key))              // IEquatable<TKey>.Equals: no boxing, no comparer
            {
                return items[i];
            }
        }
        return null;                                   // allowed: TItem is a reference type
    }
}

static class Keys
{
    public static TKey Of<TKey>(IHasKey<TKey> item) => item.Key;   // TKey is inferred from the interface
}
