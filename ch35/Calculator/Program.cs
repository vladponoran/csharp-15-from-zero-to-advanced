using System.Globalization;
using System.Linq.Expressions;
using Calculator;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var at = new Dictionary<string, double> { ["x"] = 2, ["y"] = 0.5 };

// 1. Parse, print with the fewest parentheses, evaluate for x = 2 and y = 0.5
string[] inputs = ["1 + 2 * 3", "(1 + 2) * 3", "2 ^ 3 ^ 2", "(2 ^ 3) ^ 2", "8 - (3 - 1)", "8 - 3 - 1",
                   "-x ^ 2", "x / (y * 4)", "sqrt(x * 8) + sin(0)"];
foreach (string input in inputs)
{
    Expr expr = Parser.Parse(input);
    Console.WriteLine($"{input,-22} {expr.Show(),-20} = {expr.Evaluate(at)}");
}

// 2. The tree itself: records print their structure
Console.WriteLine(Parser.Parse("2 * x + 1"));

// 3. Simplification: constants folded, neutral elements removed, equal parts recognized
foreach (string input in new[] { "0 + x * 1", "2 * 3 + x - 0", "x * 2 * 3", "(x + y) - (x + y)", "--x / 1", "y ^ (4 - 3)" })
{
    Console.WriteLine($"{input,-22} -> {Parser.Parse(input).Simplify().Show()}");
}

// 4. Derivatives with respect to x, simplified
foreach (string input in new[] { "x ^ 3", "3 * x ^ 2 + 2 * x + 1", "sin(x) * x", "1 / x", "exp(2 * x)", "ln(x ^ 2)", "y * x" })
{
    Expr derivative = Parser.Parse(input).Derive("x");
    Console.WriteLine($"d/dx {input,-22} = {derivative.Show(),-28} at x=2: {derivative.Evaluate(at):0.####}");
}

// 5. Errors: each one comes from an arm that throws
foreach (string input in new[] { "2 * (x + 1", "3 + * 4", "4 x", "2 # 3", "z + 1", "cbrt(8)" })
{
    try
    {
        Console.WriteLine(Parser.Parse(input).Evaluate(at));
    }
    catch (Exception e) when (e is FormatException or KeyNotFoundException)
    {
        Console.WriteLine($"{input,-22} {e.GetType().Name}: {e.Message}");
    }
}

// 6. From a C# lambda: the same tree, the same results as the compiled delegate
Expression<Func<double, double>>[] lambdas = [x => x * x - 3 * x + 2, x => Math.Sqrt(x) / (1 + Math.Pow(x, 2)), x => -Math.Sin(x)];
foreach (var lambda in lambdas)
{
    Expr expr = FromLinq.Convert(lambda);
    Console.WriteLine($"{lambda.Body,-42} -> {expr.Show(),-22} ours {expr.Evaluate(at):0.######}, compiled {lambda.Compile()(2):0.######}");
}
