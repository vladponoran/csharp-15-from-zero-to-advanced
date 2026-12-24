// Challenge 4 (solution): going past MaxValue
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int i = int.MaxValue;
Console.WriteLine($"int:     MaxValue + 1 = {i + 1}");

long l = long.MaxValue;
Console.WriteLine($"long:    MaxValue + 1 = {l + 1}");

float f = float.MaxValue;
Console.WriteLine($"float:   MaxValue + 1 == MaxValue: {f + 1 == f}, MaxValue * 2 = {f * 2}");

double d = double.MaxValue;
Console.WriteLine($"double:  MaxValue + 1 == MaxValue: {d + 1 == d}, MaxValue * 2 = {d * 2}");

decimal m = decimal.MaxValue;
try
{
    Console.WriteLine($"decimal: MaxValue + 1 = {m + 1}");
}
catch (OverflowException e)
{
    Console.WriteLine($"decimal: {e.GetType().Name}: {e.Message}");
}
