#!/usr/bin/env dotnet
#:property PublishAot=false
// Exercise 47.2: what is different?
using System.Collections;
using System.Reflection;

var first = new Book("Dune", 1965, new Author("Frank Herbert", "US"), ["novel", "space"]);
var second = first with { Year = 1966, Author = new Author("F. Herbert", "US"), Tags = ["novel", "desert", "space"] };
foreach (string line in Compare.Differences(first, second))
{
    Console.WriteLine(line);
}
Book copy = first with { Tags = ["novel", "space"] };          // another array with the same content
Console.WriteLine($"a copy: {Compare.Differences(first, copy).Count()} differences, but == says {first == copy}");
Console.WriteLine(string.Join("; ", Compare.Differences(first, first with { Author = null })));
Console.WriteLine(string.Join("; ", Compare.Differences(3, "3")));

record Author(string Name, string Country);
record Book(string Title, int Year, Author? Author, string[] Tags);

static class Compare
{
    public static IEnumerable<string> Differences(object? left, object? right, string path = "")
    {
        if (left is null || right is null)
        {
            if (left is not null || right is not null)
            {
                yield return $"{Where(path)}: {left ?? "null"} -> {right ?? "null"}";
            }
            yield break;
        }
        if (left.GetType() != right.GetType())
        {
            yield return $"{Where(path)}: {left} ({left.GetType().Name}) -> {right} ({right.GetType().Name})";
            yield break;
        }
        if (left is IEnumerable and not string)
        {
            object?[] before = [.. ((IEnumerable)left).Cast<object?>()], after = [.. ((IEnumerable)right).Cast<object?>()];
            for (int i = 0; i < Math.Max(before.Length, after.Length); i++)
            {
                foreach (string line in Differences(before.ElementAtOrDefault(i), after.ElementAtOrDefault(i), $"{path}[{i}]"))
                {
                    yield return line;
                }
            }
            yield break;
        }
        // The types of .NET know themselves whether they are equal. Only our own ones are opened
        if (left.GetType().Assembly != typeof(Compare).Assembly || left is Enum)
        {
            if (!left.Equals(right))
            {
                yield return $"{Where(path)}: {left} -> {right}";
            }
            yield break;
        }
        foreach (PropertyInfo property in left.GetType().GetProperties().Where(p => p.GetIndexParameters() is []))
        {
            foreach (string line in Differences(property.GetValue(left), property.GetValue(right), path == "" ? property.Name : $"{path}.{property.Name}"))
            {
                yield return line;
            }
        }
    }

    private static string Where(string path) => path == "" ? "the whole object" : path;
}
