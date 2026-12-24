// Listing 38.8: when one task has decided the matter, the others are asked to stop
Console.WriteLine($"answer: {await FirstSuccessAsync(["Asia", "America", "Europe"], AskAsync)}");
try
{
    await AllOrNothingAsync(["America", "Asia", "Europe"], AskAsync);
}
catch (IOException e)
{
    Console.WriteLine($"all or nothing: {e.Message}");
}

static async Task<T> FirstSuccessAsync<T>(string[] servers, Func<string, CancellationToken, Task<T>> ask, CancellationToken token = default)
{
    using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
    List<Task<T>> running = [.. servers.Select(server => ask(server, stop.Token))];
    var failures = new List<Exception>();
    try
    {
        while (running.Count > 0)
        {
            Task<T> done = await Task.WhenAny(running);
            running.Remove(done);
            try
            {
                return await done;
            }
            catch (Exception e) when (!token.IsCancellationRequested)
            {
                failures.Add(e);
            }
        }
        throw new AggregateException("Every attempt failed.", failures);
    }
    finally
    {
        stop.Cancel();                                         // the answer is known, or nobody wants it any more
        await EndOfAsync(running);                             // leave nothing running behind
    }
}

// Like Task.WhenAll, but the first failure stops the others
static async Task<T[]> AllOrNothingAsync<T>(string[] servers, Func<string, CancellationToken, Task<T>> ask, CancellationToken token = default)
{
    using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
    Task<T>[] tasks = [.. servers.Select(server => ask(server, stop.Token))];
    try
    {
        await foreach (Task<T> done in Task.WhenEach(tasks))
        {
            await done;                                        // throws at the first failure, in order of completion
        }
        return await Task.WhenAll(tasks);
    }
    finally
    {
        stop.Cancel();
        await EndOfAsync(tasks);
    }
}

// Waits until all have ended, however they ended
static async Task EndOfAsync(IEnumerable<Task> tasks) =>
    await Task.WhenAll(tasks).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);

static async Task<string> AskAsync(string server, CancellationToken token)
{
    try
    {
        await Task.Delay(server switch { "Asia" => 50, "America" => 150, _ => 5_000 }, token);
        return server == "Asia" ? throw new IOException("Asia is down") : $"answer from {server}";
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine($"  {server} was stopped");
        throw;
    }
}
