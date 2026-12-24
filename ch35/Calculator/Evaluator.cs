using System.Globalization;

namespace Calculator;

public static class Evaluator
{
    // One arm per kind of node; no discard, so a new kind of node is a warning here.
    public static double Evaluate(this Expr expr, IReadOnlyDictionary<string, double> variables) => expr switch
    {
        Num(var value) => value,
        Var(var name) => variables.TryGetValue(name, out double value)
            ? value
            : throw new KeyNotFoundException($"the variable '{name}' has no value"),
        Neg(var operand) => -operand.Evaluate(variables),
        Add(var left, var right) => left.Evaluate(variables) + right.Evaluate(variables),
        Sub(var left, var right) => left.Evaluate(variables) - right.Evaluate(variables),
        Mul(var left, var right) => left.Evaluate(variables) * right.Evaluate(variables),
        Div(var left, var right) => left.Evaluate(variables) / right.Evaluate(variables),
        Pow(var left, var right) => Math.Pow(left.Evaluate(variables), right.Evaluate(variables)),
        Call(var function, var argument) => Apply(function, argument.Evaluate(variables)),
    };

    private static double Apply(string function, double x) => function switch
    {
        "sqrt" => Math.Sqrt(x),
        "sin" => Math.Sin(x),
        "cos" => Math.Cos(x),
        "exp" => Math.Exp(x),
        "ln" => Math.Log(x),
        _ => throw new KeyNotFoundException($"no function called '{function}'"),
    };

    // Text with as few parentheses as possible: a child needs them only when it binds less tightly.
    public static string Show(this Expr expr) => expr switch
    {
        Num(var value) => value.ToString(CultureInfo.InvariantCulture),
        Var(var name) => name,
        Neg(var operand) => $"-{Wrap(operand, Precedence(expr) + 1)}",
        Call(var function, var argument) => $"{function}({argument.Show()})",
        Add(var left, var right) => $"{Wrap(left, 1)} + {Wrap(right, 1)}",
        Sub(var left, var right) => $"{Wrap(left, 1)} - {Wrap(right, 2)}",          // a - (b - c)
        Mul(var left, var right) => $"{Wrap(left, 2)} * {Wrap(right, 2)}",
        Div(var left, var right) => $"{Wrap(left, 2)} / {Wrap(right, 3)}",          // a / (b * c)
        Pow(var left, var right) => $"{Wrap(left, 5)}^{Wrap(right, 4)}",            // (a^b)^c, a^b^c
    };

    private static string Wrap(Expr expr, int needed) =>
        Precedence(expr) >= needed ? expr.Show() : $"({expr.Show()})";

    private static int Precedence(Expr expr) => expr switch
    {
        Add or Sub => 1,
        Mul or Div => 2,
        Neg => 3,
        Pow => 4,
        Num { Value: < 0 } => 3,                                                      // shown with a minus sign
        Num or Var or Call => 5,
    };
}
