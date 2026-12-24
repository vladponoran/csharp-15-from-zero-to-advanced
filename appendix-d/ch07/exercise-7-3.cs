// Exercise 7.3 (solution): a calculator with a switch statement
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine(Calculate(7, '+', 2));
Console.WriteLine(Calculate(7, '-', 2));
Console.WriteLine(Calculate(7, '*', 2));
Console.WriteLine(Calculate(7, '/', 2));
Console.WriteLine(Calculate(7, '/', 0));
try
{
    Console.WriteLine(Calculate(7, '%', 2));
}
catch (ArgumentException e)
{
    Console.WriteLine($"ArgumentException: {e.Message}");
}

static double Calculate(double a, char op, double b)
{
    switch (op)
    {
        case '+':
            return a + b;
        case '-':
            return a - b;
        case '*':
            return a * b;
        case '/':
            if (b == 0)
            {
                return double.NaN;
            }
            return a / b;
        default:
            throw new ArgumentException($"Unknown operator '{op}'.", nameof(op));
    }
}
