// Listing 27.18: read-only interfaces are covariant, the others are not
using System.Collections.Immutable;

List<Book> books = [new Book("Dune", 1965), new Book("Emma", 1815)];
ImmutableArray<Book> moreBooks = [new Book("Walden", 1854)];
List<Magazine> magazines = [new Magazine("Locus", 788)];

PrintTitles("books", books);                           // List<Book> -> IReadOnlyList<Publication>
PrintTitles("magazines", magazines);
PrintTitles("immutable", moreBooks);                   // a boxed ImmutableArray<Book> converts too

IEnumerable<Publication> sequence = books;             // IEnumerable<out T>
IReadOnlyCollection<Publication> counted = new HashSet<Book>(books);   // IReadOnlyCollection<out T>
Console.WriteLine($"sequence and set: {sequence.GetType().Name}, {counted.Count} elements");

var all = new List<Publication>();
all.AddRange(books);                                   // AddRange(IEnumerable<Publication>)
all.AddRange(magazines);
all.AddRange(moreBooks);
Console.WriteLine($"AddRange: {all.Count} publications");

// IList<Publication> writable = books;                // error CS0266: IList<T> is invariant
// IReadOnlyList<object> numbers = new List<int>();    // error CS0266: no variance for value types
try
{
    var writable = (IList<Publication>)books;          // an explicit cast compiles...
    writable.Add(new Magazine("Analog", 1));
}
catch (InvalidCastException e)
{
    Console.WriteLine($"cast: {e.GetType().Name}");     // ...and fails when it runs
}

static void PrintTitles(string label, IReadOnlyList<Publication> items)
{
    Console.Write($"{label,-10}");
    for (int i = 0; i < items.Count; i++)
    {
        Console.Write($" [{items[i].Title}]");
    }
    Console.WriteLine();
}

abstract record Publication(string Title);
record Book(string Title, int Year) : Publication(Title);
record Magazine(string Title, int Issue) : Publication(Title);
