// Exercise 38.2: one helper for every time limit
using var user = new CancellationTokenSource();
Console.WriteLine($"fast:     {await OutcomeAsync(token => WorkAsync(20, token), user.Token)}");
Console.WriteLine($"slow:     {await OutcomeAsync(token => WorkAsync(5_000, token), user.Token)}");
Console.WriteLine($"broken:   {await OutcomeAsync(_ => throw new IOException("no paper"), user.Token)}");
Console.WriteLine($"own OCE:  {await OutcomeAsync(_ => throw new OperationCanceledException("I give up"), user.Token)}");
user.CancelAfter(50);
Console.WriteLine($"user:     {await OutcomeAsync(token => WorkAsync(5_000, token), user.Token)}");
Console.WriteLine($"too late: {await OutcomeAsync(token => WorkAsync(20, token), user.Token)}");

static async Task<string> OutcomeAsync(Func<CancellationToken, Task<string>> operation, CancellationToken token)
{
    try
    {
        return await LimitAsync(operation, TimeSpan.FromMilliseconds(200), token);
    }
    catch (Exception e)
    {
        return $"{e.GetType().Name}: {e.Message}";
    }
}

static async Task<T> LimitAsync<T>(Func<CancellationToken, Task<T>> operation, TimeSpan limit, CancellationToken token = default)
{
    token.ThrowIfCancellationRequested();
    using var clock = new CancellationTokenSource(limit);
    using var stop = CancellationTokenSource.CreateLinkedTokenSource(token, clock.Token);
    try
    {
        return await operation(stop.Token);
    }
    catch (OperationCanceledException e) when (clock.IsCancellationRequested && !token.IsCancellationRequested)
    {
        throw new TimeoutException($"no result within {limit.TotalMilliseconds} ms", e);
    }
}

static async Task<string> WorkAsync(int milliseconds, CancellationToken token)
{
    await Task.Delay(milliseconds, token);
    return "done";
}
