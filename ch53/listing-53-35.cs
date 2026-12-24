// Listing 53.35: a zero with a minus sign
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
decimal left = 2.40m - 2.4m, right = 2.4m - 2.40m;
Console.WriteLine($"{left} and {right}, equal: {left == right}, less than zero: {left < 0}");
Console.WriteLine($"negative: {decimal.IsNegative(left)} and {decimal.IsNegative(right)}");
try
{
    ArgumentOutOfRangeException.ThrowIfNegative(left);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine(e.Message.ReplaceLineEndings(" "));
}
Console.WriteLine($"after Abs: {decimal.IsNegative(decimal.Abs(left))}");
