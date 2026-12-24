using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Library;

// A static method without parameters that returns null, or what is wrong.
[AttributeUsage(AttributeTargets.Method)]
public sealed class SelfCheckAttribute(string claim) : Attribute
{
    public string Claim { get; } = claim;
}

public sealed record CheckResult(string Claim, string? Trouble);

public static class SelfChecks
{
    // Finds the checks of a class and runs them. One that fails does not stop the others.
    public static IEnumerable<CheckResult> Run([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type type)
    {
        foreach (MethodInfo method in type.GetMethods())
        {
            if (method.GetCustomAttribute<SelfCheckAttribute>() is not SelfCheckAttribute check)
            {
                continue;
            }
            string? trouble;
            try
            {
                trouble = method.CreateDelegate<Func<string?>>()();
            }
            catch (Exception e)                                               // the check itself, or a method of another form
            {
                trouble = $"{method.Name}: {e.Message}";
            }
            yield return new CheckResult(check.Claim, trouble);
        }
    }
}

// What has to be true in the library, although no compiler can know it.
public static class FormatChecks
{
    private static readonly ImmutableArray<string> lines =
    [
        "978-0441013593;Dune;212", "", ";", "a;;b", "\"\"", "\"one; two\";3", "\"the \"\"new\"\" one\";30",
        "\"open;1", "a\"b;1", "\"a\"b;1", "a;", "\";\";\"\"\"\"",
    ];

    [SelfCheck("FieldReader divides a line like Fields")]
    public static string? SameFields() => Difference(ReadWithViews);

    [SelfCheck("IsbnCode accepts the same numbers as Isbn")]
    public static string? SameNumbers()
    {
        foreach (string text in (string[])["978-0441013593", "9780441013593", " 978 0 441 01359 3 ", "978-0441013539", "978--0441013593", "978-044101359", ""])
        {
            string? first = Isbn.Parse(text).Value as string;
            string? second = IsbnCode.TryParse(text, out IsbnCode code) ? code.ToString() : null;
            if (first != second)
            {
                return $"'{text}' is {first ?? "nothing"} for Isbn, and {second ?? "nothing"} for IsbnCode";
            }
        }
        return null;
    }

    [SelfCheck("Fields can read what Export writes")]
    public static string? ExportIsReadable()
    {
        var loan = new LateLoan("978-0441013593", "Dune; \"new\"", new DateOnly(2027, 3, 26), 1.5m, "Ana");
        string line = Export.Lines([loan]).Last();
        return Fields.Split(line).Value is ImmutableArray<string> and [_, "Dune; \"new\"", "2027-03-26", "1.50"] ? null : $"wrong line: {line}";
    }

    [SelfCheck("every command has a usage")]
    public static string? AllCommandsExplained() => Help.WithoutUsage is [] ? null : $"not explained: {string.Join(", ", Help.WithoutUsage)}";

    // The first line that somebody else divides in a different way than Fields. No fields at all: null
    public static string? Difference(Func<string, string[]?> other)
    {
        foreach (string line in lines)
        {
            string[]? expected = Fields.Split(line).Value is ImmutableArray<string> fields ? [.. fields] : null, actual = other(line);
            if (expected is null ? actual is not null : actual is null || !expected.SequenceEqual(actual))
            {
                return $"{line} is {Show(actual)} instead of {Show(expected)}";
            }
        }
        return null;

        static string Show(string[]? fields) => fields is null ? "refused" : $"[{string.Join(" | ", fields)}]";
    }

    private static string[]? ReadWithViews(string line)
    {
        var fields = new List<string>();
        var reader = new FieldReader(line);
        while (reader.TryRead(out ReadOnlySpan<char> field))
        {
            fields.Add(field is ['"', .. var inner, '"'] ? inner.ToString().Replace("\"\"", "\"") : field.ToString());
        }
        return reader.IsBroken ? null : [.. fields];
    }
}
