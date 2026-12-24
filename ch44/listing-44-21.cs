// Listing 44.21: empty matches, start positions, and matches without gaps
using System.Text.RegularExpressions;

Console.WriteLine($"a* in baac: {string.Join(" ", Regex.Matches("baac", "a*").Select(m => $"{m.Index}:'{m.Value}'"))}");
Console.WriteLine($"replaced: {Regex.Replace("baac", "a*", "-")}, with a+: {Regex.Replace("baac", "a+", "-")}");

// Searching from a position on
string text = "lend Dune";
Console.WriteLine($"^ from 5: {new Regex(@"^\w+").IsMatch(text, 5)}, \\G from 5: {new Regex(@"\G\w+").Match(text, 5).Value}");

// The words of a search line. \G demands that each match begins where the last one ended
var token = new Regex("""
    \G \s* (?: (?<field> \w+ ) : | (?<phrase> "[^"]*" ) | (?<word> \w+ ) | (?<sign> [<>]=? ) )
    """, RegexOptions.IgnorePatternWhitespace);
foreach (string query in new[] { """author:herbert "left hand" year:>= 1960""", "author:herbert & year" })
{
    int end = 0;
    foreach (Match m in token.Matches(query))
    {
        Group kind = m.Groups.Values.Skip(1).First(g => g.Success);
        Console.Write($"{kind.Name} {kind.Value} | ");
        end = m.Index + m.Length;
    }
    Console.WriteLine(end == query.TrimEnd().Length ? "complete" : $"cannot read from position {end}: {query[end..]}");
}
