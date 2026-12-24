// Listing 25.20: covariance with out T
var books = new Shelf<Book>();
books.Add(new Book("Dune", 1965, "Herbert"));
books.Add(new Book("Emma", 1815, "Austen"));

var magazines = new Shelf<Magazine>();
magazines.Add(new Magazine("Locus", 2026, 788));

IShelfReader<Publication> readable = books;            // covariance: Book converts to Publication
Report.Titles("books", books);
Report.Titles("magazines", magazines);
Console.WriteLine($"same object: {ReferenceEquals(readable, books)}, first: {readable.Get(0).Title}");
// Shelf<Publication> all = books;                     // error CS0029: classes are never variant
// IShelf<Publication> writable = books;               // error CS0266: IShelf<T> is invariant

static class Report
{
    public static void Titles(string label, IShelfReader<Publication> shelf)
    {
        Console.Write($"{label,-10}");
        for (int i = 0; i < shelf.Count; i++)
        {
            Console.Write($" {shelf.Get(i).Title} ({shelf.Get(i).Year});");
        }
        Console.WriteLine();
    }
}

interface IShelfReader<out T>                          // T only comes out
{
    int Count { get; }
    T Get(int index);
}

interface IShelf<T> : IShelfReader<T>                  // T goes in and out: no variance
{
    void Add(T item);
}

class Shelf<T> : IShelf<T>
{
    private T[] items = new T[4];
    private int count;

    public int Count => count;

    public T Get(int index) => (uint)index < (uint)count ? items[index] : throw new ArgumentOutOfRangeException(nameof(index));

    public void Add(T item)
    {
        if (count == items.Length)
        {
            Array.Resize(ref items, count * 2);
        }
        items[count++] = item;
    }
}

abstract record Publication(string Title, int Year);
record Book(string Title, int Year, string Author) : Publication(Title, Year);
record Magazine(string Title, int Year, int Issue) : Publication(Title, Year);
