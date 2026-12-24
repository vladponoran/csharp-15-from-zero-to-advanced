// Challenge 44: a search language for the catalog
using System.Globalization;
using System.Text.RegularExpressions;

Book[] books =
[
    new("Dune", "Herbert", 1965, 412), new("Kim", "Kipling", 1901, 368), new("Emma", "Austen", 1815, 474), new("War and Peace", "Tolstoy", 1869, 1296),
    new("The Left Hand of Darkness", "Le Guin", 1969, 304), new("Children of Dune", "Herbert", 1976, 408),
];
foreach (string query in new[]
{
    "dune", "author:herbert -children", "\"left hand\" OR kim", "year>=1960 pages<410", "(author:austen or author:tolstoy) year<1850",
    "title:*of*", "-(year<1900 or year>1970)", "", "year>old", "(dune", "dune & kim", "colour:red", "dune or",
    new string('(', 100_000),
})
{
    string shown = query.Length <= 44 ? query : query[..41] + "...";
    try
    {
        Func<Book, bool> condition = new Query(query).Parse();
        Console.WriteLine($"{shown,-44} {string.Join(", ", books.Where(condition).Select(b => b.Title))}");
    }
    catch (FormatException e)
    {
        Console.WriteLine($"{shown,-44} ? {e.Message}");
    }
}

record Book(string Title, string Author, int Year, int Pages);

// query  = and { "or" and }        and = part { part }
// part   = [ "-" ] ( "(" query ")" | word | phrase | field ":" text | field sign number )
sealed partial class Query
{
    [GeneratedRegex("""
        \G \s* (?: (?<compare> (?<field> [a-z]+ ) \s* (?<sign> [<>]=? | [:=] ) \s* (?: "(?<value> [^"]* )" | (?<value> [^\s()"<>:=]+ ) ) )
                 | (?<or> or \b )
                 | (?<open> \( ) | (?<close> \) ) | (?<not> - )
                 | "(?<text> [^"]* )" | (?<text> [\w*?'] [\w*?'-]* ) )
        """, RegexOptions.IgnorePatternWhitespace | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Lexer { get; }

    private const int MaxLength = 500;                                 // limits the depth of the parentheses and the size of the patterns
    private readonly List<(Match Match, string Kind)> tokens = [];
    private int next;

    public Query(string text)
    {
        if (text.Length > MaxLength)
        {
            throw new FormatException($"a query has at most {MaxLength} characters, and this one has {text.Length}");
        }
        int end = 0;
        foreach (Match m in Lexer.Matches(text))
        {
            tokens.Add((m, new[] { "compare", "or", "open", "close", "not", "text" }.First(kind => m.Groups[kind].Success)));
            end = m.Index + m.Length;
        }
        if (text[end..].Trim() is { Length: > 0 } rest)
        {
            throw new FormatException($"cannot read '{rest}' at position {end}");
        }
    }

    public Func<Book, bool> Parse()
    {
        if (tokens.Count == 0)
        {
            return _ => true;
        }
        Func<Book, bool> all = Or();
        return next == tokens.Count ? all : throw new FormatException("a ) without a (");
    }

    private string? Kind => next < tokens.Count ? tokens[next].Kind : null;

    private Func<Book, bool> Or()
    {
        Func<Book, bool> left = And();
        while (Kind == "or")
        {
            next++;
            Func<Book, bool> first = left, second = And();
            left = b => first(b) || second(b);
        }
        return left;
    }

    private Func<Book, bool> And()
    {
        Func<Book, bool> left = Part();
        while (Kind is not (null or "or" or "close"))
        {
            Func<Book, bool> first = left, second = Part();
            left = b => first(b) && second(b);
        }
        return left;
    }

    private Func<Book, bool> Part()
    {
        if (Kind is null or "or" or "close")
        {
            throw new FormatException("something is missing" + (Kind is null ? " at the end" : $" before '{tokens[next].Match.Value.Trim()}'"));
        }
        var (match, kind) = tokens[next++];
        switch (kind)
        {
            case "not":
                Func<Book, bool> inner = Part();
                return b => !inner(b);
            case "open":
                Func<Book, bool> group = Or();
                if (Kind != "close")
                {
                    throw new FormatException("a ( without a )");
                }
                next++;
                return group;
            case "text":
                Regex wanted = Wildcard(match.Groups["text"].Value, whole: false);
                return b => wanted.IsMatch(b.Title) || wanted.IsMatch(b.Author);
            default:
                return Compare(match.Groups["field"].Value.ToLowerInvariant(), match.Groups["sign"].Value, match.Groups["value"].Value);
        }
    }

    private static Func<Book, bool> Compare(string field, string sign, string value)
    {
        if (field is "title" or "author" && sign is ":" or "=")
        {
            Regex wanted = Wildcard(value, whole: sign == "=" || value.AsEnumerable().Any(c => c is '*' or '?'));
            return b => wanted.IsMatch(field == "title" ? b.Title : b.Author);
        }
        if (field is not ("year" or "pages"))
        {
            throw new FormatException(field is "title" or "author" ? $"{field} is a text, and {sign} needs a number" : $"unknown field '{field}'");
        }
        if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int number))
        {
            throw new FormatException($"'{value}' is not a number");
        }
        Func<Book, int> read = field == "year" ? b => b.Year : b => b.Pages;
        return sign switch
        {
            "<" => b => read(b) < number,
            "<=" => b => read(b) <= number,
            ">" => b => read(b) > number,
            ">=" => b => read(b) >= number,
            _ => b => read(b) == number,
        };
    }

    // The text of a user is never a pattern: everything is escaped, and then * and ? get their meaning back
    private static Regex Wildcard(string text, bool whole)
    {
        string pattern = Regex.Escape(text).Replace(@"\*", ".*").Replace(@"\?", ".");
        return new Regex(whole ? $@"^{pattern}\z" : pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
    }
}
