// Listing 4.4: float, double and decimal
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

float f = 1f / 3;
double d = 1.0 / 3;
decimal m = 1m / 3;
Console.WriteLine($"float:   {f}");
Console.WriteLine($"double:  {d}");
Console.WriteLine($"decimal: {m}");

Console.WriteLine($"0.1 + 0.2 (double)  = {0.1 + 0.2}");
Console.WriteLine($"0.1 + 0.2 == 0.3    : {0.1 + 0.2 == 0.3}");
Console.WriteLine($"0.1m + 0.2m (decimal) = {0.1m + 0.2m}");
Console.WriteLine($"0.1m + 0.2m == 0.3m : {0.1m + 0.2m == 0.3m}");
