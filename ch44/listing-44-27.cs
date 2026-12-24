// Listing 44.27: what the generator refuses (build only)
using System.Text.RegularExpressions;

Console.WriteLine(Patterns.Same.IsMatch("aA"));

static partial class Patterns
{
    [GeneratedRegex("(Dune|Kim")]
    public static partial Regex Open { get; }

    [GeneratedRegex("Dune")]
    public static partial string Title { get; }

    [GeneratedRegex("Dune")]
    public static Regex Whole { get; }

    [GeneratedRegex(@"(\w)\1", RegexOptions.IgnoreCase)]           // allowed, but without generated code
    public static partial Regex Same { get; }
}
