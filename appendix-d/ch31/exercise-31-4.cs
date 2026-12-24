// Exercise 31.4: projections into anonymous types, with, equality, and a record to leave the method
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Product[] products =
[
    new("Notebook", 12.50m, "paper"), new("Pen", 3.20m, "office"), new("Lamp", 89.90m, "home"),
    new("Stapler", 15.00m, "office"), new("Mug", 12.50m, "home"),
];
const decimal Vat = 0.21m;

// Price with VAT, most expensive first; equal prices by name
var priced = products
    .Select(p => new { p.Name, p.Category, Gross = Math.Round(p.Net * (1 + Vat), 2) })
    .OrderByDescending(x => x.Gross)
    .ThenBy(x => x.Name, StringComparer.Ordinal)
    .ToList();
foreach (var item in priced)
{
    Console.WriteLine($"{item.Name,-9}{item.Category,-7}{item.Gross,7:0.00}");
}

// with: a discounted copy of each office product; the originals do not change
var discounted = priced.Where(x => x.Category == "office").Select(x => x with { Gross = Math.Round(x.Gross * 0.9m, 2) }).ToList();
Console.WriteLine($"discounted: {string.Join("; ", discounted)}");
Console.WriteLine($"original:   {priced[^1]}");                  // the Pen, last in the list

// Equals compares the properties, == the references
var mug = new { Name = "Mug", Category = "home", Gross = 15.12m };
var fromList = priced[2];                                           // the Mug from the query
Console.WriteLine($"Equals: {mug.Equals(fromList)}, ==: {mug == fromList}");

// To return the projection from a method, give it a name
Console.WriteLine($"cheapest: {string.Join(", ", Cheapest(products, 2))}");

static IEnumerable<PriceTag> Cheapest(IEnumerable<Product> products, int count) =>
    products.OrderBy(p => p.Net).ThenBy(p => p.Name, StringComparer.Ordinal)
            .Select(p => new PriceTag(p.Name, Math.Round(p.Net * (1 + Vat), 2)))
            .Take(count);

record Product(string Name, decimal Net, string Category);
record PriceTag(string Name, decimal Gross);
