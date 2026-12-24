// Exercise 36.3: counting words in several texts, with tasks that share nothing
string[] texts =
[
    "the sea the sea",
    "a truth universally acknowledged",
    "the spice must flow and the spice must be paid for",
    "it was the best of times it was the worst of times",
];

// Each task counts one text in a dictionary of its own
Task<Dictionary<string, int>>[] counts = texts.Select(text => Task.Run(() => CountWords(text))).ToArray();
Task.WaitAll(counts);

// One thread adds the dictionaries together, after all the tasks have ended
var total = new Dictionary<string, int>();
foreach (Task<Dictionary<string, int>> task in counts)
{
    foreach ((string word, int count) in task.Result)
    {
        total[word] = total.GetValueOrDefault(word) + count;
    }
}

Console.WriteLine($"words: {total.Values.Sum()}, different: {total.Count}");
foreach ((string word, int count) in total.OrderByDescending(p => p.Value).ThenBy(p => p.Key, StringComparer.Ordinal).Take(5))
{
    Console.WriteLine($"  {word,-6} {count}");
}
Dictionary<string, int> alone = CountWords(string.Join(' ', texts));
Console.WriteLine($"same as one count of all the texts: {alone.Count == total.Count && alone.All(p => total[p.Key] == p.Value)}");

static Dictionary<string, int> CountWords(string text)
{
    var counts = new Dictionary<string, int>();
    foreach (string word in text.Split(' '))
    {
        counts[word] = counts.GetValueOrDefault(word) + 1;
    }
    return counts;
}
