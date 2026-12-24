// Listing 6.7: alignment and custom numeric formats
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string[] products = ["Pen", "Notebook", "Backpack"];
decimal[] prices = [2.5m, 12.99m, 149m];

Console.WriteLine($"|{"Product",-10}|{"Price",10}|");
for (int i = 0; i < products.Length; i++)
{
    Console.WriteLine($"|{products[i],-10}|{prices[i],10:F2}|");
}

double n = 1234.5;
Console.WriteLine($"0.00     -> {n:0.00}");
Console.WriteLine($"#,##0.## -> {n:#,##0.##}");
Console.WriteLine($"00000    -> {42:00000}");
Console.WriteLine($"#.##     -> {0.5:#.##} and {0.5:0.##}");
Console.WriteLine($"0.0%     -> {0.256:0.0%}");
Console.WriteLine($"sections -> {5:+0;-0;zero} {-5:+0;-0;zero} {0:+0;-0;zero}");
Console.WriteLine($"literal  -> {7:'Item #'0}");
Console.WriteLine($"escaped  -> {7:\\#0} and {50:0\\%}");
Console.WriteLine($"ToString -> {n.ToString("F1")}, {42.ToString("X")}, {DateTime.MinValue.Year.ToString("D4")}");
