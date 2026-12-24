// Listing 25.21: contravariance with in T
Book[] books = [new("Dune", 1965, "Herbert"), new("Emma", 1815, "Austen"), new("Walden", 1854, "Thoreau")];
Magazine[] magazines = [new("Locus", 2026, 788), new("Analog", 1930, 1)];

IComparer<Publication> byYear = new ByYear();
IComparer<Book> forBooks = byYear;                     // contravariance: Publication to Book, backwards
Array.Sort(books, forBooks);                           // T = Book
Array.Sort<Magazine>(magazines, byYear);               // T = Magazine: byYear converts to IComparer<Magazine>
Console.WriteLine($"books:     {string.Join(", ", Titles(books))}");
Console.WriteLine($"magazines: {string.Join(", ", Titles(magazines))}");
Console.WriteLine($"inferred:  {Infer.Which(books, byYear)}, {Infer.Which(books, forBooks)}");

IReturnDesk<Publication> desk = new CountingDesk();
IReturnDesk<Book> bookDesk = desk;                     // a desk for every publication accepts books
// IReturnDesk<Magazine> wrong = bookDesk;            // error CS0266: a book desk does not take magazines
bookDesk.Accept(books[0]);
bookDesk.Accept(books[1]);
desk.Accept(magazines[0]);
Console.WriteLine($"returned: {((CountingDesk)desk).Count}, same object: {ReferenceEquals(desk, bookDesk)}");

static string[] Titles(Publication[] items)
{
    var titles = new string[items.Length];
    for (int i = 0; i < items.Length; i++)
    {
        titles[i] = $"{items[i].Title} {items[i].Year}";
    }
    return titles;
}

static class Infer
{
    public static string Which<T>(T[] items, IComparer<T> comparer) => typeof(T).Name;
}

interface IReturnDesk<in T>                            // T only goes in
{
    void Accept(T item);
}

class CountingDesk : IReturnDesk<Publication>
{
    public int Count { get; private set; }
    public void Accept(Publication item) => Count++;
}

class ByYear : IComparer<Publication>
{
    public int Compare(Publication? x, Publication? y) =>
        x is null || y is null ? (x is null ? (y is null ? 0 : -1) : 1) : x.Year.CompareTo(y.Year);
}

abstract record Publication(string Title, int Year);
record Book(string Title, int Year, string Author) : Publication(Title, Year);
record Magazine(string Title, int Year, int Issue) : Publication(Title, Year);
