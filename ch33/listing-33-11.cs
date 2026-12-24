// Listing 33.11: LINQ over IAsyncEnumerable<T>: a source that waits for each page of results
// A catalog server that answers in pages of three books, after a delay for every page
async IAsyncEnumerable<string> FetchTitles()
{
    string[][] pages =
    [
        ["Dune", "Emma", "Kim"], ["Ulysses", "Beloved", "Ivanhoe"], ["Lavinia", "Persuasion"],
    ];
    for (int p = 0; p < pages.Length; p++)
    {
        Console.WriteLine($"  [fetching page {p + 1}]");
        await Task.Delay(100);                    // the network: the thread is free while we wait
        foreach (string title in pages[p])
        {
            yield return title;
        }
    }
}

// The query is deferred, like a query over IEnumerable<T>: nothing has been fetched yet
IAsyncEnumerable<string> longTitles = FetchTitles().Where(t => t.Length > 4).Select(t => t.ToUpperInvariant());
Console.WriteLine($"query defined: {longTitles.GetType().Name}");

// await foreach enumerates it: each item arrives when its page does
await foreach (string title in longTitles)
{
    Console.WriteLine($"got {title}");
}

// Take stops the enumeration: the third page is never fetched
Console.WriteLine($"first two: {string.Join(", ", await FetchTitles().Take(2).ToArrayAsync())}");

// Immediate operators end in Async and return something to await
Console.WriteLine($"count:     {await FetchTitles().CountAsync()}");
Console.WriteLine($"first 'P': {await FetchTitles().FirstAsync(t => t.StartsWith('P'))}");

// An ordinary sequence can join an async query
IAsyncEnumerable<int> numbers = Enumerable.Range(1, 5).ToAsyncEnumerable();
Console.WriteLine($"sum:       {await numbers.Select(n => n * n).SumAsync()}");
