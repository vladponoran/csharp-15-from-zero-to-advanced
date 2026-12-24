// Listing 4.5: the limits and special values of floating-point types
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine($"double.MaxValue  = {double.MaxValue}");
Console.WriteLine($"double.Epsilon   = {double.Epsilon}");
Console.WriteLine($"decimal.MaxValue = {decimal.MaxValue}");

double zero = 0;
Console.WriteLine($"1.0 / 0  = {1.0 / zero}");
Console.WriteLine($"-1.0 / 0 = {-1.0 / zero}");
Console.WriteLine($"0.0 / 0  = {0.0 / zero}");
double nan1 = 0.0 / zero;
double nan2 = double.NaN;
Console.WriteLine($"NaN == NaN: {nan1 == nan2}");
Console.WriteLine($"double.IsNaN(0.0 / 0): {double.IsNaN(0.0 / zero)}");

double big = 16_777_217;
float asFloat = (float)big;
Console.WriteLine($"16777217 as float = {asFloat:F0}");
