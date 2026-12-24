// Listing 44.28: four ways to run the same pattern
#:property PublishAot=false
#:property Optimize=true
using System.Diagnostics;
using System.Text.RegularExpressions;

string text = string.Concat(Enumerable.Range(0, 20_000).Select(i => $"2027-03-26T15:{i % 60:00}:00Z lend 978-0441013593 to {i}\n"));
_ = new Regex("warm(ing)? up", RegexOptions.Compiled).IsMatch("up");                    // the first Regex loads the library

var ways = new (string Name, Func<Regex> Create)[]
{
    ("interpreted", () => new Regex(Patterns.Line)),
    ("Compiled", () => new Regex(Patterns.Line, RegexOptions.Compiled)),
    ("generated", () => Patterns.Generated),
    ("NonBacktracking", () => new Regex(Patterns.Line, RegexOptions.NonBacktracking)),
};
foreach (var (name, create) in ways)
{
    long start = Stopwatch.GetTimestamp();
    Regex regex = create();
    _ = regex.IsMatch("2027-03-26T15:00:00Z lend 978-0441013593 to 1");
    double first = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

    double best = double.MaxValue;
    int count = 0;
    for (int round = 0; round < 60; round++)                       // the best of many rounds: the runtime improves its code meanwhile
    {
        start = Stopwatch.GetTimestamp();
        count = regex.Count(text);
        best = Math.Min(best, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
    }
    Console.WriteLine($"{name,-16} first use {first,5:0.0} ms, then {best,5:0.0} ms for {count} lines");
}

static partial class Patterns
{
    public const string Line = @"(?<at>\d{4}-\d\d-\d\dT\d\d:\d\d:\d\dZ) (?<verb>lend|return) (?<isbn>97[89]-\d{10})(?: to (?<id>\d+))?";

    [GeneratedRegex(Line)]
    public static partial Regex Generated { get; }
}
