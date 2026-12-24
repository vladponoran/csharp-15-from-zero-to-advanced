// Listing 9.4: optional parameters and named arguments
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine(FormatPrice(1234.5m));
Console.WriteLine(FormatPrice(1234.5m, "EUR"));
Console.WriteLine(FormatPrice(1234.5m, "USD", 0));
Console.WriteLine(FormatPrice(1234.5m, decimals: 0));                  // skip currency
Console.WriteLine(FormatPrice(decimals: 1, currency: "GBP", amount: 9.99m));
Console.WriteLine(FormatPrice(1234.5m, currency: "CHF", 3));           // named, in its own position

Box("default box");
Box("wide box", width: 20);
Box("framed", border: '#');

int step = 0;
Console.WriteLine(Pair(second: Tick("b"), first: Tick("a")));

static string FormatPrice(decimal amount, string currency = "RON", int decimals = 2)
{
    return $"{amount.ToString("N" + decimals)} {currency}";
}

static void Box(string text, int width = 12, char border = '*')
{
    string line = new string(border, width);
    Console.WriteLine($"{line} {text}");
}

string Tick(string label)
{
    step++;
    Console.Write($"{label} evaluated at step {step}; ");
    return label;
}

static string Pair(string first, string second) => $"first = {first}, second = {second}";
