// Exercise 31.5: a natural order for file names, used as a key comparer in OrderBy and ThenBy
string[] files = ["file10.txt", "file2.txt", "File1.TXT", "notes.md", "file2.md", "file1.txt", "img12.png", "img9.png"];

Console.WriteLine($"ordinal:          {string.Join(" ", files.Order(StringComparer.Ordinal))}");
Console.WriteLine($"natural:          {string.Join(" ", files.Order(NaturalComparer.Instance))}");

// By extension (ignoring case), then by name in natural order; ties keep the source order
var byExtension = files
    .OrderBy(f => Path.GetExtension(f), StringComparer.OrdinalIgnoreCase)
    .ThenBy(f => Path.GetFileNameWithoutExtension(f), NaturalComparer.Instance);
Console.WriteLine($"extension, name:  {string.Join(" ", byExtension)}");

// Compares runs of digits as numbers and everything else as text, ignoring case
sealed class NaturalComparer : IComparer<string>
{
    public static NaturalComparer Instance { get; } = new();

    public int Compare(string? x, string? y)
    {
        if (x is null || y is null)
        {
            return x is null ? (y is null ? 0 : -1) : 1;
        }
        int i = 0, j = 0;
        while (i < x.Length && j < y.Length)
        {
            if (char.IsAsciiDigit(x[i]) && char.IsAsciiDigit(y[j]))
            {
                int startX = i, startY = j;
                while (i < x.Length && char.IsAsciiDigit(x[i])) i++;
                while (j < y.Length && char.IsAsciiDigit(y[j])) j++;
                ReadOnlySpan<char> a = x.AsSpan(startX, i - startX).TrimStart('0');
                ReadOnlySpan<char> b = y.AsSpan(startY, j - startY).TrimStart('0');
                int byLength = a.Length.CompareTo(b.Length);         // more digits: a larger number
                if (byLength != 0) return byLength;
                int byDigits = a.SequenceCompareTo(b);
                if (byDigits != 0) return byDigits;
            }
            else
            {
                int byChar = char.ToUpperInvariant(x[i]).CompareTo(char.ToUpperInvariant(y[j]));
                if (byChar != 0) return byChar;
                i++;
                j++;
            }
        }
        return (x.Length - i).CompareTo(y.Length - j);
    }
}
