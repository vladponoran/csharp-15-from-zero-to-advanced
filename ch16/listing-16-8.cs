// Listing 16.8: arguments for the base constructor, this(...) chains, and initializers across levels
Book full = new Book("  the hobbit ", 1937, "J. R. R. Tolkien") { Shelf = "A-01" };
Book unknown = new Book("Beowulf");
Book shelved = new Book("Dune", 1965, "Frank Herbert") { Shelf = "B-12", Notes = "signed copy" };

Console.WriteLine(full.Describe());
Console.WriteLine(unknown.Describe());
Console.WriteLine($"{shelved.Describe()} on shelf {shelved.Shelf}, notes: {shelved.Notes}");

try
{
    Book broken = new Book("   ", 2001, "Nobody") { Shelf = "C-03" };
}
catch (ArgumentException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

class Item
{
    public Item(string title, int year)
    {
        Console.WriteLine($"  Item({title}, {year})");
        Title = title;
        Year = year;
    }

    public string Title { get; }
    public int Year { get; }
    public required string Shelf { get; init; }       // must be set by every creation of an Item or Book

    public string Describe() => $"{Title} ({(Year == 0 ? "year unknown" : Year)})";
}

class Book : Item
{
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public Book(string title) : this(title, 0, "anonymous")   // first this(...), which calls base(...)
    {
        Shelf = "unsorted";
        Console.WriteLine("  Book(title) body");
    }

    public Book(string title, int year, string author) : base(Clean(title), year)
    {
        Author = author;
        Console.WriteLine("  Book(title, year, author) body");
    }

    public string Author { get; }
    public string Notes { get; init; } = "";

    private static string Clean(string title)          // runs before any constructor body
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        string trimmed = title.Trim();
        return char.ToUpperInvariant(trimmed[0]) + trimmed[1..];
    }
}
