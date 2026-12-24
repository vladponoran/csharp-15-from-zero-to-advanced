namespace Calculator;

public static class Algebra
{
    // Simplifies the children first, then applies the rules to the node they form.
    public static Expr Simplify(this Expr expr) => expr switch
    {
        Num or Var => expr,
        Neg(var operand) => Rule(new Neg(operand.Simplify())),
        Call(var function, var argument) => Rule(new Call(function, argument.Simplify())),
        Add(var left, var right) => Rule(new Add(left.Simplify(), right.Simplify())),
        Sub(var left, var right) => Rule(new Sub(left.Simplify(), right.Simplify())),
        Mul(var left, var right) => Rule(new Mul(left.Simplify(), right.Simplify())),
        Div(var left, var right) => Rule(new Div(left.Simplify(), right.Simplify())),
        Pow(var left, var right) => Rule(new Pow(left.Simplify(), right.Simplify())),
    };

    // The rules of algebra, one per arm. The discard is deliberate: a node that no rule
    // improves stays as it is, whatever its kind.
    private static Expr Rule(Expr expr) => expr switch
    {
        Add(Num(var a), Num(var b)) => new Num(a + b),
        Sub(Num(var a), Num(var b)) => new Num(a - b),
        Mul(Num(var a), Num(var b)) => new Num(a * b),
        Div(Num(var a), Num(var b) and not Num(0)) => new Num(a / b),
        Neg(Num(var a)) => new Num(-a),
        Neg(Neg(var inner)) => inner,
        Add(Num(0), var x) => x,
        Add(var x, Num(0)) => x,
        Add(var x, Neg(var y)) => Rule(new Sub(x, y)),
        Sub(var x, Num(0)) => x,
        Sub(Num(0), var x) => Rule(new Neg(x)),
        Sub(var x, var y) when x == y => new Num(0),
        Mul(Num(0), _) or Mul(_, Num(0)) => new Num(0),
        Mul(Num(1), var x) => x,
        Mul(var x, Num(1)) => x,
        Mul(var x, Num(var n)) => Rule(new Mul(new Num(n), x)),                // numbers first: 2 * x
        Mul(Num(var a), Mul(Num(var b), var x)) => Rule(new Mul(new Num(a * b), x)),
        Mul(Num(-1), var x) => Rule(new Neg(x)),
        Div(var x, Num(1)) => x,
        Div(var x, var y) when x == y && y is not Num(0) => new Num(1),
        Pow(_, Num(0)) => new Num(1),
        Pow(var x, Num(1)) => x,
        Pow(Num(var a), Num(var b)) => new Num(Math.Pow(a, b)),
        _ => expr,
    };

    // The derivative with respect to one variable, simplified.
    public static Expr Derive(this Expr expr, string x) => Rate(expr, x).Simplify();

    // The rules of calculus, one per arm; the derivatives of the parts are not simplified yet.
    private static Expr Rate(Expr expr, string x) => expr switch
    {
        Num => new Num(0),
        Var(var name) when name == x => new Num(1),
        Var => new Num(0),
        Neg(var f) => new Neg(Rate(f, x)),
        Add(var f, var g) => new Add(Rate(f, x), Rate(g, x)),
        Sub(var f, var g) => new Sub(Rate(f, x), Rate(g, x)),
        Mul(var f, var g) => new Add(new Mul(Rate(f, x), g), new Mul(f, Rate(g, x))),
        Div(var f, var g) => new Div(new Sub(new Mul(Rate(f, x), g), new Mul(f, Rate(g, x))), new Pow(g, new Num(2))),
        Pow(var f, Num(var n)) => new Mul(new Mul(new Num(n), new Pow(f, new Num(n - 1))), Rate(f, x)),
        Pow(var f, var g) => new Mul(expr, new Add(new Mul(Rate(g, x), new Call("ln", f)), new Mul(g, new Div(Rate(f, x), f)))),
        Call("sin", var f) => new Mul(new Call("cos", f), Rate(f, x)),
        Call("cos", var f) => new Mul(new Neg(new Call("sin", f)), Rate(f, x)),
        Call("exp", var f) => new Mul(expr, Rate(f, x)),
        Call("ln", var f) => new Div(Rate(f, x), f),
        Call("sqrt", var f) => new Div(Rate(f, x), new Mul(new Num(2), expr)),
        Call(var function, _) => throw new NotSupportedException($"the derivative of {function}"),
    };
}
