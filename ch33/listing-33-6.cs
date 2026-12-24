// Listing 33.6: the same lambda as code and as data: Func<T, bool> and Expression<Func<T, bool>>
using System.Linq.Expressions;

// As a delegate, the lambda is compiled code: it can only be called
Func<Book, bool> asCode = b => b.Year > 1900 && b.Author == "Le Guin";

// As an expression tree, it is an object that describes the code: it can be inspected
Expression<Func<Book, bool>> asData = b => b.Year > 1900 && b.Author == "Le Guin";

Console.WriteLine($"delegate: {asCode.GetType().Name}");
Console.WriteLine($"tree:     {asData.GetType().Name}");
Console.WriteLine($"ToString: {asData}");
Console.WriteLine($"body:     {asData.Body.NodeType}, parameter: {asData.Parameters[0].Name} of type {asData.Parameters[0].Type.Name}");
Print(asData.Body, 1);

// A tree can be compiled into a delegate at run time; the result behaves like asCode
var book = new Book("The Dispossessed", "Le Guin", 1974);
Func<Book, bool> compiled = asData.Compile();
Console.WriteLine($"asCode: {asCode(book)}, compiled: {compiled(book)}");

// Trees can also be built by hand, node by node: this is x => x * 2 + 1
ParameterExpression x = Expression.Parameter(typeof(int), "x");
var built = Expression.Lambda<Func<int, int>>(
    Expression.Add(Expression.Multiply(x, Expression.Constant(2)), Expression.Constant(1)), x);
Console.WriteLine($"built: {built}, applied to 20: {built.Compile()(20)}");

// Walks the tree and prints one node per line, indented by depth
static void Print(Expression node, int depth)
{
    string indent = new(' ', depth * 2);
    if (node is BinaryExpression binary)
    {
        Console.WriteLine($"{indent}{binary.NodeType}");
        Print(binary.Left, depth + 1);
        Print(binary.Right, depth + 1);
    }
    else if (node is MemberExpression member)
    {
        Console.WriteLine($"{indent}MemberAccess .{member.Member.Name}");
        Print(member.Expression!, depth + 1);
    }
    else
    {
        Console.WriteLine($"{indent}{node.NodeType} {node}");
    }
}

record Book(string Title, string Author, int Year);
