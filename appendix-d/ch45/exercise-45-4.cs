#!/usr/bin/env dotnet
#:include LocalServer.cs
// Exercise 45.4: two services, one answer
using System.Diagnostics;

LocalServer Create(string name, int delay, int status = 200) => new(async context =>
{
    await Task.Delay(delay);
    await context.SendAsync($"answer of {name}", status);
});
await using LocalServer fast = Create("fast", 20), slow = Create("slow", 900), slower = Create("slower", 1500), broken = Create("broken", 20, 500);
using var client = new HttpClient();
await client.GetStringAsync(fast.Address);                         // warm up

await TryAsync("the first is fast", fast, slow);
await TryAsync("the first is slow", slow, fast);
await TryAsync("the first is broken", broken, fast);
await TryAsync("both are slow", slow, slower);
await TryAsync("slow and broken", slow, broken);
await TryAsync("both are broken", broken, broken);

using var stop = new CancellationTokenSource(500);
await TryAsync("the caller gives up", slow, slower, stop.Token);

async Task TryAsync(string what, LocalServer first, LocalServer second, CancellationToken token = default)
{
    int cancelled = 0, asked = 0;
    long start = Stopwatch.GetTimestamp();
    string result;
    try
    {
        result = await FirstOfAsync(t => AskAsync(first, t), t => AskAsync(second, t), TimeSpan.FromMilliseconds(300), token);
    }
    catch (Exception e) when (e is AggregateException or OperationCanceledException)
    {
        result = e is AggregateException all ? $"{all.InnerExceptions.Count} failures" : "cancelled";
    }
    double time = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    Console.WriteLine($"{what,-20} {result,-17} after {time,3:0} ms, {asked} asked, {cancelled} cancelled");

    async Task<string> AskAsync(LocalServer server, CancellationToken t)
    {
        asked++;
        try
        {
            return await client.GetStringAsync(server.Address, t);
        }
        catch (OperationCanceledException)
        {
            Interlocked.Increment(ref cancelled);
            throw;
        }
    }
}

// Asks the second one only if the first one has failed or needs longer than the patience. The first success wins, and the other one is cancelled
static async Task<T> FirstOfAsync<T>(Func<CancellationToken, Task<T>> first, Func<CancellationToken, Task<T>> second, TimeSpan patience, CancellationToken token)
{
    using var end = CancellationTokenSource.CreateLinkedTokenSource(token);
    var running = new List<Task<T>> { first(end.Token) };
    var failures = new List<Exception>();
    await Task.WhenAny(running[0], Task.Delay(patience, end.Token));
    if (!running[0].IsCompletedSuccessfully && !token.IsCancellationRequested)
    {
        running.Add(second(end.Token));
    }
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
        throw new AggregateException("nobody has answered", failures);
    }
    finally
    {
        await end.CancelAsync();
        await ((Task)Task.WhenAll(running)).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);        // nothing goes on in the background
    }
}
