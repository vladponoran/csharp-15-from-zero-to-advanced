// Listing 21.12: sorting an array, with and without IComparable<T>
Plain[] plain = [new Plain("Emma"), new Plain("Dune")];
try
{
    Array.Sort(plain);
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
    Console.WriteLine($"  inner {e.InnerException?.GetType().Name}: {e.InnerException?.Message}");
}

Book?[] books =
[
    new Book("Herbert", 1969, "Dune Messiah"),
    new Book("Austen", 1815, "Emma"),
    new Book("Herbert", 1965, "Dune"),
    null,
    new Book("Austen", 1813, "Pride and Prejudice"),
];
Array.Sort(books);
foreach (Book? b in books) Console.WriteLine(b?.ToString() ?? "(null)");

Book dune = books[3]!;
Console.WriteLine($"Dune vs Dune Messiah: {dune.CompareTo(books[4])}, reversed: {books[4]!.CompareTo(dune)}, itself: {dune.CompareTo(dune)}, null: {dune.CompareTo(null)}");
Console.WriteLine($"Austen vs Herbert: {books[1]!.CompareTo(dune)}   (only the sign matters)");
IComparable old = dune;                          // the non-generic interface
Console.WriteLine($"non-generic CompareTo(object): {old.CompareTo(books[4])}");

class Plain(string title)
{
    public string Title { get; } = title;
}

sealed class Book(string author, int year, string title) : IComparable<Book>, IComparable
{
    public string Author { get; } = author;
    public int Year { get; } = year;
    public string Title { get; } = title;

    // by author, then by year, then by title
    public int CompareTo(Book? other)
    {
        if (other is null) return 1;                 // null comes first
        int result = string.CompareOrdinal(Author, other.Author);
        if (result != 0) return result;
        result = Year.CompareTo(other.Year);
        if (result != 0) return result;
        return string.CompareOrdinal(Title, other.Title);
    }

    int IComparable.CompareTo(object? obj) => obj switch
    {
        null => 1,
        Book other => CompareTo(other),
        _ => throw new ArgumentException($"Object must be of type {nameof(Book)}.", nameof(obj)),
    };

    public override string ToString() => $"{Author,-8} {Year}  {Title}";
}
