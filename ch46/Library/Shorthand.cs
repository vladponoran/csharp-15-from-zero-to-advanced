using System.Text.RegularExpressions;

namespace Library;

// What people type at the desk becomes a command in its strict form:
//     Lend "dune" to Ana    ->    lend 978-0441013593 to 1
public sealed partial class Shorthand(IEnumerable<Book> books, IEnumerable<Member> members)
{
    [GeneratedRegex("""
        ^ \s*
          (?<verb> lend | return | waiting ) \s+
          (?: " (?<title> [^"]+ ) "                       # a title in quotation marks,
            | (?<isbn> [0-9] [0-9 -]* [0-9] )             # or a number, with hyphens and spaces,
            | (?<title> [^\s"]+ ) )                       # or a title of one word
          (?: \s+ to \s+
            (?: \#? (?<id> [0-9]+ )                       # 2 or #2
              | (?<name> [\p{L}\p{M}'-]+ (?: [ ] [\p{L}\p{M}'-]+ )* ) ) )?    # or a name, with single spaces
        \s* \z
        """, RegexOptions.IgnorePatternWhitespace | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Form { get; }

    // A line that has another form is returned as it is. The parser of the commands will know what to say about it.
    public Result<string> Expand(string line)
    {
        if (Form.Match(line) is not { Success: true, Groups: var g })
        {
            return line;
        }
        Result<string> isbn = g["isbn"].Success ? Isbn.Parse(g["isbn"].Value) : IsbnOf(g["title"].Value);
        if (isbn is Problem unknownBook)
        {
            return unknownBook;
        }
        string command = $"{g["verb"].Value.ToLowerInvariant()} {isbn.Value}";
        if (g["id"].Success)
        {
            return $"{command} to {g["id"].Value}";
        }
        if (!g["name"].Success)
        {
            return command;
        }
        string name = g["name"].Value;
        return members.Where(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).ToArray() switch
        {
            [var member] => $"{command} to {member.Id}",
            [] => new Problem($"nobody is called {name}"),
            var several => new Problem($"{several.Length} members are called {name}: {string.Join(", ", several.Select(m => m.ToString()))}"),
        };
    }

    private Result<string> IsbnOf(string title) =>
        books.Where(b => b.Title.Equals(title.Trim(), StringComparison.OrdinalIgnoreCase)).ToArray() switch
        {
            [var book] => book.Isbn,
            [] => new Problem($"no book has the title '{title}'"),
            var several => new Problem($"several books have this title: {string.Join(", ", several.Select(b => $"{b.Isbn} by {b.Author}"))}"),
        };
}
