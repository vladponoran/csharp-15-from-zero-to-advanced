// Listing 5.4: the Math class, and why ^ is not "to the power of"
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine($"2 ^ 10          = {2 ^ 10}");
Console.WriteLine($"Math.Pow(2, 10) = {Math.Pow(2, 10)}");
Console.WriteLine($"1 << 10         = {1 << 10}");
Console.WriteLine($"Math.Sqrt(2)    = {Math.Sqrt(2)}");

Console.WriteLine($"Math.Abs(-7) = {Math.Abs(-7)}, Math.Sign(-7) = {Math.Sign(-7)}");
Console.WriteLine($"Math.Min(3, 8) = {Math.Min(3, 8)}, Math.Max(3, 8) = {Math.Max(3, 8)}");
Console.WriteLine($"Math.Clamp(150, 0, 100) = {Math.Clamp(150, 0, 100)}, Math.Clamp(-5, 0, 100) = {Math.Clamp(-5, 0, 100)}");

Console.WriteLine($"Math.Log10(1000) = {Math.Log10(1000)}, Math.Log2(1024) = {Math.Log2(1024)}, Math.Log(Math.E) = {Math.Log(Math.E)}");

Console.WriteLine($"Math.PI = {Math.PI}, Math.E = {Math.E}");
Console.WriteLine($"Math.Pow(2, 0.5) = {Math.Pow(2, 0.5)}, Math.Pow(10, -2) = {Math.Pow(10, -2)}");
Console.WriteLine($"Math.Pow(3, 40) = {Math.Pow(3, 40)}");
