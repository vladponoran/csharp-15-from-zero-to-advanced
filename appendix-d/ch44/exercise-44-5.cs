// Exercise 44.5: repair work
using System.Diagnostics;
using System.Text.RegularExpressions;

Console.WriteLine($"numbers: {string.Join(" ", new[] { "42", "42 pages", "42\n", "\u0663", "" }.Select(Texts.IsNumber))}");
Console.WriteLine($"ISBNs: {string.Join(" ", new[] { "978-0441013593", "979-1032305690", "978 and more", "9780441013593" }.Select(Texts.IsIsbn))}");
Console.WriteLine($"files: {string.Join(" ", new[] { "report.txt", "reportXtxt", "old-report.txt" }.Select(Texts.IsReport))}");
Console.WriteLine($"quoted: {string.Join(" ", Texts.Quoted("""Read "Dune", then "Kim".""").Select(t => $"[{t}]"))}");
Console.WriteLine($"found: {Texts.Contains("What? (A Story)", "(a")} {Texts.Contains("C# in Depth", "c#")} {Texts.Contains("Dune", "D.ne")}");
Console.WriteLine($"zero: {Texts.AddZero("shelf 7")}, price: {Texts.Fill("It costs {price}.", "$& 5")}");
Console.WriteLine($"lines: {string.Join(" ", Texts.Lines("one\r\n\r\ntwo\n").Select(l => $"[{l}]"))}");
Console.WriteLine($"due: {Texts.DueDate("Dune, due 2027-04-16")?.ToString("yyyy-MM-dd") ?? "none"}, {Texts.DueDate("Dune, due 2027-04-31")?.ToString("yyyy-MM-dd") ?? "none"}, {Texts.DueDate("Dune")?.ToString("yyyy-MM-dd") ?? "none"}");
Console.WriteLine($"words: {Texts.CountWords(Enumerable.Repeat("one two  three", 1000))}");

long start = Stopwatch.GetTimestamp();
Console.WriteLine($"names: {Texts.IsName("Zoë Le Guin")} {Texts.IsName("a_b")} {Texts.IsName(new string('a', 5_000) + "!")}, at once: {Stopwatch.GetElapsedTime(start).TotalMilliseconds < 200}");

static partial class Texts
{
    [GeneratedRegex(@"^[0-9]+\z")]
    private static partial Regex Number { get; }

    [GeneratedRegex(@"^97[89]-[0-9]{10}\z")]
    private static partial Regex IsbnForm { get; }

    [GeneratedRegex("\"([^\"]+)\"")]
    private static partial Regex Quotation { get; }

    [GeneratedRegex("[0-9]+")]
    private static partial Regex Digits { get; }

    [GeneratedRegex(@"^\p{L}+(?:\s\p{L}+)*\z")]
    private static partial Regex Name { get; }

    [GeneratedRegex(@"\w+")]
    private static partial Regex Word { get; }

    [GeneratedRegex(@"\bdue ([0-9]{4}-[0-9]{2}-[0-9]{2})\b")]
    private static partial Regex Due { get; }

    public static bool IsNumber(string text) => Number.IsMatch(text);
    public static bool IsIsbn(string text) => IsbnForm.IsMatch(text);
    public static bool IsReport(string name) => name == "report.txt";
    public static IEnumerable<string> Quoted(string text) => Quotation.Matches(text).Select(m => m.Groups[1].Value);
    public static bool Contains(string text, string wanted) => text.Contains(wanted, StringComparison.OrdinalIgnoreCase);
    public static string AddZero(string text) => Digits.Replace(text, "${0}0");
    public static string Fill(string template, string price) => template.Replace("{price}", price);
    public static bool IsName(string text) => Name.IsMatch(text);
    public static string[] Lines(string text) => text.ReplaceLineEndings("\n").Split('\n');
    public static int CountWords(IEnumerable<string> lines) => lines.Sum(line => Word.Count(line));

    public static DateOnly? DueDate(string line) =>
        Due.Match(line) is { Success: true, Groups: var g }
            && DateOnly.TryParseExact(g[1].Value, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateOnly day)
            ? day : null;
}
