// Listing 37.15: Task.WhenAny, the first of several
Task<string> europe = AskAsync("Europe", 150);
Task<string> america = AskAsync("America", 50);
Task<string> winner = await Task.WhenAny(europe, america);     // the result is a task
Console.WriteLine($"winner: {await winner}; the other is {europe.Status}");
Console.WriteLine($"later:  {await europe}");                  // the loser was never stopped

// The first to complete may be the first to fail
Task<string> first = await Task.WhenAny(AskAsync("Asia", 20), AskAsync("Europe", 80));
Console.WriteLine($"first to complete: {first.Status}");

Console.WriteLine($"first success: {await FirstSuccessAsync([AskAsync("Asia", 20), AskAsync("America", 60), AskAsync("Europe", 90)])}");
try
{
    await FirstSuccessAsync([AskAsync("Asia", 20), AskAsync("Asia", 40)]);
}
catch (AggregateException e)
{
    Console.WriteLine($"no success: {e.InnerExceptions.Count} failures");
}

static async Task<T> FirstSuccessAsync<T>(IEnumerable<Task<T>> tasks)
{
    List<Task<T>> running = [.. tasks];
    var failures = new List<Exception>();
    while (running.Count > 0)
    {
        Task<T> done = await Task.WhenAny(running);
        if (done.IsCompletedSuccessfully)
        {
            return await done;
        }
        failures.Add(done.Exception?.InnerException ?? new TaskCanceledException(done));
        running.Remove(done);                                  // otherwise WhenAny would return it again
    }
    throw new AggregateException("Every attempt failed.", failures);
}

static async Task<string> AskAsync(string server, int milliseconds)
{
    await Task.Delay(milliseconds);
    return server == "Asia" ? throw new IOException("Asia is down") : $"answer from {server}";
}
