// Challenge 17: A tiny document renderer over a closed hierarchy of blocks
string[] source =
[
    "# Closed hierarchies",
    "",
    "C# 15 adds the modifier closed.",
    "The compiler knows every subclass.",
    "",
    "## Benefits",
    "### In short",
    "- exhaustive switch expressions",
    "- no discard arm",
    "- warnings when a class is added",
    "",
    "```",
    "closed class Shape { }",
    "class Circle : Shape { }",
    "```",
    "Use it for data like <tokens> & commands.",
];

Block[] document = DocumentParser.Parse(source);

Console.WriteLine("=== Plain text ===");
foreach (Block block in document)
{
    Console.WriteLine(Renderer.ToPlainText(block));
    Console.WriteLine();
}

Console.WriteLine("=== HTML ===");
int words = 0;
foreach (Block block in document)
{
    Console.WriteLine(Renderer.ToHtml(block));
    words += block.WordCount;
}
Console.WriteLine();
Console.WriteLine($"{document.Length} blocks, {words} words (code counted in lines)");

Console.WriteLine();
string[][] broken = [["#### Too deep"], ["```", "int x = 1;"]];
foreach (string[] lines in broken)
{
    try
    {
        DocumentParser.Parse(lines);
    }
    catch (FormatException e)
    {
        Console.WriteLine($"Error: {e.Message}");
    }
}

closed class Block
{
    public abstract int WordCount { get; }

    protected static int CountWords(string text) =>
        text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
}

sealed class Heading : Block
{
    public Heading(int level, string text)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(level, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(level, 3);
        Level = level;
        Text = text;
    }

    public int Level { get; }
    public string Text { get; }

    public override int WordCount => CountWords(Text);
}

sealed class Paragraph(string text) : Block
{
    public string Text { get; } = text;

    public override int WordCount => CountWords(Text);
}

sealed class BulletList(string[] items) : Block
{
    public string[] Items { get; } = items;

    public override int WordCount
    {
        get
        {
            int count = 0;
            foreach (string item in Items)
            {
                count += CountWords(item);
            }
            return count;
        }
    }
}

sealed class CodeBlock(string[] lines) : Block
{
    public string[] Lines { get; } = lines;

    public override int WordCount => Lines.Length;
}

static class DocumentParser
{
    public static Block[] Parse(string[] lines)
    {
        Block[] blocks = new Block[lines.Length];
        int count = 0;
        int i = 0;
        while (i < lines.Length)
        {
            string line = lines[i];
            if (line.Trim().Length == 0)
            {
                i++;
            }
            else if (line.StartsWith('#'))
            {
                blocks[count++] = ParseHeading(line, i + 1);
                i++;
            }
            else if (line.StartsWith("- "))
            {
                int start = i;
                while (i < lines.Length && lines[i].StartsWith("- "))
                {
                    i++;
                }
                string[] items = new string[i - start];
                for (int k = 0; k < items.Length; k++)
                {
                    items[k] = lines[start + k][2..];
                }
                blocks[count++] = new BulletList(items);
            }
            else if (line.Trim() == "```")
            {
                int start = ++i;
                while (i < lines.Length && lines[i].Trim() != "```")
                {
                    i++;
                }
                if (i == lines.Length)
                {
                    throw new FormatException($"The code block that starts on line {start} is not closed.");
                }
                blocks[count++] = new CodeBlock(lines[start..i]);
                i++;                                    // skip the closing line
            }
            else
            {
                string text = line.Trim();
                i++;
                while (i < lines.Length && IsParagraphLine(lines[i]))
                {
                    text += " " + lines[i].Trim();
                    i++;
                }
                blocks[count++] = new Paragraph(text);
            }
        }
        Array.Resize(ref blocks, count);
        return blocks;
    }

    private static bool IsParagraphLine(string line) =>
        line.Trim().Length > 0 && !line.StartsWith('#') && !line.StartsWith("- ") && line.Trim() != "```";

    private static Heading ParseHeading(string line, int number)
    {
        int level = 0;
        while (level < line.Length && line[level] == '#')
        {
            level++;
        }
        if (level > 3 || level == line.Length || line[level] != ' ')
        {
            throw new FormatException($"Line {number}: a heading is 1 to 3 '#' followed by a space.");
        }
        return new Heading(level, line[(level + 1)..].Trim());
    }
}

static class Renderer
{
    public static string ToPlainText(Block block) => block switch
    {
        Heading h => h.Level switch
        {
            1 => h.Text + "\n" + new string('=', h.Text.Length),
            2 => h.Text + "\n" + new string('-', h.Text.Length),
            _ => h.Text.ToUpperInvariant(),
        },
        Paragraph p => p.Text,
        BulletList list => string.Join("\n", Prefix(list.Items, "  • ")),
        CodeBlock code => string.Join("\n", Prefix(code.Lines, "    ")),
    };

    public static string ToHtml(Block block) => block switch
    {
        Heading h => $"<h{h.Level}>{Escape(h.Text)}</h{h.Level}>",
        Paragraph p => $"<p>{Escape(p.Text)}</p>",
        BulletList list => "<ul>\n" + string.Join("\n", Prefix(Escaped(list.Items), "  <li>", "</li>")) + "\n</ul>",
        CodeBlock code => "<pre><code>" + string.Join("\n", Escaped(code.Lines)) + "</code></pre>",
    };

    private static string Escape(string text) =>
        text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    private static string[] Escaped(string[] lines)
    {
        string[] result = new string[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            result[i] = Escape(lines[i]);
        }
        return result;
    }

    private static string[] Prefix(string[] lines, string before, string after = "")
    {
        string[] result = new string[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            result[i] = before + lines[i] + after;
        }
        return result;
    }
}
