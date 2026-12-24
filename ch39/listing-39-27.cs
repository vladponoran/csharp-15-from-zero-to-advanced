// Listing 39.27: counting words from several threads
using System.Collections.Concurrent;

string[] words = [.. Enumerable.Repeat("the cat and the dog and the bird", 50_000).SelectMany(line => line.Split(' '))];

var careless = new ConcurrentDictionary<string, int>();
Parallel.ForEach(words, word =>
{
    careless.TryAdd(word, 0);
    careless[word]++;                                          // two operations: read, then write
});
Console.WriteLine($"careless: {careless.Values.Sum()} of {words.Length} words, all counted: {careless.Values.Sum() == words.Length}");

var counts = new ConcurrentDictionary<string, int>();
Parallel.ForEach(words, word => counts.AddOrUpdate(word, 1, (_, old) => old + 1));                 // one operation
Console.WriteLine($"atomic:   {string.Join(", ", counts.OrderByDescending(p => p.Value).ThenBy(p => p.Key).Select(p => $"{p.Key} {p.Value}"))}");

// The operations that check and act in one step
Console.WriteLine($"TryAdd:    {counts.TryAdd("cat", 1)}, {counts.TryAdd("fish", 1)}");
Console.WriteLine($"TryUpdate: {counts.TryUpdate("fish", 5, comparisonValue: 3)}, {counts.TryUpdate("fish", 5, comparisonValue: 1)}");
Console.WriteLine($"TryRemove: {counts.TryRemove(new KeyValuePair<string, int>("fish", 4))}, {counts.TryRemove("fish", out int fish)}: {fish}");

// Changing it during an enumeration is allowed
foreach (var (word, count) in counts)
{
    if (count < 100_000)
    {
        counts.TryRemove(word, out _);
    }
}
Console.WriteLine($"left:      {string.Join(", ", counts.Keys.Order())}");
