// Listing 44.11: options
using System.Globalization;
using System.Text.RegularExpressions;

Console.WriteLine($"IgnoreCase: {Regex.IsMatch("DUNE", "dune", RegexOptions.IgnoreCase)}, only for a part: {Regex.IsMatch("DUNE part ii", "(?i:dune) part")}");

// Whose capital letters? In Turkish, the capital letter of i is İ
CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
Console.WriteLine($"in Turkey: {Regex.IsMatch("FILE", "file", RegexOptions.IgnoreCase)}, with CultureInvariant: {Regex.IsMatch("FILE", "file", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)}");
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// A pattern with space for explanations
var isbn = new Regex("""
    \b (?<prefix> 97[89] )      # the three digits of all books
    [-\ ]?                      # a hyphen or a space, or nothing
    (?<number> \d{9} )          # country, publisher and title
    (?<check> \d ) \b           # the check digit
    """, RegexOptions.IgnorePatternWhitespace);
Match m = isbn.Match("Dune, 978 0441013593, 412 pages");
Console.WriteLine($"{m.Value}: {m.Groups["prefix"].Value}, {m.Groups["number"].Value}, check digit {m.Groups["check"].Value}");

// Parentheses that only group
Console.WriteLine($"groups: {Names(RegexOptions.None)}; with ExplicitCapture: {Names(RegexOptions.ExplicitCapture)}");

// From right to left: the last number first
Console.WriteLine($"last number: {Regex.Match("page 3 of 12", @"\d+", RegexOptions.RightToLeft).Value}");

static string Names(RegexOptions options) => string.Join(" ", new Regex(@"(\d+)-(?<month>\d+)-(\d+)", options).GetGroupNames());
