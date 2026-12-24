// Listing 52.24: a dictionary with contents and a comparer, in four ways
using System.Collections.Frozen;

StringComparer ignoreCase = StringComparer.OrdinalIgnoreCase;

var indexers = new Dictionary<string, int>(ignoreCase) { ["Dune"] = 3, ["Emma"] = 1, ["DUNE"] = 9 };
Show("indexers", indexers);

FrozenDictionary<string, int> frozen = [with(ignoreCase), new("Dune", 3), new("Emma", 1), new("DUNE", 9)];
Show("frozen", frozen);

Dictionary<string, int> elements = [with(ignoreCase), new("Dune", 3), .. frozen, new("Walden", 2)];
Show("elements", elements);

try
{
    var pairs = new Dictionary<string, int>(ignoreCase) { { "Dune", 3 }, { "Emma", 1 }, { "DUNE", 9 } };
    Show("pairs", pairs);
}
catch (ArgumentException e)
{
    Console.WriteLine($"pairs     {e.Message}");
}

static void Show(string name, IReadOnlyDictionary<string, int> stock) =>
    Console.WriteLine($"{name,-9} {string.Join(", ", stock.OrderBy(p => p.Key).Select(p => $"{p.Key} {p.Value}"))}");

static class DictionaryElements
{
    extension<TKey, TValue>(Dictionary<TKey, TValue> target) where TKey : notnull
    {
        public void Add(KeyValuePair<TKey, TValue> pair) => target[pair.Key] = pair.Value;
    }
}
