// Exercise 44.2: keys and values
using System.Text.RegularExpressions;

string[] lines =
[
    """time=08:15:02 level=warn source="mail server" wait=3000""",
    """level=info  source=desk text="Ana said \"thank you\"" time=08:16:40""",
    """time=08:17:00 level=warn level=info source=desk""",
    """time=08:18:00 source="mail server level=warn""",
    "",
];
var entries = new List<Dictionary<string, string>>();
foreach (var (line, i) in lines.Select((line, i) => (line, i)))
{
    if (Pairs.Read(line, out string problem) is { } entry)
    {
        entries.Add(entry);
        Console.WriteLine($"{i + 1}: {string.Join(" | ", entry.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => $"{p.Key} = {p.Value}"))}");
    }
    else
    {
        Console.WriteLine($"{i + 1}: {problem}");
    }
}
Console.WriteLine($"warnings from: {string.Join(", ", entries.Where(e => e.GetValueOrDefault("level") == "warn").Select(e => e["source"]))}");

static partial class Pairs
{
    [GeneratedRegex("""
        \G \s* (?<key> [A-Za-z]\w* ) = (?: " (?<quoted> (?: [^"\\] | \\. )* ) " | (?<plain> [^\s"]+ ) ) (?= \s | \z )
        """, RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex Pair { get; }

    [GeneratedRegex(@"\\(.)")]
    private static partial Regex Escaped { get; }

    public static Dictionary<string, string>? Read(string line, out string problem)
    {
        var entry = new Dictionary<string, string>(StringComparer.Ordinal);
        int end = 0;
        foreach (Match m in Pair.Matches(line))
        {
            string value = m.Groups["quoted"].Success ? Escaped.Replace(m.Groups["quoted"].Value, "$1") : m.Groups["plain"].Value;
            if (!entry.TryAdd(m.Groups["key"].Value, value))
            {
                problem = $"the key {m.Groups["key"].Value} appears twice";
                return null;
            }
            end = m.Index + m.Length;
        }
        problem = string.IsNullOrWhiteSpace(line[end..]) ? "" : $"cannot read from position {end}: {line[end..].Trim()}";
        return problem == "" ? entry : null;
    }
}
