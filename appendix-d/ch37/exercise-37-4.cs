// Exercise 37.4: a cache of tasks, so that simultaneous questions send one request
int kimRequests = 0;                                           // the first request for Kim will fail
var cache = new AuthorCache(FetchAsync);

string[] together = await Task.WhenAll(cache.GetAsync("Dune"), cache.GetAsync("Dune"), cache.GetAsync("Emma"));
Console.WriteLine($"{string.Join(", ", together)}; requests: {cache.Requests}");
Console.WriteLine($"{await cache.GetAsync("Dune")}; requests: {cache.Requests}");

for (int attempt = 1; attempt <= 2; attempt++)
{
    try
    {
        Console.WriteLine($"attempt {attempt}: {await cache.GetAsync("Kim")}; requests: {cache.Requests}");
    }
    catch (IOException e)
    {
        Console.WriteLine($"attempt {attempt}: {e.Message}; requests: {cache.Requests}");
    }
}

async Task<string> FetchAsync(string title)
{
    if (title == "Kim" && ++kimRequests == 1)
    {
        await Task.Delay(20);
        throw new IOException("the connection was reset");
    }
    await Task.Delay(50);
    return title switch { "Dune" => "Herbert", "Emma" => "Austen", _ => "Kipling" };
}

// For callers that call one after another; the answers may arrive on any thread
class AuthorCache(Func<string, Task<string>> fetch)
{
    private readonly Dictionary<string, Task<string>> known = [];
    public int Requests { get; private set; }

    // Not async: everything here runs before the first await, on the caller's thread
    public Task<string> GetAsync(string title)
    {
        if (known.TryGetValue(title, out Task<string>? task) && !task.IsFaulted && !task.IsCanceled)
        {
            return task;                                       // in progress or completed: shared by all who ask
        }
        Requests++;
        return known[title] = fetch(title);                    // the first question, or a new try after a failure
    }
}
