// Exercise 21.3: an equality comparer that ignores case and spaces, and a natural order
string[] titles = ["The Hobbit", "the  hobbit", "TheHobbit", "Dune", " dune ", "Emma"];
LooseTitle loose = new LooseTitle();
Console.WriteLine($"\"The Hobbit\" vs \"the  hobbit\": {loose.Equals(titles[0], titles[1])}, " +
                  $"same hash: {loose.GetHashCode(titles[0]) == loose.GetHashCode(titles[1])}");
Console.WriteLine($"distinct titles: {string.Join(" | ", Distinct(titles, loose))}");

string[] files = ["file10.txt", "file2.txt", "File1.txt", "file1.txt", "file02.txt", "chapter3", "chapter12", "a"];
string[] ordinal = [.. files];
Array.Sort(ordinal, StringComparer.Ordinal);
Console.WriteLine($"ordinal: {string.Join(" ", ordinal)}");
Array.Sort(files, new NaturalOrder());
Console.WriteLine($"natural: {string.Join(" ", files)}");

static string[] Distinct(string[] items, IEqualityComparer<string> comparer)
{
    string[] result = [];
    foreach (string item in items)
    {
        bool seen = false;
        foreach (string kept in result)
            if (comparer.Equals(kept, item)) { seen = true; break; }
        if (!seen) result = [.. result, item];
    }
    return result;
}

sealed class LooseTitle : IEqualityComparer<string>
{
    public bool Equals(string? x, string? y)
    {
        if (x is null || y is null) return x is null && y is null;
        return Normalize(x) == Normalize(y);
    }

    // must agree with Equals: equal strings normalize to the same text
    public int GetHashCode(string text) => Normalize(text).GetHashCode();

    private static string Normalize(string text)
    {
        string result = "";
        foreach (char c in text)
            if (!char.IsWhiteSpace(c)) result += char.ToUpperInvariant(c);
        return result;
    }
}

sealed class NaturalOrder : IComparer<string>
{
    public int Compare(string? x, string? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;
        int i = 0, j = 0;
        while (i < x.Length && j < y.Length)
        {
            if (char.IsDigit(x[i]) && char.IsDigit(y[j]))
            {
                int startX = i, startY = j;
                while (i < x.Length && char.IsDigit(x[i])) i++;
                while (j < y.Length && char.IsDigit(y[j])) j++;
                long a = long.Parse(x[startX..i]), b = long.Parse(y[startY..j]);
                if (a != b) return a.CompareTo(b);
            }
            else
            {
                int result = char.ToUpperInvariant(x[i]).CompareTo(char.ToUpperInvariant(y[j]));
                if (result != 0) return result;
                i++;
                j++;
            }
        }
        if (x.Length - i != y.Length - j) return (x.Length - i).CompareTo(y.Length - j);
        return string.CompareOrdinal(x, y);               // a final tie-breaker: never 0 for different strings
    }
}
