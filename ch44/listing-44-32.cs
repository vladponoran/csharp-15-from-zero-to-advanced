// Listing 44.32: what NonBacktracking cannot do
using System.Text.RegularExpressions;

foreach (string pattern in new[] { @"\b(?<a>\w+) (?<b>\w+?)\b", @"(\w)\1", "a(?=b)", "(?<!a)b", "(?>a+)b", @"\Ga", @"(?:\w{1,200}\s){1,200}" })
{
    try
    {
        _ = new Regex(pattern, RegexOptions.NonBacktracking);
        Console.WriteLine($"{pattern}: fine");
    }
    catch (NotSupportedException e)
    {
        Console.WriteLine($"{pattern}: {e.Message}");
    }
}

// The matches are the same, but a repeated group remembers only its last capture
const string Numbers = @"(?:(\d+),?)+";
foreach (RegexOptions options in new[] { RegexOptions.None, RegexOptions.NonBacktracking })
{
    Match m = Regex.Match("10,20,30", Numbers, options);
    Console.WriteLine($"{options}: {m.Value}, captures {string.Join(" ", m.Groups[1].Captures.Select(c => c.Value))}");
}
