// Listing 21.16: giving a record an order
Book[] books =
[
    new Book("Herbert", 1969, "Dune Messiah"),
    new Book("Austen", 1815, "Emma"),
    new Book("Herbert", 1965, "Dune"),
    new Book("Austen", 1813, "Pride and Prejudice"),
];
Array.Sort(books);
foreach (Book b in books) Console.WriteLine(b);

Book dune = new Book("Herbert", 1965, "Dune");
Book emma = books[1];
Console.WriteLine($"dune == books[2]: {dune == books[2]}, dune > emma: {dune > emma}, emma <= dune: {emma <= dune}");
Console.WriteLine($"CompareTo == 0 exactly when Equals: {dune.CompareTo(books[2]) == 0} {dune.Equals(books[2])}");
Book? none = null;
Console.WriteLine($"none < dune: {none < dune}, dune > none: {dune > none}");

sealed record Book(string Author, int Year, string Title) : IComparable<Book>
{
    // the same three fields as the generated Equals, so the order agrees with equality
    public int CompareTo(Book? other)
    {
        if (other is null) return 1;
        int result = string.CompareOrdinal(Author, other.Author);
        if (result == 0) result = Year.CompareTo(other.Year);
        if (result == 0) result = string.CompareOrdinal(Title, other.Title);
        return result;
    }

    // == and != are generated; the relational operators are not
    public static bool operator <(Book? left, Book? right) => Comparer<Book>.Default.Compare(left, right) < 0;
    public static bool operator >(Book? left, Book? right) => Comparer<Book>.Default.Compare(left, right) > 0;
    public static bool operator <=(Book? left, Book? right) => Comparer<Book>.Default.Compare(left, right) <= 0;
    public static bool operator >=(Book? left, Book? right) => Comparer<Book>.Default.Compare(left, right) >= 0;
}
