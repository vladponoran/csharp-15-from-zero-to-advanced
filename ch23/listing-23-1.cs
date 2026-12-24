// Listing 23.1: helper methods in a static class, read from the inside out
string raw = "   the   left hand of   darkness  ";

// Three helpers applied in turn: the first step is the innermost call
string title = TextHelper.Truncate(TextHelper.Capitalize(TextHelper.Squeeze(raw)), 20);
Console.WriteLine($"[{title}]");
Console.WriteLine($"blank: {TextHelper.IsBlank("   ")}, {TextHelper.IsBlank(raw)}");

static class TextHelper
{
    // Removes leading, trailing and repeated spaces
    public static string Squeeze(string text) =>
        string.Join(' ', text.Split(' ', StringSplitOptions.RemoveEmptyEntries));

    // Upper-cases the first letter of every word
    public static string Capitalize(string text)
    {
        string[] words = text.Split(' ');
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].Length > 0)
            {
                words[i] = char.ToUpperInvariant(words[i][0]) + words[i][1..];
            }
        }
        return string.Join(' ', words);
    }

    // Shortens the text to at most max characters, ending with "..."
    public static string Truncate(string text, int max) =>
        text.Length <= max ? text : text[..(max - 3)] + "...";

    public static bool IsBlank(string? text) => text is null || text.Trim().Length == 0;
}
