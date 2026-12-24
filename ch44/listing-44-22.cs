// Listing 44.22: fields in quotation marks
using System.Text.RegularExpressions;

// A field is a text in quotation marks, in which "" stands for one of them, or a text without any
const string Field = """
    (?<field> "(?: [^"] | "" )*" | [^";]* )
    """;
var row = new Regex($"^ {Field} (?: ; {Field} )* \\z", RegexOptions.IgnorePatternWhitespace);

foreach (string line in new[]
{
    "978-0441013593;Dune;Herbert;1965",
    "978-1400079988;\"War; and Peace\";Tolstoy;1869",
    "978-0140449136;\"the \"\"new\"\" translation\";;",
    "",
    "978-0141183633;\"Kim;Kipling;1901",
})
{
    Match m = row.Match(line);
    string[] fields = [.. m.Groups["field"].Captures.Select(c => Unquote(c.Value))];
    Console.WriteLine(m.Success ? $"{fields.Length}: {string.Join(" ", fields.Select(f => $"[{f}]"))}" : $"not a row: {line}");
}
Console.WriteLine($"Split would find {"978-1400079988;\"War; and Peace\";Tolstoy;1869".Split(';').Length} fields in the second line");

static string Unquote(string field) => field.StartsWith('"') ? field[1..^1].Replace("\"\"", "\"") : field;
