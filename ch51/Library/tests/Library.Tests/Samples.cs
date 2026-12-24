namespace Library.Tests;

// Books and members that many tests need. Every test gets new stores and desks, the records can be shared.
internal static class Samples
{
    public static readonly Book Dune = new("978-0441013593", "Dune", "Herbert", 1965, 412),
                                Emma = new("978-0141439587", "Emma", "Austen", 1815, 474),
                                Kim = new("978-0141183633", "Kim", "Kipling", 1901, 368);

    public static readonly Member Ana = new(1, "Ana"), Ion = new(2, "Ion"), Mara = new(3, "Mara");

    public static readonly DateOnly Today = new(2027, 3, 1);

    public static KeyedStore<string, Book> NewStore()
    {
        var books = new KeyedStore<string, Book>();
        foreach (Book book in (Book[])[Dune, Emma, Kim])
        {
            books.Add(book);
        }
        return books;
    }
}
