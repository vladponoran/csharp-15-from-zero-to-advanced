// Listing 20.13: positional records in a hierarchy
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Ebook e = new Ebook("Emma", 1815, 2.5);
Console.WriteLine(e);

var (title, year, size) = e;                      // Ebook's Deconstruct: three values
Console.WriteLine($"{title}, {year}, {size} MB");

Book asBook = e;
var (t, y) = asBook;                              // Book's Deconstruct: two values
Console.WriteLine($"through Book: {t}, {y}");

Book printed = new Book("Emma", 1815);
Console.WriteLine($"printed == asBook: {printed == asBook}");

Item[] items = [new Disc("Blue", 36), new Tape("Kind of Blue", 46, 2)];
foreach (Item item in items)
{
    Console.WriteLine($"{item.Name}: {item.Describe()}");
}

record Book(string Title, int Year);

record Ebook(string Title, int Year, double SizeMb) : Book(Title, Year);

abstract record Item(string Name)
{
    public abstract string Describe();
}

sealed record Disc(string Name, int Minutes) : Item(Name)
{
    public override string Describe() => $"{Minutes} min";
}

sealed record Tape(string Name, int Minutes, int Sides) : Item(Name)
{
    public override string Describe() => $"{Minutes} min on {Sides} sides";
}
