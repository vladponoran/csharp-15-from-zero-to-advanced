// Listing 34.10: property patterns on the nodes of an expression tree
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int from = 1900;
string? noSeries = null;
Expression<Func<Book, bool>>[] conditions =
[
    b => b.Year >= from && b.Author == "Le Guin",
    b => b.Series == null || b.Series != noSeries,
    b => !(b.Pages > 500) && b.Title.StartsWith("The"),
    b => b.Rating == 5,
    b => b.Title.Length > 3,
];
foreach (var condition in conditions)
{
    Console.WriteLine($"{condition.Body}");
    try
    {
        Console.WriteLine($"  WHERE {Where(condition.Body)}");
    }
    catch (NotSupportedException e)
    {
        Console.WriteLine($"  {e.Message}");
    }
}

// One arm per shape of node: the patterns test the node's type, its NodeType and its children at once
static string Where(Expression node) => node switch
{
    BinaryExpression { NodeType: ExpressionType.Equal, Right: ConstantExpression { Value: null } } b
        => $"{Where(b.Left)} IS NULL",
    BinaryExpression { NodeType: ExpressionType.NotEqual, Right: ConstantExpression { Value: null } } b
        => $"{Where(b.Left)} IS NOT NULL",
    BinaryExpression { NodeType: ExpressionType.AndAlso or ExpressionType.OrElse } b
        => $"({Where(b.Left)} {(b.NodeType == ExpressionType.AndAlso ? "AND" : "OR")} {Where(b.Right)})",
    BinaryExpression b => $"{Where(b.Left)} {Operator(b.NodeType)} {Where(b.Right)}",
    UnaryExpression { NodeType: ExpressionType.Not, Operand: var operand } => $"NOT {Where(operand)}",
    UnaryExpression { NodeType: ExpressionType.Convert, Operand: var operand } => Where(operand),
    MemberExpression { Expression: ParameterExpression, Member.Name: var column } => column,
    MemberExpression { Expression: ConstantExpression { Value: var closure }, Member: FieldInfo field }
        => Literal(field.GetValue(closure)),
    ConstantExpression { Value: var value } => Literal(value),
    MethodCallExpression { Method.Name: "StartsWith", Object: { } target, Arguments: { Count: 1 } arguments }
        => $"{Where(target)} LIKE {Where(arguments[0])[..^1]}%'",
    _ => throw new NotSupportedException($"{node.NodeType} ({node}) cannot be translated"),
};

static string Operator(ExpressionType type) => type switch
{
    ExpressionType.Equal => "=",
    ExpressionType.NotEqual => "<>",
    ExpressionType.LessThan => "<",
    ExpressionType.LessThanOrEqual => "<=",
    ExpressionType.GreaterThan => ">",
    ExpressionType.GreaterThanOrEqual => ">=",
    _ => throw new NotSupportedException($"the operator {type}"),
};

static string Literal(object? value) => value switch
{
    null => "NULL",
    string text => $"'{text.Replace("'", "''")}'",
    bool flag => flag ? "1" : "0",
    IFormattable number => number.ToString(null, CultureInfo.InvariantCulture),
    _ => throw new NotSupportedException($"a constant of type {value.GetType().Name}"),
};

record Book(string Title, string Author, int Year, int Pages, string? Series, int? Rating);
