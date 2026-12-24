// Exercise 17.4: Arithmetic expressions as a closed hierarchy
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Expr[] expressions =
[
    new Add(new Number(2), new Multiply(new Number(3), new Number(4))),
    new Multiply(new Add(new Number(2), new Number(3)), new Number(4)),
    new Multiply(new Negate(new Add(new Number(1), new Number(2))), new Negate(new Number(5))),
];

foreach (Expr e in expressions)
{
    Console.WriteLine($"{ToText(e),-16} = {Evaluate(e),4}   ({CountNodes(e)} nodes)");
}

static double Evaluate(Expr e) => e switch
{
    Number n => n.Value,
    Add a => Evaluate(a.Left) + Evaluate(a.Right),
    Multiply m => Evaluate(m.Left) * Evaluate(m.Right),
    Negate g => -Evaluate(g.Operand),
};

static string ToText(Expr e) => e switch
{
    Number n => n.Value.ToString(),
    Add a => $"{ToText(a.Left)} + {ToText(a.Right)}",
    Multiply m => $"{Factor(m.Left)} * {Factor(m.Right)}",
    Negate g => g.Operand is Number ? $"-{ToText(g.Operand)}" : $"-({ToText(g.Operand)})",
};

// An operand of a product needs parentheses only if it is a sum
static string Factor(Expr e) => e is Add ? $"({ToText(e)})" : ToText(e);

static int CountNodes(Expr e) => e switch
{
    Number => 1,
    Add a => 1 + CountNodes(a.Left) + CountNodes(a.Right),
    Multiply m => 1 + CountNodes(m.Left) + CountNodes(m.Right),
    Negate g => 1 + CountNodes(g.Operand),
};

closed class Expr { }

sealed class Number(double value) : Expr
{
    public double Value { get; } = value;
}

sealed class Add(Expr left, Expr right) : Expr
{
    public Expr Left { get; } = left;
    public Expr Right { get; } = right;
}

sealed class Multiply(Expr left, Expr right) : Expr
{
    public Expr Left { get; } = left;
    public Expr Right { get; } = right;
}

sealed class Negate(Expr operand) : Expr
{
    public Expr Operand { get; } = operand;
}

// Adding this class, without changing the functions, gives three warnings:
// sealed class Subtract(Expr left, Expr right) : Expr { ... }
// warning CS8509: The switch expression does not handle all possible values of its input type
// (it is not exhaustive). For example, the pattern 'Subtract' is not covered.
// (once for Evaluate, once for ToText, once for CountNodes)
