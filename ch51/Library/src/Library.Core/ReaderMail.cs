using System.Collections.Immutable;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Library;

// What a letter from a reader seems to ask for. A person looks at it before anything happens.
public sealed record ReaderRequest(int? MemberId, ImmutableArray<string> Isbns, ImmutableArray<string> Titles);

public static partial class ReaderMail
{
    // "Member no. 2", "member number 2", "Member #2"
    [GeneratedRegex(@"\bmember\s*(?:(?:no\.?|number|\#)\s*)?(?<id>[0-9]{1,6})\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Signature { get; }

    // A title between quotation marks of any kind, on one line: "Emma", “Emma”, „Emma”, «Emma»
    [GeneratedRegex("""["“„«](?<title>[^"“”„«»\r\n]{1,100})["”“»]""")]
    private static partial Regex Quoted { get; }

    // The lines that repeat an older letter begin with >. The same as "^>.*$" with AnyNewLine, but .NET 10 understands it, too:
    // nothing in front of the > except perhaps a line break, and everything up to the next one.
    [GeneratedRegex(@"(?<![^\n\v\f\r\u0085\u2028\u2029])>[^\n\v\f\r\u0085\u2028\u2029]*")]
    private static partial Regex OlderLine { get; }

    public static ReaderRequest Read(string letter)
    {
        string text = OlderLine.Replace(letter, "");
        Match member = Signature.Match(text);
        return new(
            member.Success ? int.Parse(member.Groups["id"].Value, CultureInfo.InvariantCulture) : null,
            [.. Isbn.FindAll(text).Distinct()],
            [.. Quoted.Matches(text).Select(m => m.Groups["title"].Value.Trim()).Distinct(StringComparer.OrdinalIgnoreCase)]);
    }
}
