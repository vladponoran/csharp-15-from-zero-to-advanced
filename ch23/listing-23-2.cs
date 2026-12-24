// Listing 23.2: the same helpers as extension methods
string raw = "   the   left hand of   darkness  ";

// Read from left to right, in the order in which the steps happen
string title = raw.Squeeze().Capitalize().Truncate(20);
Console.WriteLine($"[{title}]");
Console.WriteLine($"blank: {"   ".IsBlank()}, {raw.IsBlank()}");

// An extension method is still a static method, and can be called as one
string same = TextExtensions.Truncate(TextExtensions.Capitalize(TextExtensions.Squeeze(raw)), 20);
Console.WriteLine($"same result: {title == same}");

static class TextExtensions
{
    // "this" before the first parameter makes Squeeze an extension method of string
    public static string Squeeze(this string text) =>
        string.Join(' ', text.Split(' ', StringSplitOptions.RemoveEmptyEntries));

    public static string Capitalize(this string text)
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

    public static string Truncate(this string text, int max) =>
        text.Length <= max ? text : text[..(max - 3)] + "...";

    public static bool IsBlank(this string? text) => text is null || text.Trim().Length == 0;
}
