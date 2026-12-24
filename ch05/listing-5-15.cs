// Listing 5.15: decimal arithmetic is always checked
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

decimal third = 1m / 3m;
Console.WriteLine($"1m / 3m       = {third}");
Console.WriteLine($"(1m / 3m) * 3 = {third * 3}");
Console.WriteLine($"10.50m * 3    = {10.50m * 3}");

decimal big = decimal.MaxValue;
try
{
    Console.WriteLine(unchecked(big + 1));
}
catch (OverflowException e)
{
    Console.WriteLine($"decimal.MaxValue + 1: {e.Message}");
}

decimal zero = 0;
try
{
    Console.WriteLine(10m / zero);
}
catch (DivideByZeroException e)
{
    Console.WriteLine($"10m / 0: {e.Message}");
}

double dzero = 0;
Console.WriteLine($"10.0 / 0 = {10.0 / dzero}");
