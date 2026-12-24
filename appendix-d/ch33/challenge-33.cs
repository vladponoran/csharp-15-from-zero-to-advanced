#!/usr/bin/env dotnet
// Challenge 33: a query provider of our own, which writes SQL for a query and then runs it in memory
#:property PublishAot=false
using System.Collections;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;

Book[] rows =
[
    new("Dune", "Herbert", 1965, 412), new("Emma", "Austen", 1815, 474),
    new("The Dispossessed", "Le Guin", 1974, 387), new("Persuasion", "Austen", 1817, 249),
    new("Neuromancer", "Gibson", 1984, 271), new("Kim", "Kipling", 1901, 368),
];
IQueryable<Book> books = new SqlQuery<Book>(new SqlProvider<Book>("Books", rows));

var modern = books.Where(b => b.Year > 1900 && b.Pages < 400).OrderBy(b => b.Author).ThenByDescending(b => b.Year).Select(b => b.Title);
Console.WriteLine($"query type: {modern.GetType().Name}; nothing has run yet");
Console.WriteLine($"=> {string.Join(", ", modern)}");

string wanted = "Austen";
var page = books.Where(b => b.Author == wanted).OrderBy(b => b.Year).Skip(1).Take(1);
Console.WriteLine($"=> {string.Join(", ", page.Select(b => b.Title))}");

Console.WriteLine($"=> {books.Count(b => b.Pages > 300)}");
Console.WriteLine($"=> {books.OrderByDescending(b => b.Pages).First().Title}");
try
{
    Console.WriteLine(books.Where(b => b.Title.StartsWith("The")).ToList().Count);
}
catch (NotSupportedException e)
{
    Console.WriteLine($"=> NotSupportedException: {e.Message}");
}

record Book(string Title, string Author, int Year, int Pages);

// The query object: an expression tree and the provider that knows how to run it
sealed class SqlQuery<T> : IOrderedQueryable<T>
{
    public SqlQuery(IQueryProvider provider)
    {
        Provider = provider;
        Expression = Expression.Constant(this);           // the root of every query: the table itself
    }

    public SqlQuery(IQueryProvider provider, Expression expression)
    {
        Provider = provider;
        Expression = expression;
    }

    public Type ElementType => typeof(T);
    public Expression Expression { get; }
    public IQueryProvider Provider { get; }

    public IEnumerator<T> GetEnumerator() => Provider.Execute<IEnumerable<T>>(Expression).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

sealed class SqlProvider<TRow>(string table, IEnumerable<TRow> rows) : IQueryProvider
{
    // Queryable's operators call CreateQuery: the query grows by one method call, nothing runs
    public IQueryable<TElement> CreateQuery<TElement>(Expression expression) => new SqlQuery<TElement>(this, expression);

    public IQueryable CreateQuery(Expression expression) =>
        throw new NotSupportedException("only the generic CreateQuery is supported");

    // Enumeration and the immediate operators call Execute: we print the SQL, then let LINQ to Objects run the tree
    public TResult Execute<TResult>(Expression expression)
    {
        Console.WriteLine($"-- {new SqlWriter(table).Write(expression)}");
        IQueryable<TRow> memory = rows.AsQueryable();
        Expression rewritten = new ReplaceRoot(memory.Expression).Visit(expression);
        return typeof(TResult).IsGenericType && typeof(TResult).GetGenericTypeDefinition() == typeof(IEnumerable<>)
            ? (TResult)memory.Provider.CreateQuery(rewritten)
            : memory.Provider.Execute<TResult>(rewritten);
    }

    public object? Execute(Expression expression) => Execute<object>(expression);

    // Puts the in-memory rows where the tree has our query object
    private sealed class ReplaceRoot(Expression root) : ExpressionVisitor
    {
        protected override Expression VisitConstant(ConstantExpression node) =>
            node.Value is SqlQuery<TRow> ? root : node;
    }
}

// Walks the chain of Queryable calls from the outside in, and writes the clauses of one SELECT
sealed class SqlWriter(string table)
{
    private string columns = "*";
    private readonly List<string> where = [];
    private readonly List<string> orderBy = [];
    private string? limit, offset;

    public string Write(Expression expression)
    {
        Visit(expression);
        string sql = $"SELECT {columns} FROM \"{table}\"";
        if (where.Count > 0)
        {
            sql += $" WHERE {string.Join(" AND ", where)}";
        }
        if (orderBy.Count > 0)
        {
            sql += $" ORDER BY {string.Join(", ", orderBy)}";
        }
        if (limit is not null || offset is not null)
        {
            sql += $" LIMIT {limit ?? "-1"}";
        }
        if (offset is not null)
        {
            sql += $" OFFSET {offset}";
        }
        return sql;
    }

    private void Visit(Expression node)
    {
        if (node is ConstantExpression)
        {
            return;                                        // the root: the table
        }
        if (node is not MethodCallExpression call || call.Method.DeclaringType != typeof(Queryable))
        {
            throw new NotSupportedException($"cannot translate {node}");
        }
        Visit(call.Arguments[0]);                          // the inner part of the chain first
        LambdaExpression? lambda = call.Arguments.Count > 1 && call.Arguments[1] is UnaryExpression quote
            ? (LambdaExpression)quote.Operand              // Queryable wraps every lambda in a Quote node
            : null;
        string name = call.Method.Name;
        if (name == "Where" || ((name == "Count" || name == "First") && lambda is not null))
        {
            where.Add(Condition(lambda!.Body));
        }
        if (name == "OrderBy" || name == "ThenBy" || name == "OrderByDescending" || name == "ThenByDescending")
        {
            if (name.StartsWith("OrderBy"))
            {
                orderBy.Clear();                           // a new OrderBy replaces the previous order
            }
            orderBy.Add(Condition(lambda!.Body) + (name.EndsWith("Descending") ? " DESC" : ""));
        }
        else if (name == "Select")
        {
            columns = Condition(lambda!.Body);
        }
        else if (name == "Take" || name == "Skip")
        {
            string count = Condition(call.Arguments[1]);
            if (name == "Take")
            {
                limit = count;
            }
            else
            {
                offset = count;
            }
        }
        else if (name == "Count")
        {
            columns = "COUNT(*)";
        }
        else if (name == "First")
        {
            limit = "1";
        }
        else if (name != "Where")
        {
            throw new NotSupportedException($"the operator {name} is not supported");
        }
    }

    private static readonly Dictionary<ExpressionType, string> Operators = new()
    {
        [ExpressionType.AndAlso] = "AND", [ExpressionType.OrElse] = "OR",
        [ExpressionType.Equal] = "=", [ExpressionType.NotEqual] = "<>",
        [ExpressionType.GreaterThan] = ">", [ExpressionType.GreaterThanOrEqual] = ">=",
        [ExpressionType.LessThan] = "<", [ExpressionType.LessThanOrEqual] = "<=",
    };

    // The translator of exercise 33.3, reduced to what this challenge needs
    private static string Condition(Expression node)
    {
        if (node is BinaryExpression binary && Operators.TryGetValue(binary.NodeType, out string? op))
        {
            return $"({Condition(binary.Left)} {op} {Condition(binary.Right)})";
        }
        if (node is MemberExpression member && member.Expression is ParameterExpression)
        {
            return $"\"{member.Member.Name}\"";
        }
        if (node is MemberExpression captured && captured.Expression is ConstantExpression closure && captured.Member is FieldInfo field)
        {
            return Literal(field.GetValue(closure.Value));
        }
        if (node is ConstantExpression constant)
        {
            return Literal(constant.Value);
        }
        throw new NotSupportedException($"cannot translate {node}");
    }

    private static string Literal(object? value)
    {
        if (value is string text)
        {
            return $"'{text.Replace("'", "''")}'";
        }
        if (value is IFormattable number)
        {
            return number.ToString(null, CultureInfo.InvariantCulture);
        }
        return value is null ? "NULL" : throw new NotSupportedException($"cannot write a {value.GetType().Name} as SQL");
    }
}
