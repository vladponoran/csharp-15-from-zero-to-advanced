// Listing 21.13: several orders for one type, with IComparer<T>
Book[] books =
[
    new Book("emma", 1815),
    new Book("Dune", 1965),
    new Book("Beloved", 1987),
    new Book("dracula", 1897),
    new Book("Ulysses", 1922),
];

Array.Sort(books, new ByTitle(StringComparer.Ordinal));
Print("ordinal titles", books);
Array.Sort(books, new ByTitle(StringComparer.OrdinalIgnoreCase));
Print("titles, ignoring case", books);
Array.Sort(books, new ByYear());
Print("by year", books);
Array.Sort(books, new Reversed(new ByYear()));
Print("by year, newest first", books);

Array.Sort(books, new ByYear());
int found = Array.BinarySearch(books, new Book("", 1922), new ByYear());
int missing = Array.BinarySearch(books, new Book("", 1900), new ByYear());
Console.WriteLine($"1922 at index {found}; 1900 gives {missing}, insert at {~missing}");

Comparer<int> ints = Comparer<int>.Default;
Comparer<string> strings = Comparer<string>.Default;
Console.WriteLine($"Comparer<int>.Default.Compare(3, 7): {ints.Compare(3, 7)}");
Console.WriteLine($"Comparer<string>.Default.Compare(null, \"a\"): {strings.Compare(null, "a")}");

static void Print(string label, Book[] items)
{
    Console.Write($"{label + ":",-24}");
    foreach (Book b in items) Console.Write($"{b.Title} ({b.Year})  ");
    Console.WriteLine();
}

sealed class Book(string title, int year)
{
    public string Title { get; } = title;
    public int Year { get; } = year;
}

sealed class ByYear : IComparer<Book>
{
    public int Compare(Book? x, Book? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;
        return x.Year.CompareTo(y.Year);
    }
}

sealed class ByTitle(StringComparer titles) : IComparer<Book>
{
    public int Compare(Book? x, Book? y) => titles.Compare(x?.Title, y?.Title);
}

sealed class Reversed(IComparer<Book> inner) : IComparer<Book>
{
    public int Compare(Book? x, Book? y) => inner.Compare(y, x);   // swap, do not negate
}
