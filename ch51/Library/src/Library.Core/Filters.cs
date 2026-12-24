using System.Linq.Expressions;
using System.Reflection;

namespace Library;

// Search criteria as expression trees: they can be printed, combined, compiled for a list in memory,
// or handed unchanged to a query provider such as Entity Framework Core.
public static class Filters
{
    public static Expression<Func<Book, bool>> Everything { get; } = b => true;

#pragma warning disable CA1304, CA1311, CA1862                                // a database knows ToLower(), but none of the methods that they recommend
    public static Expression<Func<Book, bool>> ByAuthor(string author) => b => b.Author.ToLower() == author.ToLower();
#pragma warning restore CA1304, CA1311, CA1862

    public static Expression<Func<Book, bool>> PublishedFrom(int year) => b => b.Year >= year;

    public static Expression<Func<Book, bool>> ShorterThan(int pages) => b => b.Pages < pages;

    // Combines two criteria into one tree: the body of the second is rewritten to use the parameter of the first.
    public static Expression<Func<Book, bool>> And(this Expression<Func<Book, bool>> first, Expression<Func<Book, bool>> second)
    {
        if (first == Everything)
        {
            return second;
        }
        ParameterExpression b = first.Parameters[0];
        Expression secondBody = new ReplaceParameter(second.Parameters[0], b).Visit(second.Body);
        return Expression.Lambda<Func<Book, bool>>(Expression.AndAlso(first.Body, secondBody), b);
    }

    // A criterion in words, for the log: one arm per shape of node, recognized with property patterns.
    public static string Explain(this Expression<Func<Book, bool>> criterion) => Explain(criterion.Body);

    private static string Explain(Expression node) => node switch
    {
        ConstantExpression { Value: true } => "every book",
        BinaryExpression
        {
            NodeType: ExpressionType.Equal,
            Left: MethodCallExpression { Method.Name: "ToLower", Object: { } left },
            Right: MethodCallExpression { Method.Name: "ToLower", Object: { } right },
        } => $"{Explain(left)} is {Explain(right)}, in any case",
        BinaryExpression { NodeType: ExpressionType.AndAlso } b => $"{Explain(b.Left)} and {Explain(b.Right)}",
        BinaryExpression { NodeType: ExpressionType.OrElse } b => $"({Explain(b.Left)} or {Explain(b.Right)})",
        BinaryExpression b => $"{Explain(b.Left)} {Operator(b.NodeType)} {Explain(b.Right)}",
        MemberExpression { Expression: ParameterExpression, Member.Name: var property } => property.ToLowerInvariant(),
        MemberExpression { Expression: ConstantExpression { Value: var closure }, Member: FieldInfo field }
            => Quote(field.GetValue(closure)),
        ConstantExpression { Value: var value } => Quote(value),
        _ => node.ToString(),
    };

    private static string Operator(ExpressionType type) => type switch
    {
        ExpressionType.Equal => "is",
        ExpressionType.NotEqual => "is not",
        ExpressionType.LessThan => "<",
        ExpressionType.LessThanOrEqual => "<=",
        ExpressionType.GreaterThan => ">",
        ExpressionType.GreaterThanOrEqual => ">=",
        _ => type.ToString(),
    };

    private static string Quote(object? value) => value switch
    {
        string text => $"'{text}'",
        null => "nothing",
        _ => $"{value}",
    };

    // An ExpressionVisitor copies a tree, changing only the nodes whose Visit method is overridden.
    private sealed class ReplaceParameter(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : node;
    }
}
