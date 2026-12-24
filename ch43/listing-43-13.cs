// Listing 43.13: a length of time as text
using System.Globalization;

CultureInfo invariant = CultureInfo.InvariantCulture, german = CultureInfo.GetCultureInfo("de-DE");
TimeSpan[] spans = [new(0, 5, 7), new(1, 2, 30, 15, 250), new(-3, -30, 0)];
Console.WriteLine($"{"format",-22}{string.Join("", spans.Select((_, i) => $"{$"span {i + 1}",-24}"))}");
foreach (string format in new[] { "c", "g", "G", "hh\\:mm\\:ss", "%h", "d'd 'h'h 'm'm'" })
{
    Console.WriteLine($"{format,-22}{string.Join("", spans.Select(s => $"{s.ToString(format, invariant),-24}"))}");
}
Console.WriteLine($"{"g, de-DE",-22}{string.Join("", spans.Select(s => $"{s.ToString("g", german),-24}"))}");

try
{
    Console.WriteLine(spans[0].ToString("hh:mm", invariant));      // the colon needs a backslash here
}
catch (FormatException e)
{
    Console.WriteLine($"hh:mm: {e.GetType().Name}");
}

Console.WriteLine(string.Join(", ", spans.Select(Clock)));
Console.WriteLine(string.Join(", ", new[] { 45, 3_600, 7_260, 190_000 }.Select(s => InWords(TimeSpan.FromSeconds(s)))));

// Hours that do not stop at 24, and a sign that is not lost
static string Clock(TimeSpan span) =>
    $"{(span < TimeSpan.Zero ? "-" : "")}{(long)span.Duration().TotalHours}:{span.Duration():mm\\:ss}";

static string InWords(TimeSpan span) => span switch
{
    { TotalMinutes: < 1 } => "less than a minute",
    { TotalHours: < 1 } => $"{span.Minutes} min",
    { TotalDays: < 1 } => $"{span.Hours} h {span.Minutes} min",
    _ => $"{span.Days} d {span.Hours} h",
};
