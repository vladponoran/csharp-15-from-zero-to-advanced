// Listing 28.6: a collection that implements IEnumerable<T> with a hand-written enumerator
using System.Collections;

var shelf = new Shelf(capacity: 4);
shelf.Add("Dune");
shelf.Add("Emma");
shelf.Add("Walden");
foreach (string title in shelf)
{
    Console.Write($"{title} ");
}
Console.WriteLine($"({shelf.Count} of {shelf.Capacity})");

IEnumerator<string> cursor = shelf.GetEnumerator();
cursor.MoveNext();
cursor.MoveNext();
Console.WriteLine($"cursor on {cursor.Current}");
cursor.Reset();                                         // back before the first element
cursor.MoveNext();
Console.WriteLine($"after Reset, cursor on {cursor.Current}");

try
{
    foreach (string title in shelf)
    {
        if (title == "Emma")
        {
            shelf.Add("Persuasion");                    // a change while the shelf is being walked
        }
    }
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"changed during foreach: {e.Message}");
}

sealed class Shelf(int capacity) : IEnumerable<string>
{
    private readonly string[] titles = new string[capacity];
    private int version;                                // incremented by every change

    public int Count { get; private set; }
    public int Capacity => titles.Length;

    public void Add(string title)
    {
        if (Count == titles.Length)
        {
            throw new InvalidOperationException("the shelf is full");
        }
        titles[Count++] = title;
        version++;
    }

    public IEnumerator<string> GetEnumerator() => new Enumerator(this);
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private sealed class Enumerator(Shelf shelf) : IEnumerator<string>
    {
        private readonly int version = shelf.version;   // the version when the walk began
        private int index = -1;                         // -1: before the first element

        public string Current =>
            index >= 0 && index < shelf.Count ? shelf.titles[index] : throw new InvalidOperationException("no current element");
        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            if (version != shelf.version)
            {
                throw new InvalidOperationException("the shelf changed during the walk");
            }
            if (index < shelf.Count)
            {
                index++;
            }
            return index < shelf.Count;
        }

        public void Reset() => index = -1;
        public void Dispose() { }                       // nothing to release
    }
}
