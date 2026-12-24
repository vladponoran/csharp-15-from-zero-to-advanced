// Exercise 38.5: the repaired download queue
await using (var queue = new DownloadQueue(FetchAsync))
{
    using var user = new CancellationTokenSource(250);
    Console.WriteLine($"Dune: {await queue.DownloadAsync("Dune", user.Token)}");
    try
    {
        await queue.DownloadAsync("Emma", user.Token);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine($"Emma: canceled; attempts for both titles, more than two: {queue.Attempts > 2}");
    }
}

static async Task<string> FetchAsync(string title, int attempt, CancellationToken token)
{
    await Task.Delay(20, token);
    return title == "Dune" && attempt == 2 ? "412 pages" : throw new IOException("the connection was reset");
}

sealed class DownloadQueue(Func<string, int, CancellationToken, Task<string>> fetch) : IAsyncDisposable
{
    private readonly List<string> log = [];
    public int Attempts { get; private set; }

    public async Task<string> DownloadAsync(string title, CancellationToken token = default)
    {
        for (int attempt = 1; ; attempt++)
        {
            Attempts++;
            try
            {
                return await fetch(title, attempt, token);
            }
            catch (IOException e)                              // cancellation is not a reason to try again
            {
                log.Add($"{title}: {e.Message}");
            }
            await Task.Delay(50, token);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await Task.Delay(20);                                  // stands for writing the log
        Console.WriteLine($"log saved: {(log.Count > 1 ? "several lines" : "one line")}");
    }
}
