// Listing 26.13: counting and grouping with dictionaries
using System.Runtime.InteropServices;

string text = "the cat and the dog and the bird saw the cat";
string[] words = text.Split(' ');

var counts = new Dictionary<string, int>();
foreach (string word in words)
{
    counts.TryGetValue(word, out int count);         // 0 when the word is new
    counts[word] = count + 1;                        // a second lookup
}
Console.WriteLine($"TryGetValue: {string.Join(", ", counts)}");

var fastCounts = new Dictionary<string, int>();
foreach (string word in words)
{
    ref int count = ref CollectionsMarshal.GetValueRefOrAddDefault(fastCounts, word, out _);
    count++;                                         // changes the value inside the dictionary
}
Console.WriteLine($"one lookup:  {string.Join(", ", fastCounts)}");

var byLength = new Dictionary<int, List<string>>();
foreach (string word in words)
{
    if (!byLength.TryGetValue(word.Length, out List<string>? group))
    {
        group = [];
        byLength.Add(word.Length, group);            // the list is added once, then filled through group
    }
    if (!group.Contains(word))
    {
        group.Add(word);
    }
}
foreach (var (length, group) in byLength)
{
    Console.WriteLine($"{length} letters: {string.Join(", ", group)}");
}
