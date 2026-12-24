// Listing 28.18: recursive iterators, and what they cost
Category root = new("Books",
[
    new("Fiction",
    [
        new("Science fiction", [new("Space opera", [])]),
        new("Classics", []),
    ]),
    new("Non-fiction", [new("Nature", [])]),
]);

foreach (var (category, depth) in Tree.Recursive(root, 0))
{
    Console.WriteLine($"{new string(' ', depth * 2)}{category.Name}");
}
Console.WriteLine($"recursive: {Tree.Yields} yield returns for 7 categories");

Tree.Yields = 0;
Console.Write("with a stack: ");
foreach (Category category in Tree.WithStack(root))
{
    Console.Write($"{category.Name}; ");
}
Console.WriteLine();
Console.WriteLine($"with a stack: {Tree.Yields} yield returns for 7 categories");

record Category(string Name, Category[] Children);

static class Tree
{
    public static int Yields;                            // counts every yield return, at every level

    public static IEnumerable<(Category, int)> Recursive(Category category, int depth)
    {
        Yields++;
        yield return (category, depth);
        foreach (Category child in category.Children)
        {
            foreach (var pair in Recursive(child, depth + 1))   // each level hands the element up again
            {
                Yields++;
                yield return pair;
            }
        }
    }

    public static IEnumerable<Category> WithStack(Category root)
    {
        var pending = new Stack<Category>();
        pending.Push(root);
        while (pending.TryPop(out Category? category))
        {
            Yields++;
            yield return category;
            for (int i = category.Children.Length - 1; i >= 0; i--)   // pushed in reverse, popped in order
            {
                pending.Push(category.Children[i]);
            }
        }
    }
}
