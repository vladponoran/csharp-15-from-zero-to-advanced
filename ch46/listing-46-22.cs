// Listing 46.22: the inside of a list
using System.Runtime.InteropServices;

var stock = new List<Stock> { new("Dune", 3), new("Emma", 1), new("Kim", 0) };
// stock[0].Copies++;                                          // error CS1612: the indexer returns a copy
Span<Stock> inside = CollectionsMarshal.AsSpan(stock);
inside[0].Copies++;                                            // the element itself
foreach (ref Stock s in inside)
{
    s.Copies *= 10;
}
Console.WriteLine(string.Join(", ", stock.Select(s => $"{s.Title}: {s.Copies}")));

// The trap: the list gets a new array, and the span still shows the old one
stock.Capacity = stock.Count;
inside = CollectionsMarshal.AsSpan(stock);
stock.Add(new("Persuasion", 5));
inside[0].Copies = -1;
Console.WriteLine($"in the span: {inside[0].Copies}, in the list: {stock[0].Copies}");

struct Stock(string title, int copies)
{
    public readonly string Title = title;
    public int Copies = copies;
}
