// Exercise 5.1 (solution): predict, then run
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine($"17 / 4 = {17 / 4}");
Console.WriteLine($"17 % 4 = {17 % 4}");
Console.WriteLine($"-17 / 4 = {-17 / 4}");
Console.WriteLine($"-17 % 4 = {-17 % 4}");
Console.WriteLine($"17 / 4.0 = {17 / 4.0}");
Console.WriteLine($"(double)(17 / 4) = {(double)(17 / 4)}");
Console.WriteLine($"2 + 3 * 4 % 5 = {2 + 3 * 4 % 5}");
Console.WriteLine($"1 << 4 >> 2 = {1 << 4 >> 2}");
