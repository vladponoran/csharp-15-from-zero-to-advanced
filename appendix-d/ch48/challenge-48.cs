// Challenge 48: a small preprocessor
string source = """
    #define SHOP
    #if(QUIET)
    #undef SHOP
    #endif
    open the door
    #if DEBUG && !QUIET
      count the books
    #elif SHOP == true
      count the money
      #if NIGHT
        switch on the lamp
      #endif
    #else
      do nothing
    #endif
    #if !(SHOP || QUIET)
      never
    #elif (NIGHT || DEBUG) != QUIET
    #error something is odd
    #endif
    close the door
    """;

foreach (string[] symbols in (string[][])[[], ["DEBUG"], ["DEBUG", "QUIET"], ["NIGHT", "QUIET"]])
{
    Console.WriteLine($"with [{string.Join(", ", symbols)}]:");
    foreach (string line in Preprocessor.Run(source, symbols))
    {
        Console.WriteLine($"  {line}");
    }
}
Console.WriteLine("mistakes:");
foreach (string wrong in (string[])["#if A &&\n#endif", "#if A\ntext", "#endif", "#if (A\n#endif", "#else", "text\n#define A", "#if A\n#else\n#elif B\n#endif", "#if A < 5\n#endif", "#include <x>", "#if A\n#foo\n#endif"])
{
    try
    {
        Preprocessor.Run(wrong, []);
        Console.WriteLine($"  no message for {wrong}");
    }
    catch (FormatException e)
    {
        Console.WriteLine($"  {wrong.ReplaceLineEndings(" / "),-32} {e.Message}");
    }
}

static class Preprocessor
{
    // One open #if. Taken: one of its branches has already been chosen.
    private sealed record Block(bool OuterActive, bool Active, bool Taken, bool ElseSeen, int Line);

    public static List<string> Run(string source, IEnumerable<string> build)
    {
        var symbols = new HashSet<string>(build);
        var open = new Stack<Block>();
        var result = new List<string>();
        bool codeSeen = false;
        string[] lines = source.ReplaceLineEndings("\n").Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            string text = lines[i].Trim();
            bool active = open.Count == 0 || open.Peek().Active;
            if (!text.StartsWith('#'))
            {
                if (active)
                {
                    codeSeen |= text != "";
                    result.Add(lines[i]);
                }
                continue;
            }
            text = text[1..].TrimStart();
            string word = string.Concat(text.TakeWhile(char.IsLetter));             // #if(A) and #if!A need no space
            string rest = text[word.Length..].Trim();
            switch (word)
            {
                case "if":
                    bool yes = Condition.Evaluate(rest, symbols, i + 1);
                    open.Push(new Block(active, active && yes, yes, false, i + 1));
                    break;
                case "elif" when open.TryPeek(out Block? block) && !block.ElseSeen:
                    bool now = Condition.Evaluate(rest, symbols, i + 1) && !block.Taken;
                    Replace(block with { Active = block.OuterActive && now, Taken = block.Taken || now });
                    break;
                case "else" when open.TryPeek(out Block? block) && !block.ElseSeen:
                    Replace(block with { Active = block.OuterActive && !block.Taken, Taken = true, ElseSeen = true });
                    break;
                case "endif" when open.Count > 0:
                    open.Pop();
                    break;
                case "elif" or "else" or "endif":
                    throw new FormatException($"line {i + 1}: unexpected #{word}");
                case "define" or "undef" when !active:
                    break;
                case "define" or "undef" when codeSeen:
                    throw new FormatException($"line {i + 1}: #{word} after the first line of code");
                case "define":
                    symbols.Add(rest);
                    break;
                case "undef":
                    symbols.Remove(rest);
                    break;
                case "error":
                    if (active)
                    {
                        result.Add($"(line {i + 1}: error: {rest})");
                    }
                    break;
                default:
                    throw new FormatException($"line {i + 1}: unknown directive #{word}");
            }
        }
        return open.TryPeek(out Block? last) ? throw new FormatException($"line {last.Line}: this #if has no #endif") : result;

        void Replace(Block block)
        {
            open.Pop();
            open.Push(block);
        }
    }
}

// One method for each level: || binds least tightly, then &&, then == and !=, then !
sealed class Condition
{
    private readonly List<string> tokens = [];
    private readonly HashSet<string> symbols;
    private readonly int line;
    private int next;

    private Condition(string text, HashSet<string> symbols, int line)
    {
        this.symbols = symbols;
        this.line = line;
        for (int i = 0; i < text.Length;)
        {
            int start = i;
            if (char.IsWhiteSpace(text[i]))
            {
                i++;
                continue;
            }
            if (char.IsLetter(text[i]) || text[i] == '_')
            {
                while (i < text.Length && (char.IsLetterOrDigit(text[i]) || text[i] == '_'))
                {
                    i++;
                }
            }
            else
            {
                i += text[i..] is ['&', '&', ..] or ['|', '|', ..] or ['=', '=', ..] or ['!', '=', ..] ? 2 : 1;
            }
            tokens.Add(text[start..i]);
        }
    }

    public static bool Evaluate(string text, HashSet<string> symbols, int line)
    {
        var condition = new Condition(text, symbols, line);
        bool value = condition.Or();
        return condition.next == condition.tokens.Count ? value : throw condition.Wrong();
    }

    private bool Or()
    {
        bool value = And();
        while (Take("||"))
        {
            value |= And();                                 // not ||: the right side has to be read in any case
        }
        return value;
    }

    private bool And()
    {
        bool value = Equal();
        while (Take("&&"))
        {
            value &= Equal();
        }
        return value;
    }

    private bool Equal()
    {
        bool value = Not();
        while (true)
        {
            if (Take("=="))
            {
                value = value == Not();
            }
            else if (Take("!="))
            {
                value = value != Not();
            }
            else
            {
                return value;
            }
        }
    }

    private bool Not()
    {
        if (Take("!"))
        {
            return !Not();
        }
        if (Take("("))
        {
            bool value = Or();
            return Take(")") ? value : throw Wrong();
        }
        if (next == tokens.Count || !(char.IsLetter(tokens[next][0]) || tokens[next][0] == '_'))
        {
            throw Wrong();
        }
        string name = tokens[next++];
        return name == "true" || name != "false" && symbols.Contains(name);
    }

    private bool Take(string token)
    {
        if (next < tokens.Count && tokens[next] == token)
        {
            next++;
            return true;
        }
        return false;
    }

    private FormatException Wrong() => new($"line {line}: wrong condition at {(next < tokens.Count ? $"'{tokens[next]}'" : "the end")}");
}
