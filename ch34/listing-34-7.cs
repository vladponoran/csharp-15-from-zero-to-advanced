// Listing 34.7: property patterns: properties, fields, nesting, types and the empty pattern
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var penguin = new Publisher("Penguin", "London");
Item[] items =
[
    new Book("Emma", "Austen", 1815, 474, penguin),
    new Book("Dune", "Herbert", 1965, 412, new Publisher("Chilton", "Philadelphia")),
    new Book("The Remains of the Day", "Ishiguro", 1989, 245, penguin),
    new Book("Oxford Dictionary", "Oxford", 1989, 1820, null),
    new Dvd("Persuasion", 1995, 107),
    new Dvd("Lawrence of Arabia", 1962, 228),
];

// Each property pattern tests some properties; the others do not matter
foreach (Item item in items)
{
    string shelf = item switch
    {
        Book { Pages: > 1000 } => "reference",
        Book { Year: < 1900, Author: var author } => $"classics, under {author}",
        Book { Publisher: { City: "London" } } => "British publishers",
        Book { Publisher: null } => "unknown publisher",
        Dvd { Minutes: > 180 } longFilm => $"long films ({longFilm.Minutes / 60}h {longFilm.Minutes % 60}m)",
        Dvd => "films",
        _ => "general",
    };
    Console.WriteLine($"{item.Title,-23} {shelf}");
}

// The same test written with ifs needs a type test, a null check and a comparison
Item first = items[0];
bool byIfs = first is Book b && b.Publisher != null && b.Publisher.City == "London";
bool byPattern = first is Book { Publisher: { City: "London" } };
Console.WriteLine($"ifs: {byIfs}, pattern: {byPattern}");

// The empty pattern { } matches every value that is not null; with a variable, it names the value
string? note = Lookup(1), none = Lookup(2);
Console.WriteLine($"note is {{ }}: {note is { }}, none is {{ }}: {none is { }}");
int? stock = 4;
if (stock is { } count)                                       // count is an int, not an int?
{
    Console.WriteLine($"stock: {count} ({count.GetType().Name})");
}

// Property patterns work on any type: strings, structs with fields, tuples by element name
string isbn = "978-0441013593";
var position = new Position { Row = 3, Column = 12 };
(string Name, int Age) reader = ("Ana", 17);
Console.WriteLine($"ISBN-13: {isbn is { Length: 14 }}, first row: {position is { Row: 1 }}, " +
                  $"column 12 of row 3: {position is { Row: 3, Column: 12 }}, adult: {reader is { Age: >= 18 }}");

static string? Lookup(int id) => id == 1 ? "fragile binding" : null;

abstract record Item(string Title, int Year);
record Book(string Title, string Author, int Year, int Pages, Publisher? Publisher) : Item(Title, Year);
record Dvd(string Title, int Year, int Minutes) : Item(Title, Year);
record Publisher(string Name, string City);
struct Position
{
    public int Row;                                           // public fields can be tested like properties
    public int Column;
}
