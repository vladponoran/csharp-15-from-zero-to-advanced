// Listing 39.25: many asynchronous operations, a few at a time
using System.Diagnostics;

string[] branches = [.. Enumerable.Range(1, 20).Select(n => $"branch {n}")];
var watch = Stopwatch.StartNew();
int answered = 0;
Parallel.ForEach(branches, async branch =>                     // a mistake: the lambda is async void
{
    await Task.Delay(100);
    Interlocked.Increment(ref answered);
});
Console.WriteLine($"ForEach with async: returned after about {About(watch)} ms, {answered} answers");
await Task.Delay(500);                                         // the forgotten operations come to their end

watch.Restart();
var books = new int[branches.Length];
await Parallel.ForAsync(0, branches.Length, new ParallelOptions { MaxDegreeOfParallelism = 5 }, async (i, token) =>
{
    books[i] = await AskAsync(branches[i], token);             // a slot for each branch
});
Console.WriteLine($"ForAsync:           {books.Sum()} books after about {About(watch)} ms");

watch.Restart();
int begun = 0, stopped = 0;
try
{
    await Parallel.ForEachAsync(branches, new ParallelOptions { MaxDegreeOfParallelism = 5 }, async (branch, token) =>
    {
        Interlocked.Increment(ref begun);
        try
        {
            await AskAsync(branch == "branch 3" ? "nowhere" : branch, token);
        }
        catch (OperationCanceledException)
        {
            Interlocked.Increment(ref stopped);
            throw;
        }
    });
}
catch (IOException e)
{
    Console.WriteLine($"ForEachAsync:       {e.Message}; begun {begun}, stopped {stopped}");
}

static async Task<int> AskAsync(string branch, CancellationToken token)
{
    if (branch == "nowhere")
    {
        await Task.Delay(50, token);
        throw new IOException("a branch does not answer");
    }
    await Task.Delay(100, token);
    return 10;
}

static long About(Stopwatch watch) => (watch.ElapsedMilliseconds + 20) / 100 * 100;            // rounded
