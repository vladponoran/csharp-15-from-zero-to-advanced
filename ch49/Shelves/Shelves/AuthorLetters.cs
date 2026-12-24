namespace Shelves;

internal static class AuthorLetters
{
    // "Frank Herbert" gives "HER", "Liu Bo" gives "BOX"
    internal static string From(string author)
    {
        string name = author.Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault("");
        string letters = string.Concat(name.ToUpperInvariant().Where(char.IsAsciiLetterUpper).Take(3));
        return letters.PadRight(3, 'X');
    }
}
