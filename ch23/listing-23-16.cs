// Listing 23.16: nullability attributes on the receiver
using System.Diagnostics.CodeAnalysis;

int[] ids = [1, 2];
foreach (int id in ids)
{
    string? title = FindTitle(id);
    if (!title.IsMissing)
    {
        Console.WriteLine($"{id}: {title.Length} characters");   // no warning: title is not null
    }
    else
    {
        Console.WriteLine($"{id}: no title");
    }
    if (title.HasText())
    {
        Console.WriteLine($"   {title.ToUpperInvariant()}");     // no warning either
    }
}

static string? FindTitle(int id) => id == 1 ? "Walden" : null;

static class TextChecks
{
    extension([NotNullWhen(false)] string? text)
    {
        public bool IsMissing => string.IsNullOrWhiteSpace(text);
    }

    public static bool HasText([NotNullWhen(true)] this string? text) => !string.IsNullOrWhiteSpace(text);
}
