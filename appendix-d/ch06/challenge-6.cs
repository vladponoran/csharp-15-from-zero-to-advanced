// Challenge 6 (solution): truncating by text elements
using System.Globalization;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

string text = "Hello 👋🏽 world";
Console.WriteLine($"Original: {text} (Length {text.Length}, " +
                  $"{new StringInfo(text).LengthInTextElements} text elements)");

foreach (int limit in (int[])[8, 7, 20])
{
    string result = Truncate(text, limit);
    Console.WriteLine($"Limit {limit,2}: [{result}] Length {result.Length}");
}

Console.WriteLine($"Naive Substring(0, 7): broken = {char.IsHighSurrogate(text.Substring(0, 7)[^1])}");

static string Truncate(string text, int maxElements)
{
    StringInfo info = new(text);
    if (info.LengthInTextElements <= maxElements)
    {
        return text;
    }
    // Keep maxElements - 1 whole text elements and add the ellipsis.
    return info.SubstringByTextElements(0, maxElements - 1) + "…";
}
