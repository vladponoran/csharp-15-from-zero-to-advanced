// Exercise 33.3: a small translator from expression trees to SQL WHERE clauses
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

int minimum = 1900;
string author = "O'Brien";
Show(b => b.Year > 1900 && b.Author == "Le Guin");
Show(b => b.Pages <= 300 || !(b.Year >= minimum));
Show(b => b.Author == author);                   // a captured variable becomes a value; the quote is doubled
Show(b => b.Title != null && b.Pages > b.Year);
Show(b => b.Title.StartsWith("The"));

static void Show(Expression<Func<Book, bool>> filter)
{
    try
    {
        Console.WriteLine($"{filter.Body}\n  => WHERE {Sql.Translate(filter.Body)}");
    }
    catch (NotSupportedException e)
    {
        Console.WriteLine($"{filter.Body}\n  => {e.Message}");
    }
}

static class Sql
{
    private static readonly Dictionary<ExpressionType, string> Operators = new()
    {
        [ExpressionType.AndAlso] = "AND", [ExpressionType.OrElse] = "OR",
        [ExpressionType.Equal] = "=", [ExpressionType.NotEqual] = "<>",
        [ExpressionType.GreaterThan] = ">", [ExpressionType.GreaterThanOrEqual] = ">=",
        [ExpressionType.LessThan] = "<", [ExpressionType.LessThanOrEqual] = "<=",
    };

    public static string Translate(Expression node)
    {
        if (node is BinaryExpression binary)
        {
            // A comparison with null needs IS NULL or IS NOT NULL in SQL, never = NULL
            bool equality = binary.NodeType == ExpressionType.Equal || binary.NodeType == ExpressionType.NotEqual;
            if (equality && binary.Right is ConstantExpression right && right.Value is null)
            {
                return $"{Translate(binary.Left)} {(binary.NodeType == ExpressionType.Equal ? "IS NULL" : "IS NOT NULL")}";
            }
            if (!Operators.TryGetValue(binary.NodeType, out string? op))
            {
                throw new NotSupportedException($"the operator {binary.NodeType} is not supported");
            }
            return $"({Translate(binary.Left)} {op} {Translate(binary.Right)})";
        }
        if (node is UnaryExpression unary && unary.NodeType == ExpressionType.Not)
        {
            return $"NOT {Translate(unary.Operand)}";
        }
        if (node is MemberExpression member)
        {
            if (member.Expression is ParameterExpression)
            {
                return $"\"{member.Member.Name}\"";           // a property of the row: a column
            }
            if (member.Expression is ConstantExpression closure && member.Member is FieldInfo field)
            {
                // A captured variable: a field of the closure object, read now, as a provider reads a parameter
                return Literal(field.GetValue(closure.Value));
            }
        }
        if (node is ConstantExpression constant)
        {
            return Literal(constant.Value);
        }
        throw new NotSupportedException($"cannot translate {node.NodeType}: {node}");
    }

    private static string Literal(object? value)
    {
        if (value is null)
        {
            return "NULL";
        }
        if (value is string text)
        {
            return $"'{text.Replace("'", "''")}'";
        }
        if (value is IFormattable number)
        {
            return number.ToString(null, CultureInfo.InvariantCulture);
        }
        throw new NotSupportedException($"cannot write a {value.GetType().Name} as SQL");
    }
}

record Book(string Title, string Author, int Year, int Pages);
