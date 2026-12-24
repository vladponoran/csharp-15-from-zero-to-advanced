// Listing 39.29: a cache of tasks for callers on any thread
using System.Collections.Concurrent;

int requests = 0;
var cache = new AuthorCache(FetchAsync);

string[] answers = await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => Task.Run(() => cache.GetAsync("Dune"))));
Console.WriteLine($"100 questions: {answers.Distinct().Single()}, requests: {requests}");

for (int attempt = 1; attempt <= 3; attempt++)
{
    try
    {
        Console.WriteLine($"attempt {attempt}: {await cache.GetAsync("Kim")}, requests: {requests}");
    }
    catch (IOException e)
    {
        Console.WriteLine($"attempt {attempt}: {e.Message}, requests: {requests}");
    }
}

async Task<string> FetchAsync(string title)
{
    int request = Interlocked.Increment(ref requests);
    await Task.Delay(50);
    return title == "Dune" ? "Herbert" : request == 2 ? throw new IOException("the connection was reset") : "Kipling";
}

class AuthorCache(Func<string, Task<string>> fetch)
{
    private readonly ConcurrentDictionary<string, Lazy<Task<string>>> known = new(StringComparer.OrdinalIgnoreCase);

    public async Task<string> GetAsync(string title)
    {
        Lazy<Task<string>> entry = known.GetOrAdd(title, static (t, fetch) => new Lazy<Task<string>>(() => fetch(t)), fetch);
        try
        {
            return await entry.Value;                          // the first one to ask starts the request
        }
        catch
        {
            known.TryRemove(new KeyValuePair<string, Lazy<Task<string>>>(title, entry));           // only this entry, not a newer one
            throw;
        }
    }
}
