// Exercise 52.5 (solution): a table that is written with tuples
using System.Collections;

Table<string, int> prices = [with(StringComparer.OrdinalIgnoreCase), ("tea", 2), ("coffee", 3), ("TEA", 4)];
Table<string, int> evening = [with(StringComparer.OrdinalIgnoreCase, Repeated.IsError), .. prices, ("soup", 6)];
Console.WriteLine($"{prices.Count} prices, tea costs {prices["Tea"]}");
Console.WriteLine(string.Join(", ", evening));
try
{
    Table<int, string> floors = [with(repeated: Repeated.IsError), (0, "entrance"), (1, "books"), (1, "music")];
    Console.WriteLine(floors.Count);
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}

public enum Repeated { LastWins, IsError }

public class Table<TKey, TValue>(IEqualityComparer<TKey>? comparer = null, Repeated repeated = Repeated.LastWins)
    : IEnumerable<(TKey Key, TValue Value)> where TKey : notnull
{
    private readonly Dictionary<TKey, TValue> content = [with(comparer)];

    public int Count => content.Count;
    public TValue this[TKey key] => content[key];

    public void Add((TKey Key, TValue Value) row)
    {
        if (repeated == Repeated.IsError && content.ContainsKey(row.Key))
        {
            throw new ArgumentException($"the key {row.Key} is there twice");
        }
        content[row.Key] = row.Value;
    }

    public IEnumerator<(TKey Key, TValue Value)> GetEnumerator() => content.Select(p => (p.Key, p.Value)).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
