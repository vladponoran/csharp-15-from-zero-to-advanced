// Listing 16.31: a shelf that inherits a storage class, and one that contains it
InheritedShelf inherited = new InheritedShelf(capacity: 2);
inherited.AddBook("Dune");
inherited.AddBook("Emma");
Console.WriteLine($"AddBook(\"Ulysses\"): {inherited.AddBook("Ulysses")}");
inherited.Put("Ulysses");                           // inherited and public: the limit is bypassed
inherited.Put("Beowulf");
Console.WriteLine($"inherited: {inherited.Count} books, capacity {inherited.Capacity}: {inherited.List()}");

ComposedShelf composed = new ComposedShelf(capacity: 2);
composed.AddBook("Dune");
composed.AddBook("Emma");
Console.WriteLine($"AddBook(\"Ulysses\"): {composed.AddBook("Ulysses")}");
// composed.Put("Ulysses");                         // CS1061: ComposedShelf has no Put
Console.WriteLine($"composed: {composed.Count} books, capacity {composed.Capacity}: {composed.List()}");

class Storage                                       // a general-purpose class, written for other uses
{
    private string[] slots = new string[4];

    public int Count { get; private set; }

    public void Put(string value)
    {
        if (Count == slots.Length)
        {
            Array.Resize(ref slots, slots.Length * 2);
        }
        slots[Count] = value;
        Count++;
    }

    public void Clear() => Count = 0;

    public string List() => string.Join(", ", slots[..Count]);
}

class InheritedShelf : Storage                      // "a shelf IS a storage": every public member comes along
{
    public InheritedShelf(int capacity) => Capacity = capacity;

    public int Capacity { get; }

    public bool AddBook(string title)
    {
        if (Count >= Capacity)
        {
            return false;
        }
        Put(title);
        return true;
    }
}

class ComposedShelf                                 // "a shelf HAS a storage": only chosen members are exposed
{
    private readonly Storage storage = new Storage();

    public ComposedShelf(int capacity) => Capacity = capacity;

    public int Capacity { get; }
    public int Count => storage.Count;              // delegation: forward to the inner object

    public bool AddBook(string title)
    {
        if (storage.Count >= Capacity)
        {
            return false;
        }
        storage.Put(title);
        return true;
    }

    public string List() => storage.List();
}
