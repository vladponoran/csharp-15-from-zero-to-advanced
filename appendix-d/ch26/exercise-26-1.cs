// Exercise 26.1: a word frequency report
string text = """
    The Library opened in 1965. The library lends books, and the readers
    return the books; readers who return books late pay a fine. THE END.
    """;

var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
var word = new System.Text.StringBuilder();
foreach (char c in text + " ")                       // a final space ends the last word
{
    if (char.IsLetter(c))
    {
        word.Append(c);
    }
    else if (word.Length > 0)
    {
        string key = word.ToString();
        counts.TryGetValue(key, out int count);
        counts[key] = count + 1;                     // the first spelling stays the key
        word.Clear();
    }
}

var entries = new List<KeyValuePair<string, int>>(counts);
entries.Sort(new ByCountThenWord());
Console.WriteLine($"{counts.Count} different words, top 5:");
for (int i = 0; i < 5 && i < entries.Count; i++)
{
    Console.WriteLine($"  {entries[i].Value} x {entries[i].Key}");
}
Console.WriteLine($"lookup \"LIBRARY\": {counts["LIBRARY"]}");

sealed class ByCountThenWord : IComparer<KeyValuePair<string, int>>
{
    public int Compare(KeyValuePair<string, int> x, KeyValuePair<string, int> y)
    {
        int byCount = y.Value.CompareTo(x.Value);    // larger counts first
        return byCount != 0 ? byCount : StringComparer.OrdinalIgnoreCase.Compare(x.Key, y.Key);
    }
}
