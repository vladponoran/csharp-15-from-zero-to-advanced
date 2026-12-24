// Listing 44.35: when the pattern comes from somebody else
using System.Text.RegularExpressions;

string[] titles = ["Dune", "Dune Messiah", "What? (A Story)", "Kim", "C# in Depth", "100% Wool"];

// A search box: * is any text, ? one character, everything else is meant as it is
foreach (string wish in new[] { "dune", "dune*", "?im", "*(a*", "*c#*", "*", new string('a', 3000) })
{
    Console.WriteLine(wish.Length > 200 ? $"{wish[..3]}... too long" : $"{wish,-6} {string.Join(", ", Matching(titles, Wildcard(wish)))}");
}

// A real pattern from a user: it can be wrong, and it can be slow
foreach (string pattern in new[] { @"^d\w+$", "(dune", @"^(\w+\s?)*$", @"(\w)\1" })
{
    Console.WriteLine($"{pattern,-12} {Try(titles.Append(new string('a', 60) + "!"), pattern)}");
}

static IEnumerable<string> Matching(IEnumerable<string> titles, Regex regex) => titles.Where(t => regex.IsMatch(t));

static Regex Wildcard(string wish)
{
    string pattern = Regex.Escape(wish).Replace(@"\*", ".*").Replace(@"\?", ".");
    return new Regex($@"^{pattern}\z", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline | RegexOptions.NonBacktracking);
}

static string Try(IEnumerable<string> titles, string pattern)
{
    try
    {
        var regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100));
        return string.Join(", ", Matching(titles, regex));
    }
    catch (RegexParseException e)
    {
        return $"not a pattern, look at position {e.Offset}: {e.Error}";
    }
    catch (RegexMatchTimeoutException)
    {
        return "too slow";
    }
}
