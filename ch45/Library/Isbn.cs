using System.Text.RegularExpressions;

namespace Library;

// The number of a book in the one form that the library uses as a key: 978-0441013593.
public static partial class Isbn
{
    // The form only: 978 or 979 and ten more digits, with at most one hyphen or space before each of them.
    [GeneratedRegex("(?<![0-9])97[89](?:[- ]?[0-9]){10}(?![0-9])")]
    private static partial Regex Candidate { get; }

    public static Result<string> Parse(string text)
    {
        string trimmed = text.Trim();
        Match m = Candidate.Match(trimmed);
        if (m.Length != trimmed.Length || !m.Success)
        {
            return new Problem($"'{trimmed}' does not have the form of an ISBN");
        }
        return Key(m) is string key ? key : new Problem($"{trimmed} is not an ISBN: the check digit is wrong");
    }

    // All the numbers in a longer text whose check digit is right.
    public static IEnumerable<string> FindAll(string text) => Candidate.Matches(text).Select(Key).OfType<string>();

    private static string? Key(Match candidate)
    {
        string digits = string.Concat(candidate.Value.Where(char.IsAsciiDigit));
        int sum = digits.Select((c, i) => (c - '0') * (i % 2 == 0 ? 1 : 3)).Sum();
        return sum % 10 == 0 ? $"{digits[..3]}-{digits[3..]}" : null;
    }
}
