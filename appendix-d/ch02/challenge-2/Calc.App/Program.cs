// Challenge 2 (solution): Calc.App, a console app that uses Calc.Core
using Calc.Core;

int[] numbers = new int[args.Length];
for (int i = 0; i < args.Length; i++)
{
    numbers[i] = int.Parse(args[i]);
}

Console.WriteLine($"Numbers: {numbers.Length}");
Console.WriteLine($"Sum:     {Statistics.Sum(numbers)}");
Console.WriteLine($"Average: {Statistics.Average(numbers)}");
