// Exercise 44.4: from Markdown to HTML
using System.Text.RegularExpressions;

string text = """
    # New **books** & more
    We have *Dune* and **War and Peace**. See [the list](https://example.com/list?a=1&b=2).
    Write `a * b * c` for a product, and 5 * 3 * 2 is 30.
    ## Hours
    Is 9 < 18? **Yes, *always*.** [Click](javascript:alert) here.
    """;
Console.WriteLine(Markdown.ToHtml(text));

static partial class Markdown
{
    [GeneratedRegex(@"^(?<level>\#{1,6})[ ]+(?<text>.*)\z")]
    private static partial Regex Heading { get; }

    // The order matters: code first, since nothing inside it has a meaning, and ** before *
    [GeneratedRegex("""
          ` (?<code> [^`]+ ) `
        | \[ (?<label> [^\]]+ ) \] \( (?<url> https?://[^\s)]+ ) \)
        | \*\* (?=\S) (?<bold> .+? ) (?<=\S) \*\* (?!\*)
        | \* (?=[^\s*]) (?<italic> [^*]+ ) (?<=\S) \*
        | (?<special> [&<>"] )
        """, RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex Inline { get; }

    public static string ToHtml(string text) => string.Join("\n", text.ReplaceLineEndings("\n").Split('\n').Select(line =>
        Heading.Match(line) is { Success: true, Groups: var g }
            ? $"<h{g["level"].Length}>{Line(g["text"].Value)}</h{g["level"].Length}>"
            : $"<p>{Line(line)}</p>"));

    private static string Line(string text) => Inline.Replace(text, m =>
        m.Groups["code"] is { Success: true } code ? $"<code>{Escape(code.Value)}</code>"
        : m.Groups["url"] is { Success: true } url ? $"""<a href="{Escape(url.Value)}">{Line(m.Groups["label"].Value)}</a>"""
        : m.Groups["bold"] is { Success: true } bold ? $"<b>{Line(bold.Value)}</b>"                   // there may be more inside
        : m.Groups["italic"] is { Success: true } italic ? $"<i>{Line(italic.Value)}</i>"
        : Escape(m.Value));

    private static string Escape(string text) => text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
}
