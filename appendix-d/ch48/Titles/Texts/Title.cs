namespace Texts;

public sealed record Title(string Text, int Year)
{
    public bool Mentions(string word) => Text.Contains(word, StringComparison.OrdinalIgnoreCase);

    public string[] Words() => Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    public string Shorten(int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        return Text.Substring(0, Math.Clamp(length, 0, Text.Length));
    }
}
