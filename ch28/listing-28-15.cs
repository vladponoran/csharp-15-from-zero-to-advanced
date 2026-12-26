// Listing 28.15: a ref struct in an iterator (build only)
Console.WriteLine("This program does not compile.");

static class Spans
{
    public static IEnumerable<int> Lengths(string text)
    {
        ReadOnlySpan<char> letters = text.AsSpan();    // allowed since C# 13 ...
        int vowels = 0;
        foreach (char c in letters)
        {
            if ("aeiou".Contains(c)) vowels++;
        }
        yield return vowels;                           // ... as long as no span is used across a yield

        ReadOnlySpan<char> again = text.AsSpan();
        yield return again.Length;
        yield return again[0];                         // CS4007: again would have to survive the yield above
    }
}
