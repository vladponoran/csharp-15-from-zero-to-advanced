// Listing 44.31: four ways out
using System.Diagnostics;
using System.Text.RegularExpressions;

TimeSpan limit = TimeSpan.FromMilliseconds(300);
var ways = new (string Name, Regex Regex)[]
{
    ("dangerous", new Regex(@"^(\w+\s?)*$", RegexOptions.None, limit)),
    ("written differently", new Regex(@"^(?:\w+(?:\s\w+)*\s?)?$", RegexOptions.None, limit)),
    ("atomic group", new Regex(@"^(?>\w+\s?)*$", RegexOptions.None, limit)),
    ("NonBacktracking", new Regex(@"^(\w+\s?)*$", RegexOptions.NonBacktracking, limit)),
};
string[] inputs = ["", "one", "one two ", "one  two", " one", "one, two"];
string bad = new string('a', 50_000) + "!";

foreach (var (name, regex) in ways)
{
    _ = regex.IsMatch("warm up");
    long start = Stopwatch.GetTimestamp();
    string answer;
    try
    {
        answer = $"{regex.IsMatch(bad)}, less than 50 ms: {Stopwatch.GetElapsedTime(start).TotalMilliseconds < 50}";
    }
    catch (RegexMatchTimeoutException)
    {
        answer = "gave up";
    }
    Console.WriteLine($"{name,-20} {string.Join(" ", inputs.Select(i => regex.IsMatch(i) ? "yes" : "no")),-24} {bad.Length} characters: {answer}");
}

// An atomic group never gives anything back, not even what the rest of the pattern needs
Console.WriteLine($@"\d+0 in 100: {Regex.IsMatch("100", @"^\d+0$")}, (?>\d+)0 in 100: {Regex.IsMatch("100", @"^(?>\d+)0$")}");
