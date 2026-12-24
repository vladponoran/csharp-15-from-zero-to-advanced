using System.Linq.Expressions;

namespace Library;

// Search criteria as expression trees: they can be printed, combined, compiled for a list in memory,
// or handed unchanged to a query provider such as Entity Framework Core.
public static class Filters
{
    public static Expression<Func<Book, bool>> Everything { get; } = b => true;

    public static Expression<Func<Book, bool>> ByAuthor(string author) => b => b.Author.ToLower() == author.ToLower();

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

    // An ExpressionVisitor copies a tree, changing only the nodes whose Visit method is overridden.
    private sealed class ReplaceParameter(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : node;
    }
}
