using System.Linq.Expressions;

namespace Calculator;

// Turns a C# lambda, captured as an expression tree, into our own tree: property patterns
// recognize the nodes of System.Linq.Expressions, as in Listing 34.10.
public static class FromLinq
{
    public static Expr Convert(Expression<Func<double, double>> lambda) => Convert(lambda.Body);

    private static Expr Convert(Expression node) => node switch
    {
        ConstantExpression { Value: double value } => new Num(value),
        ParameterExpression { Name: var name } => new Var(name ?? "x"),
        UnaryExpression { NodeType: ExpressionType.Negate, Operand: var operand } => new Neg(Convert(operand)),
        BinaryExpression { NodeType: var type, Left: var left, Right: var right } => type switch
        {
            ExpressionType.Add => new Add(Convert(left), Convert(right)),
            ExpressionType.Subtract => new Sub(Convert(left), Convert(right)),
            ExpressionType.Multiply => new Mul(Convert(left), Convert(right)),
            ExpressionType.Divide => new Div(Convert(left), Convert(right)),
            _ => throw new NotSupportedException($"the operator {type}"),
        },
        // Arguments is a ReadOnlyCollection<Expression>: it has Count and an indexer, so list patterns work
        MethodCallExpression { Method: { DeclaringType.Name: "Math", Name: "Pow" }, Arguments: [var x, var y] }
            => new Pow(Convert(x), Convert(y)),
        MethodCallExpression { Method: { DeclaringType.Name: "Math", Name: var name }, Arguments: [var argument] }
            => new Call(name.ToLowerInvariant() is "log" ? "ln" : name.ToLowerInvariant(), Convert(argument)),
        _ => throw new NotSupportedException($"{node.NodeType}: {node}"),
    };
}
