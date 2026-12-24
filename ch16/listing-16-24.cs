// Listing 16.24: overriding ToString
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Book book = new Book("Dune", "Frank Herbert", 9.99m);
Ebook ebook = new Ebook("Emma", "Jane Austen", 4.50m, 1.2);
Audiobook audiobook = new Audiobook("Persuasion", "Jane Austen", 7.00m, 1.2, "Juliet Stevenson");
Draft draft = new Draft();
object boxed = book;

Console.WriteLine(book);                            // WriteLine(object) calls ToString()
Console.WriteLine($"interpolated: {book}");
Console.WriteLine("concatenated: " + book);
Console.WriteLine($"through object: {boxed.ToString()}");
Console.WriteLine($"derived, without its own ToString: {ebook}");
Console.WriteLine($"two levels further, with base.ToString(): {audiobook}");
Console.WriteLine($"ToString() returned null: [{draft}] [{draft.ToString() ?? "null"}]");

Item[] items = [book, ebook, new Item("Map")];
Console.WriteLine($"in a loop: {string.Join("; ", items)}");

[DebuggerDisplay("{Title,nq}")]                     // what the debugger shows for an Item
class Item
{
    public Item(string title) => Title = title;
    public string Title { get; }
}

class Book : Item
{
    public Book(string title, string author, decimal price) : base(title)
    {
        Author = author;
        Price = price;
    }

    public string Author { get; }
    public decimal Price { get; }

    public override string ToString() => $"{Title} by {Author}, {Price:F2} EUR";
}

class Ebook : Book
{
    public Ebook(string title, string author, decimal price, double megabytes) : base(title, author, price)
    {
        Megabytes = megabytes;
    }

    public double Megabytes { get; }
}

class Audiobook : Ebook
{
    public Audiobook(string title, string author, decimal price, double megabytes, string narrator)
        : base(title, author, price, megabytes) => Narrator = narrator;

    public string Narrator { get; }

    public override string ToString() => $"{base.ToString()}, read by {Narrator}";   // Book's version, extended
}

class Draft
{
    public override string? ToString() => null;     // allowed, but surprising
}
