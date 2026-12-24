// Listing 33.15: hidden quadratic costs: ElementAt in a loop, pages with Skip and Take, a GroupBy used twice
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

long reads = 0;
IEnumerable<int> Numbers(int count)
{
    for (int i = 0; i < count; i++)
    {
        reads++;
        yield return i;
    }
}

foreach (int n in new[] { 100, 1000, 10000 })
{
    // 1. ElementAt(i) for every i: each call walks the sequence from the start
    reads = 0;
    IEnumerable<int> source = Numbers(n);
    long total = 0;
    for (int i = 0; i < n; i++)
    {
        total += source.ElementAt(i);
    }
    long byIndex = reads;

    // 2. Pages of 10 with Skip and Take: page k skips (and reads) the k pages before it
    reads = 0;
    for (int page = 0; page * 10 < n; page++)
    {
        total += source.Skip(page * 10).Take(10).Sum();
    }
    long byPage = reads;

    // 3. The same pages with Chunk: one pass
    reads = 0;
    foreach (int[] chunk in source.Chunk(10))
    {
        total += chunk.Sum();
    }
    long byChunk = reads;

    Console.WriteLine($"n = {n,5}: ElementAt loop {byIndex,10:N0} reads, Skip/Take pages {byPage,9:N0}, Chunk {byChunk,6:N0}");
}

// 4. A GroupBy is a query: every use regroups the source; a lookup groups once
reads = 0;
var groups = Numbers(1000).GroupBy(i => i % 7);
int largest = groups.Max(g => g.Count()), smallest = groups.Min(g => g.Count()), keys = groups.Count();
Console.WriteLine($"GroupBy used 3 times: {reads:N0} reads ({keys} groups, {smallest} to {largest} items)");
reads = 0;
ILookup<int, int> lookup = Numbers(1000).ToLookup(i => i % 7);
largest = lookup.Max(g => g.Count());
smallest = lookup.Min(g => g.Count());
keys = lookup.Count;
Console.WriteLine($"ToLookup used 3 times: {reads:N0} reads ({keys} groups, {smallest} to {largest} items)");
