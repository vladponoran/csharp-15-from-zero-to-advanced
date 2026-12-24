// Listing 25.22: in and out together, and variance in nested positions
IConverter<Publication, string> label = new Label();
IConverter<Book, object> general = label;              // in: Book to Publication; out: string to object
Book dune = new("Dune", 1965, "Herbert");
Console.WriteLine(general.Convert(dune));

var books = new Shelf<Book>([dune, new Book("Emma", 1815, "Austen")]);
var shelves = new Shelf<IShelfReader<Book>>([books]);
IShelfReader<IShelfReader<Publication>> nested = shelves;   // covariance inside covariance
Console.WriteLine($"nested: {nested.Get(0).Get(1).Title}");

IShelfReader<Publication> readable = books;
Console.WriteLine($"oldest: {readable.Largest(new OlderFirst()).Title}");   // an IComparer<Publication>

interface IConverter<in TIn, out TOut>
{
    TOut Convert(TIn input);
}

interface IShelfReader<out T>
{
    int Count { get; }
    T Get(int index);
    T Largest(IComparer<T> comparer);                  // allowed: IComparer<in T> in an input position
}

class Label : IConverter<Publication, string>
{
    public string Convert(Publication input) => $"{input.Title} ({input.Year})";
}

class OlderFirst : IComparer<Publication>
{
    public int Compare(Publication? x, Publication? y) => (y?.Year ?? 0).CompareTo(x?.Year ?? 0);
}

class Shelf<T>(T[] items) : IShelfReader<T>
{
    public int Count => items.Length;
    public T Get(int index) => items[index];

    public T Largest(IComparer<T> comparer)
    {
        T best = items[0];
        foreach (T item in items)
        {
            if (comparer.Compare(item, best) > 0)
            {
                best = item;
            }
        }
        return best;
    }
}

abstract record Publication(string Title, int Year);
record Book(string Title, int Year, string Author) : Publication(Title, Year);
