// Listing 44.12: a small engine that shows its work
foreach (var (pattern, text) in new[] { ("ca*at", "a caat"), ("a.*b", "abcab-") })
{
    Console.WriteLine($"'{pattern}' in '{text}'");
    var engine = new SmallEngine(pattern, text);
    Console.WriteLine($"  {(engine.Find() is (int start, int end) ? $"found '{text[start..end]}' at {start}" : "nothing found")}, {engine.Comparisons} comparisons");
}

// Understands ordinary characters, the dot, and a * after a single character
sealed class SmallEngine(string pattern, string text)
{
    public int Comparisons { get; private set; }

    public (int Start, int End)? Find()
    {
        for (int start = 0; start <= text.Length; start++)                       // each position is tried, from left to right
        {
            Console.WriteLine($"  start at {start}");
            if (Match(0, start) is int end)
            {
                return (start, end);
            }
        }
        return null;
    }

    // Does the rest of the pattern, from p on, fit the text from t on? Returns the end of the match.
    private int? Match(int p, int t)
    {
        if (p == pattern.Length)
        {
            return t;                                                            // nothing is left to ask for
        }
        if (p + 1 < pattern.Length && pattern[p + 1] == '*')
        {
            int most = t;
            while (Fits(p, most))
            {
                most++;
            }
            for (int end = most; end >= t; end--)                                // greedy: first all of them, then one less, ...
            {
                Console.WriteLine($"    {pattern[p]}* takes '{text[t..end]}'");
                if (Match(p + 2, end) is int found)
                {
                    return found;
                }
            }
            return null;
        }
        return Fits(p, t) ? Match(p + 1, t + 1) : null;
    }

    private bool Fits(int p, int t)
    {
        Comparisons++;
        return t < text.Length && (pattern[p] == '.' || pattern[p] == text[t]);
    }
}
