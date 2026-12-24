// Listing 7.3: building conditions
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string? name = null;
if (name != null && name.Length > 3)
{
    Console.WriteLine("long name");
}
else
{
    Console.WriteLine("no name, or a short one: && stopped before name.Length");
}

if (name is null || name.Length == 0)
{
    Console.WriteLine("is null works like == null, and cannot be overloaded");
}

int age = 42;
if (age is >= 18 and < 65)
{
    Console.WriteLine($"{age}: working age (a relational pattern)");
}

double ratio = 0.0 / 0.0;
if (ratio > 0.5)
{
    Console.WriteLine("ratio is large");
}
else
{
    Console.WriteLine($"ratio is {ratio}: every comparison with NaN is false, so else runs");
}
if (double.IsNaN(ratio))
{
    Console.WriteLine("double.IsNaN detects it explicitly");
}

double a = 0.1 + 0.2;
Console.WriteLine($"0.1 + 0.2 == 0.3: {a == 0.3}, within 1e-9: {Math.Abs(a - 0.3) < 1e-9}");

bool ready = true;
if (ready)
{
    Console.WriteLine("if (ready) is enough: no need for == true");
}
