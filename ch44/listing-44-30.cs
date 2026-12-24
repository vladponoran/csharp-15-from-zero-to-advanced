// Listing 44.30: a dangerous pattern, and a limit
using System.Diagnostics;
using System.Text.RegularExpressions;

const string Pattern = @"^(\w+\s?)*$";                             // words with single spaces between them
var words = new Regex(Pattern, RegexOptions.None, TimeSpan.FromSeconds(1));

string good = string.Concat(Enumerable.Repeat("word ", 20_000));
Console.WriteLine($"{good.Length} good characters: {words.IsMatch(good)}, in less than 50 ms: {Milliseconds(() => words.IsMatch(good)) < 50}");

foreach (int n in new[] { 16, 18, 20, 22, 40 })
{
    string bad = new string('a', n) + "!";
    try
    {
        bool answer = true;
        double time = Milliseconds(() => answer = words.IsMatch(bad));
        Console.WriteLine($"{n} letters and an exclamation mark: {answer} after {time:0} ms");
    }
    catch (RegexMatchTimeoutException e)
    {
        Console.WriteLine($"{n} letters and an exclamation mark: {e.GetType().Name} after {e.MatchTimeout.TotalSeconds} s, pattern {e.Pattern}, {e.Input.Length} characters");
    }
}

// The limit for all patterns that do not have one of their own
Console.WriteLine($"without a limit: {new Regex("a").MatchTimeout == Regex.InfiniteMatchTimeout}");

static double Milliseconds(Action action)
{
    long start = Stopwatch.GetTimestamp();
    action();
    return Stopwatch.GetElapsedTime(start).TotalMilliseconds;
}
