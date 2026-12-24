// Listing 14.8: auto-implemented properties: initializers, private setters and get-only properties
Book book = new Book("978-0441013593", "Dune");
Console.WriteLine(book.Describe());

book.Title = "Dune (50th anniversary edition)";      // public get and set
book.Read(120);
book.Read(500);                                     // Read clamps to the number of pages
book.Rating = 5;
Console.WriteLine(book.Describe());

Book empty = new Book("978-0000000000");
Console.WriteLine(empty.Describe());

class Book
{
    public Book(string isbn, string title = "(untitled)")
    {
        Isbn = isbn;                                // a get-only auto-property: assignable here
        Title = title;
    }

    public string Isbn { get; }                     // get-only: set once, by the constructor
    public string Title { get; set; }               // read-write
    public int Pages { get; } = 412;                // an initializer, like a field initializer
    public int PagesRead { get; private set; }      // readable by all, changed only by the class
    public int? Rating { get; set; }                // nullable: no rating yet

    public void Read(int pages)
    {
        PagesRead = Math.Min(PagesRead + pages, Pages);
    }

    public string Describe() =>
        $"{Isbn} {Title}: {PagesRead}/{Pages} pages, rating {Rating?.ToString() ?? "none"}";
}
