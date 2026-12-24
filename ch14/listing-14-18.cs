// Listing 14.18: a primary constructor: parameters in the class header
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Product pen = new Product("pen", 2.50m);
Product box = new Product("  box  ", 7.90m, 12);
Product sample = new Product("sample");             // a secondary constructor
Console.WriteLine(pen.Describe());
Console.WriteLine(box.Describe());
Console.WriteLine(sample.Describe());
Console.WriteLine($"value of the boxes in stock: {box.StockValue():F2}");

try
{
    Product bad = new Product(" ", 1m);
}
catch (ArgumentException e)
{
    Console.WriteLine($"refused: {e.Message}");
}

class Product(string name, decimal price, int stock = 0)
{
    public string Name { get; } = string.IsNullOrWhiteSpace(name)
        ? throw new ArgumentException("A product needs a name.", nameof(name))
        : name.Trim();

    public decimal Price { get; } = price >= 0
        ? price
        : throw new ArgumentOutOfRangeException(nameof(price));

    public int Stock { get; private set; } = stock;

    public Product(string name) : this(name, 0m)     // must chain to the primary constructor
    {
        Console.WriteLine($"  secondary constructor for {Name}");
    }

    public decimal StockValue() => Price * Stock;

    public string Describe() => $"{Name}: {Price:F2}, {Stock} in stock";
}
