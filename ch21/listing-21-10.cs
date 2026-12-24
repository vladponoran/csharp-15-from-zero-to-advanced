// Listing 21.10: equality decided from outside the type, with IEqualityComparer<T>
Book[] shelf =
[
    new Book("978-0-441-17271-9", "Dune"),
    new Book("978-0-14-143951-8", "Emma"),
    new Book("978-0-679-73225-7", "Beloved"),
];
Book wanted = new Book("9780141439518", "Emma (Penguin Classics)");

Console.WriteLine($"default equality:  {IndexOf(shelf, wanted, EqualityComparer<Book>.Default)}");
Console.WriteLine($"by ISBN:           {IndexOf(shelf, wanted, new ByIsbn())}");

ByIsbn byIsbn = new ByIsbn();
Console.WriteLine($"same hash code by ISBN: {byIsbn.GetHashCode(shelf[1]) == byIsbn.GetHashCode(wanted)}");

string[] tags = ["Classic", "classic", "SF", "CLASSIC", "sf", "Romance"];
Console.WriteLine($"distinct tags, ordinal:     {CountDistinct(tags, StringComparer.Ordinal)}");
Console.WriteLine($"distinct tags, ignore case: {CountDistinct(tags, StringComparer.OrdinalIgnoreCase)}");

static int IndexOf(Book[] items, Book target, IEqualityComparer<Book> comparer)
{
    for (int i = 0; i < items.Length; i++)
        if (comparer.Equals(items[i], target)) return i;
    return -1;
}

static int CountDistinct(string[] items, IEqualityComparer<string> comparer)
{
    int count = 0;
    for (int i = 0; i < items.Length; i++)
    {
        bool seen = false;
        for (int j = 0; j < i && !seen; j++)
            seen = comparer.Equals(items[i], items[j]);
        if (!seen) count++;
    }
    return count;
}

sealed class Book(string isbn, string title)
{
    public string Isbn { get; } = isbn;
    public string Title { get; } = title;
    // no Equals or GetHashCode: a Book is compared by reference
}

sealed class ByIsbn : IEqualityComparer<Book>
{
    public bool Equals(Book? x, Book? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null || y is null) return false;
        return Digits(x.Isbn) == Digits(y.Isbn);
    }

    public int GetHashCode(Book book) => Digits(book.Isbn).GetHashCode();

    private static string Digits(string isbn) => isbn.Replace("-", "");
}
