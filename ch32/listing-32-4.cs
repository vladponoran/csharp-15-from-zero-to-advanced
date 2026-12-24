// Listing 32.4: Min, Max, MinBy and MaxBy: the largest value, or the item with the largest key
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Book[] books =
[
    new("Dune", "Herbert", 1965, 412),
    new("Emma", "Austen", 1815, 474),
    new("The Dispossessed", "Le Guin", 1974, 387),
    new("Pride and Prejudice", "Austen", 1813, 474),
    new("Neuromancer", "Gibson", 1984, 271),
];

// Max with a selector returns the largest key; MaxBy returns the item that has it
Console.WriteLine($"Max(pages):   {books.Max(b => b.Pages)}");
Console.WriteLine($"MaxBy(pages): {books.MaxBy(b => b.Pages)}");
Console.WriteLine($"MinBy(year):  {books.MinBy(b => b.Year)}");
// Two books have 474 pages: MaxBy returns the first of them
Console.WriteLine($"first of the longest: {books.MaxBy(b => b.Pages)!.Title}");

// Min and Max of the items themselves, with their natural order or with a comparer
string[] authors = ["Austen", "du Maurier", "Gibson", "Herbert"];
Console.WriteLine($"Max(): {authors.Max()}, Max(Ordinal): {authors.Max(StringComparer.Ordinal)}");

// Empty sequences: a value type has no answer, a reference or nullable type answers null
int[] noPages = [];
try
{
    Console.WriteLine(noPages.Max());
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Max of no int: {e.Message}");
}
int?[] noNullablePages = [];
Console.WriteLine($"Max of no int?: {noNullablePages.Max()?.ToString() ?? "null"}");
Book[] noBooks = [];
Console.WriteLine($"MaxBy of no book: {noBooks.MaxBy(b => b.Pages)?.ToString() ?? "null"}");

// NaN is the smallest double for Min and Max
double[] readings = [2.5, double.NaN, 7.0];
Console.WriteLine($"Min: {readings.Min()}, Max: {readings.Max()}");

// The generic Max compiles for any type, and needs a comparison only at run time
Ticket[] tickets = [new(3), new(5)];
try
{
    Console.WriteLine(tickets.Max());
}
catch (ArgumentException e)
{
    Console.WriteLine($"Max of tickets: {e.GetType().Name}: {e.Message}");
}

record Book(string Title, string Author, int Year, int Pages)
{
    public override string ToString() => $"{Title} ({Year}, {Pages} pages)";
}

record Ticket(int Number);
