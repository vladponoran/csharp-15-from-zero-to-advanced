// Program.cs: the top-level statements
using System.Globalization;
using Desk.Extensions;
using Vendor.Catalog;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string[] lines =
[
    "978-0441013593;Dune;Frank Herbert;1965;Paperback;12.40",
    "978-0141439587;Emma;Jane Austen;1815;Hardcover;24.00",
    "978-0691096124;Walden;Henry David Thoreau;1854;Ebook;4.99",
    "978-0060883287;One Hundred Years of Solitude;Gabriel Garcia Marquez;1967;Audiobook;19.95",
    "978-0141182803;Ulysses;James Joyce;1922",
    "978-1400033416;Beloved;Toni Morrison;1987;Paperback;15.00",
];

Shelf shelf = new Shelf("A-1", 4);
foreach (string line in lines)
{
    try
    {
        Item item = Item.Parse(line);           // a static extension member
        shelf += item;                          // an extension compound assignment operator
        Console.WriteLine($"added    {item.Title}");
    }
    catch (FormatException e)
    {
        Console.WriteLine($"skipped  {e.Message}");
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"refused  {e.Message}");
    }
}

Console.WriteLine($"\nShelf {shelf.Label}: {shelf.Used} of {shelf.Count} slots, full: {shelf.IsFull}");
for (int slot = 0; slot < shelf.Count; slot++)
{
    Item? item = shelf[slot];                   // an extension indexer
    string kind = item is null ? "" : item.IsDigital ? "digital" : "print";
    Console.WriteLine($"  [{slot}] {item?.Citation ?? "(empty)",-62} {kind}");
}

Console.WriteLine($"last slot: {shelf[^1]?.Title}");
var (title, author, year) = shelf["978-0141439587"]!;   // the indexer by ISBN, then Deconstruct
Console.WriteLine($"by ISBN:   {title} by {author}, {shelf["978-0141439587"]!.AgeIn(2026)} years old");
Console.WriteLine($"missing:   {shelf["978-0000000000"]?.Title ?? "(not on this shelf)"}");

shelf[2] = null;                                // the extension indexer's set accessor
Console.WriteLine($"after removing slot 2: {shelf.Used} used, value {shelf.TotalValue:F2}");
