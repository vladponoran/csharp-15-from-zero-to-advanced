// Listing 44.25: patterns that are compiled together with the program
using System.Text.RegularExpressions;

string line = "Ana borrowed 978-0441013593 on 2027-03-26";
Console.WriteLine($"{Patterns.Isbn.Match(line).Value}, {Patterns.Date().Match(line).Groups["year"].Value}, {Patterns.Verb.IsMatch(line)}");
Console.WriteLine($"always the same object: {ReferenceEquals(Patterns.Isbn, Patterns.Isbn)} {ReferenceEquals(Patterns.Date(), Patterns.Date())}");
Console.WriteLine($"a Regex: {Patterns.Isbn is Regex}, of the class Regex itself: {Patterns.Isbn.GetType() == typeof(Regex)}");
Console.WriteLine($"pattern {Patterns.Verb}, options {Patterns.Verb.Options}, limit {Patterns.Verb.MatchTimeout.TotalMilliseconds} ms");

static partial class Patterns
{
    [GeneratedRegex(@"\b97[89]-?[0-9]{10}\b")]
    public static partial Regex Isbn { get; }                      // a partial property, since .NET 9 and C# 13

    [GeneratedRegex(@"\b(?<year>\d{4})-(?<month>\d\d)-(?<day>\d\d)\b")]
    public static partial Regex Date();                            // a partial method, the older form

    [GeneratedRegex("borrowed|returned", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 500)]
    public static partial Regex Verb { get; }
}
