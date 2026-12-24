using System.Collections.Immutable;
using System.Text.RegularExpressions;

namespace Library;

// The fields of a line, separated by semicolons. A field in quotation marks may contain semicolons, and "" for a quotation mark.
public static partial class Fields
{
    [GeneratedRegex("""
        ^ (?<field> "(?: [^"] | "" )*" | [^";]* )
          (?: ; (?<field> "(?: [^"] | "" )*" | [^";]* ) )* \z
        """, RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex Row { get; }

    public static Result<ImmutableArray<string>> Split(string line)
    {
        Match m = Row.Match(line);
        return m.Success
            ? m.Groups["field"].Captures.Select(c => Unquote(c.Value)).ToImmutableArray()
            : new Problem("the quotation marks do not fit together");
    }

    private static string Unquote(string field) => field.StartsWith('"') ? field[1..^1].Replace("\"\"", "\"") : field;
}
