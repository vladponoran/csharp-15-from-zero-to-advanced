// Exercise 44.3: names in four styles
using System.Text;
using System.Text.RegularExpressions;

Console.OutputEncoding = Encoding.UTF8;
foreach (string name in new[] { "dueDate", "DueDate", "due_date", "due-date", "XMLHttpReader", "isbn13", "Version2Beta", "ȘtefanCelMare", "__x__" })
{
    string[] words = Names.Words(name);
    Console.WriteLine($"{name,-14} {Names.Pascal(words),-14} {Names.Camel(words),-14} {Names.Snake(words),-16} {Names.Kebab(words)}");
}

static partial class Names
{
    // A group of capital letters that is not the beginning of a word, or a word with its digits
    [GeneratedRegex(@"\p{Lu}+(?!\p{Ll})[0-9]*|\p{Lu}?\p{Ll}+[0-9]*|[0-9]+")]
    private static partial Regex Word { get; }

    public static string[] Words(string name) => [.. Word.Matches(name).Select(m => m.Value.ToLowerInvariant())];

    public static string Pascal(string[] words) => string.Concat(words.Select(Capital));
    public static string Camel(string[] words) => string.Concat(words.Select((w, i) => i == 0 ? w : Capital(w)));
    public static string Snake(string[] words) => string.Join('_', words);
    public static string Kebab(string[] words) => string.Join('-', words);

    private static string Capital(string word) => char.ToUpperInvariant(word[0]) + word[1..];
}
