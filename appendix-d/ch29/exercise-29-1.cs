// Exercise 29.1: a calculator driven by a table of delegates
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Dictionary<string, Func<double, double, double>> operations = new()
{
    ["+"] = (a, b) => a + b,
    ["-"] = (a, b) => a - b,
    ["*"] = (a, b) => a * b,
    ["/"] = (a, b) => b == 0 ? throw new DivideByZeroException() : a / b,
    ["^"] = Math.Pow,                                  // a method group fits as well
};
operations["max"] = Math.Max;                          // Math.Max has many overloads: the double one is chosen

string[] inputs = ["3 + 4", "10 / 4", "2 ^ 10", "7 max 3", "1 / 0", "5 % 2", "x * 2"];
foreach (string input in inputs)
{
    Console.WriteLine($"{input,-8} => {Evaluate(input, operations)}");
}

static string Evaluate(string input, Dictionary<string, Func<double, double, double>> operations)
{
    string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length != 3)
    {
        return "expected: number operator number";
    }
    if (!double.TryParse(parts[0], out double left) || !double.TryParse(parts[2], out double right))
    {
        return "not a number";
    }
    if (!operations.TryGetValue(parts[1], out Func<double, double, double>? operation))
    {
        return $"unknown operator '{parts[1]}'";
    }
    try
    {
        return operation(left, right).ToString();
    }
    catch (DivideByZeroException)
    {
        return "division by zero";
    }
}
