#!/usr/bin/env dotnet
#:property Optimize=true
// Listing 46.29: references into a dictionary
using System.Globalization;
using System.Runtime.InteropServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string text = string.Concat(Enumerable.Repeat("dune emma dune kim emma dune ", 10_000));

var counts = new Dictionary<string, int>();
long before = GC.GetAllocatedBytesForCurrentThread();
foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
{
    counts[word] = counts.GetValueOrDefault(word) + 1;         // two searches
}
long simple = GC.GetAllocatedBytesForCurrentThread() - before;

var fast = new Dictionary<string, int>();
var bySpan = fast.GetAlternateLookup<ReadOnlySpan<char>>();
before = GC.GetAllocatedBytesForCurrentThread();
foreach (Range range in text.AsSpan().Split(' '))
{
    ReadOnlySpan<char> word = text.AsSpan(range);
    if (word.Length > 0)
    {
        // One search; a string is created only for a word that is new
        ref int count = ref CollectionsMarshal.GetValueRefOrAddDefault(bySpan, word, out bool exists);
        count++;
    }
}
long views = GC.GetAllocatedBytesForCurrentThread() - before;

Console.WriteLine(string.Join(", ", counts.Select(p => $"{p.Key} {p.Value:N0}")));
Console.WriteLine($"the same: {counts.OrderBy(p => p.Key).SequenceEqual(fast.OrderBy(p => p.Key))}");
Console.WriteLine($"with strings: {simple:N0} bytes, with views: {views:N0} bytes");
