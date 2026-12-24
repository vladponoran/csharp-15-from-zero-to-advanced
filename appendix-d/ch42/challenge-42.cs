// Challenge 42: a JSON parser of our own, compared with that of .NET
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

Console.WriteLine(JsonParser.Parse("""{ "title": "Dune \u0026 \"more\"", "years": [1965, -1.5e3], "open": true, "note": null }"""));
foreach (string wrong in new[] { "[1, 2,]", "{\"a\" 1}", "[01]", "\"tab\there\"", "[1] 2", "tru", "", new string('[', 100_000) })
{
    try
    {
        JsonParser.Parse(wrong);
        Console.WriteLine($"accepted: {wrong}");
    }
    catch (FormatException e)
    {
        Console.WriteLine($"{(wrong.Length > 20 ? $"{wrong.Length} characters" : wrong == "" ? "(nothing)" : wrong.Replace("\t", "<tab>")),-18} {e.Message}");
    }
}

// Random documents, most of them damaged in one place: both parsers have to agree
var random = new Random(42);
int accepted = 0, refused = 0, different = 0;
for (int i = 0; i < 50_000; i++)
{
    string text = Create(random, 4);
    if (i % 4 > 0)
    {
        int position = random.Next(text.Length);
        const string Characters = "{}[]\",:0123456789-+.eE\\ntfu \n\t/x";
        text = random.Next(3) switch
        {
            0 => text.Remove(position, 1),
            1 => text.Insert(position, Characters[random.Next(Characters.Length)].ToString()),
            _ => text[..position] + Characters[random.Next(Characters.Length)] + text[(position + 1)..],
        };
    }
    string? ours = Try(() => JsonParser.Parse(text).ToString()), theirs = Try(() => Normal(JsonDocument.Parse(text).RootElement));
    accepted += ours is null ? 0 : 1;
    refused += ours is null ? 1 : 0;
    different += ours == theirs ? 0 : 1;
}
Console.WriteLine($"accepted {accepted}, refused {refused}, different {different}");

static string? Try(Func<string> action)
{
    try
    {
        return action();
    }
    catch (Exception e) when (e is FormatException or JsonException)
    {
        return null;
    }
}

static string Create(Random random, int depth) => random.Next(depth > 0 ? 7 : 5) switch
{
    0 => "null",
    1 => random.Next(2) == 0 ? "true" : "false",
    2 => random.Next(-1000, 1000).ToString(CultureInfo.InvariantCulture),
    3 => (random.NextDouble() * 1000).ToString("0.0##E+0", CultureInfo.InvariantCulture),
    4 => random.Next(3) switch { 0 => "\"\"", 1 => "\"a\\n\\u00e9\\\\\"", _ => "\"Dune ș\"" },
    5 => $"[{string.Join(", ", Enumerable.Range(0, random.Next(4)).Select(_ => Create(random, depth - 1)))}]",
    _ => $"{{{string.Join(",", Enumerable.Range(0, random.Next(4)).Select(n => $" \"k{n}\" : {Create(random, depth - 1)}"))}}}",
};

// The document of .NET in the notation of our own ToString
static string Normal(JsonElement e) => e.ValueKind switch
{
    JsonValueKind.Object => $"{{{string.Join(",", e.EnumerateObject().Select(p => $"{Json.Quote(p.Name)}:{Normal(p.Value)}"))}}}",
    JsonValueKind.Array => $"[{string.Join(",", e.EnumerateArray().Select(Normal))}]",
    JsonValueKind.String => Json.Quote(e.GetString()!),
    _ => e.GetRawText(),
};

closed record Json
{
    public sealed override string ToString() => this switch
    {
        JsonNull => "null",
        JsonBool(var value) => value ? "true" : "false",
        JsonNumber(var text) => text,
        JsonText(var value) => Quote(value),
        JsonList(var items) => $"[{string.Join(",", items)}]",
        JsonMap(var members) => $"{{{string.Join(",", members.Select(m => $"{Quote(m.Name)}:{m.Value}"))}}}",
    };

    public static string Quote(string text) => $"\"{JavaScriptEncoder.UnsafeRelaxedJsonEscaping.Encode(text)}\"";
}
sealed record JsonNull : Json;
sealed record JsonBool(bool Value) : Json;
sealed record JsonNumber(string Text) : Json;                      // the text: whether it is an int or a decimal is decided later
sealed record JsonText(string Value) : Json;
sealed record JsonList(IReadOnlyList<Json> Items) : Json;
sealed record JsonMap(IReadOnlyList<(string Name, Json Value)> Members) : Json;

// One method for each rule of the grammar. Every method begins at the first character of its part and ends after the last one.
sealed class JsonParser
{
    private const int MaxDepth = 64;
    private readonly string text;
    private int position;

    private JsonParser(string text) => this.text = text;

    public static Json Parse(string text)
    {
        var parser = new JsonParser(text);
        Json value = parser.Value(0);
        parser.SkipSpace();
        return parser.position == text.Length ? value : throw parser.Error("expected the end");
    }

    private char Current => position < text.Length ? text[position] : '\0';

    private Json Value(int depth)
    {
        SkipSpace();
        switch (Current)
        {
            case '{':
                return Map(depth + 1);
            case '[':
                return List(depth + 1);
            case '"':
                return new JsonText(Text());
            case '-' or (>= '0' and <= '9'):
                return new JsonNumber(Number());
            case 't':
                return Word("true", new JsonBool(true));
            case 'f':
                return Word("false", new JsonBool(false));
            case 'n':
                return Word("null", new JsonNull());
            default:
                throw Error("expected a value");
        }
    }

    private JsonMap Map(int depth)
    {
        var members = new List<(string, Json)>();
        Between('{', '}', depth, () =>
        {
            if (Current != '"')
            {
                throw Error("expected a name in quotes");
            }
            string name = Text();
            SkipSpace();
            Expect(':');
            members.Add((name, Value(depth)));
        });
        return new(members);
    }

    private JsonList List(int depth)
    {
        var items = new List<Json>();
        Between('[', ']', depth, () => items.Add(Value(depth)));
        return new(items);
    }

    // Parts between two brackets, separated by commas. No comma before the closing bracket.
    private void Between(char open, char close, int depth, Action part)
    {
        if (depth > MaxDepth)
        {
            throw Error($"more than {MaxDepth} levels");           // otherwise a long row of brackets would end in a stack overflow
        }
        Expect(open);
        SkipSpace();
        if (Current == close)
        {
            position++;
            return;
        }
        while (true)
        {
            SkipSpace();
            part();
            SkipSpace();
            if (Current != ',')
            {
                Expect(close);
                return;
            }
            position++;
        }
    }

    private string Text()
    {
        Expect('"');
        var builder = new StringBuilder();
        while (Current != '"')
        {
            if (position == text.Length || Current < ' ')
            {
                throw Error(position == text.Length ? "the text has no end" : "a control character has to be escaped");
            }
            char c = text[position++];
            builder.Append(c == '\\' ? Escape() : c);
        }
        position++;
        return builder.ToString();
    }

    private char Escape()
    {
        char c = Current;
        position++;
        switch (c)
        {
            case '"' or '\\' or '/': return c;
            case 'b': return '\b';
            case 'f': return '\f';
            case 'n': return '\n';
            case 'r': return '\r';
            case 't': return '\t';
            case 'u' when position + 4 <= text.Length && text[position..(position + 4)].All(char.IsAsciiHexDigit):
                position += 4;
                return (char)int.Parse(text[(position - 4)..position], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
            default:
                position--;
                throw Error("an unknown escape sequence");
        }
    }

    // -?(0|[1-9][0-9]*)(.[0-9]+)?([eE][+-]?[0-9]+)?
    private string Number()
    {
        int start = position;
        if (Current == '-')
        {
            position++;
        }
        if (Current == '0')
        {
            position++;
            if (char.IsAsciiDigit(Current))
            {
                throw Error("a number may not begin with 0");
            }
        }
        else
        {
            Digits();
        }
        if (Current == '.')
        {
            position++;
            Digits();
        }
        if (Current is 'e' or 'E')
        {
            position++;
            if (Current is '+' or '-')
            {
                position++;
            }
            Digits();
        }
        return text[start..position];
    }

    private void Digits()
    {
        if (!char.IsAsciiDigit(Current))
        {
            throw Error("expected a digit");
        }
        while (char.IsAsciiDigit(Current))
        {
            position++;
        }
    }

    private Json Word(string word, Json value)
    {
        if (string.CompareOrdinal(text, position, word, 0, word.Length) != 0)
        {
            throw Error($"expected {word}");
        }
        position += word.Length;
        return value;
    }

    private void Expect(char c)
    {
        if (Current != c)
        {
            throw Error($"expected {c}");
        }
        position++;
    }

    private void SkipSpace()
    {
        while (Current is ' ' or '\t' or '\r' or '\n')
        {
            position++;
        }
    }

    private FormatException Error(string message)
    {
        string before = text[..Math.Min(position, text.Length)];
        return new($"line {before.Count(c => c == '\n') + 1}, column {before.Length - before.LastIndexOf('\n')}: {message}");
    }
}
