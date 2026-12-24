// Challenge 5 (solution): averages that overflow
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int a = 2_000_000_000, b = 1_000_000_000, c = 1_500_000_000;

int intSum = a + b + c;
Console.WriteLine($"int sum: {intSum}, average: {intSum / 3}");

try
{
    int checkedSum = checked(a + b + c);
    Console.WriteLine(checkedSum);
}
catch (OverflowException e)
{
    Console.WriteLine($"checked: {e.Message}");
}

long longSum = (long)a + b + c;
Console.WriteLine($"long sum: {longSum}, average: {longSum / 3}");

int x = 1, y = 2, z = 2;
double average = (x + y + z) / 3.0;
Console.WriteLine($"average of 1, 2, 2: {Math.Round(average, 2)}");
