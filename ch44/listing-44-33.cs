// Listing 44.33: slow without any nested repetition
using System.Diagnostics;
using System.Text.RegularExpressions;

var comment = new Regex("<!--.*?-->", RegexOptions.Singleline);
var linear = new Regex("<!--.*?-->", RegexOptions.Singleline | RegexOptions.NonBacktracking);
string small = string.Concat(Enumerable.Repeat("<!--", 200));
for (int i = 0; i < 200; i++)                                      // warm up, so that the times can be compared
{
    _ = comment.IsMatch(small) | linear.IsMatch(small);
}

foreach (int n in new[] { 1_000, 2_000, 4_000, 8_000 })
{
    string text = string.Concat(Enumerable.Repeat("<!--", n));     // comments that begin and never end
    Console.WriteLine($"{n} beginnings: {Time(() => comment.IsMatch(text)),5:0} ms, NonBacktracking {Time(() => linear.IsMatch(text)),3:0} ms, IndexOf {Time(() => HasComment(text)),3:0} ms");
}

// Two searches: the first beginning, and an end after it
static bool HasComment(string text)
{
    int start = text.IndexOf("<!--", StringComparison.Ordinal);
    return start >= 0 && text.IndexOf("-->", start + 4, StringComparison.Ordinal) >= 0;
}

static double Time(Func<bool> question)
{
    long start = Stopwatch.GetTimestamp();
    question();
    return Stopwatch.GetElapsedTime(start).TotalMilliseconds;
}
