// Listing 5.2: integer division vs real division
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int a = 7, b = 2;
Console.WriteLine(a / b);
Console.WriteLine(a / (double)b);
Console.WriteLine(a % b);

Console.WriteLine($"-7 / 2 = {-7 / 2}, -7 % 2 = {-7 % 2}");
Console.WriteLine($"7 / -2 = {7 / -2}, 7 % -2 = {7 % -2}");
Console.WriteLine($"7.5 % 2 = {7.5 % 2}");

int minutes = 135;
Console.WriteLine($"{minutes} minutes = {minutes / 60} h {minutes % 60} min");

int number = 1234;
Console.WriteLine($"last digit of {number}: {number % 10}, is even: {number % 2 == 0}");

int zero = 0;
try
{
    Console.WriteLine(a / zero);
}
catch (DivideByZeroException e)
{
    Console.WriteLine($"a / 0: {e.Message}");
}
Console.WriteLine($"7.0 / 0 = {7.0 / zero}");
