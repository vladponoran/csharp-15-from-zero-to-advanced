// Listing 24.26: implementing IComparer<T> to sort in a different order
Book[] books =
[
    new("Walden", "Thoreau", 1854),
    new("Dune", "Herbert", 1965),
    new("Emma", "Austen", 1815),
    new("The Left Hand of Darkness", "Le Guin", 1969),
];

Array.Sort(books, new ByYear());
Print("by year", books);

Array.Sort(books, new ByTitleLength());
Print("by title length", books);

Array.Sort(books, new Reversed<Book>(new ByYear()));
Print("by year, newest first", books);

string[] titles = ["Walden", "dune", "Emma"];
Array.Sort(titles, new Reversed<string>(StringComparer.Ordinal));
Console.WriteLine($"titles, reversed ordinal: {string.Join(", ", titles)}");

static void Print(string label, Book[] books)
{
    Console.Write($"{label,-22}");
    foreach (Book book in books)
    {
        Console.Write($" {book.Title} ({book.Year})");
    }
    Console.WriteLine();
}

record Book(string Title, string Author, int Year);

class ByYear : IComparer<Book>
{
    public int Compare(Book? x, Book? y) => (x?.Year ?? 0).CompareTo(y?.Year ?? 0);
}

class ByTitleLength : IComparer<Book>
{
    public int Compare(Book? x, Book? y) => (x?.Title.Length ?? 0).CompareTo(y?.Title.Length ?? 0);
}

class Reversed<T>(IComparer<T> inner) : IComparer<T>      // a generic comparer built on another
{
    public int Compare(T? x, T? y) => inner.Compare(y, x);
}
