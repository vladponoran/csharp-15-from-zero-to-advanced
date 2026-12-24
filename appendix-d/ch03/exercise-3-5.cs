// Exercise 3.5 (solution): a keyboard calculator
using static System.Math;

Console.Write("First number: ");
int a = int.Parse(Console.ReadLine() ?? "0");

Console.Write("Second number: ");
int b = int.Parse(Console.ReadLine() ?? "0");

Console.WriteLine($"Sum: {a + b}");
Console.WriteLine($"Product: {a * b}");
Console.WriteLine($"Larger: {Max(a, b)}");
