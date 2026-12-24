// Listing 6.5: interpolation and composite formatting in detail
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string[] products = ["pens", "books"];
int[] stock = [12, 0];
Console.WriteLine($"Pens in stock: {stock[0]}, one of them is a {products[0].Replace("s", "")}");

int books = stock[1];
Console.WriteLine($"Books: {(books == 0
    ? "sold out"
    : books == 1
        ? "the last one"
        : $"{books} left")}");

string? missing = null;
object? nothing = null;
Console.WriteLine($"[{missing}] [{nothing}] [{missing ?? "default"}]");

double ratio = 0.375;
string pattern = "P1";
Console.WriteLine($"computed format: {ratio.ToString(pattern)}");

Console.WriteLine(string.Format("{0,-6}|{1,6:F1}|", "ab", 3.14159));
try
{
    Console.WriteLine(string.Format("{0} and {1}", "only one"));
}
catch (FormatException e)
{
    Console.WriteLine($"FormatException: {e.Message}");
}
try
{
    Console.WriteLine(string.Format("{0", 1));
}
catch (FormatException e)
{
    Console.WriteLine($"FormatException: {e.Message}");
}
