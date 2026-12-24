// Listing 6.6: standard numeric format strings
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

double value = 1234567.891;
int count = 42;
double ratio = 0.1234;

Console.WriteLine($"no format: {value}");
Console.WriteLine($"N:   {value:N}    N0: {value:N0}    N3: {value:N3}");
Console.WriteLine($"F:   {value:F}    F1: {value:F1}    F0: {value:F0}");
Console.WriteLine($"E:   {value:E}    E2: {value:E2}");
Console.WriteLine($"C:   {value:C}");
Console.WriteLine($"P:   {ratio:P}    P0: {ratio:P0}    P1: {ratio:P1}");
Console.WriteLine($"D5:  {count:D5}    X: {count:X}    X4: {count:X4}    B8: {count:B8}");
Console.WriteLine($"G:   {value:G}    G3: {value:G3}");
Console.WriteLine($"R:   {0.1 + 0.2:R}");
Console.WriteLine($"rounding: {2.345:F2} {2.355:F2} {2.5:F0} {3.5:F0} {-2.5:F0}");
