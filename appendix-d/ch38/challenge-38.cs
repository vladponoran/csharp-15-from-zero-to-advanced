// Challenge 38: several streams become one
using System.Runtime.CompilerServices;

string[] all = await Streams.Merge(TicksAsync("a", 40, 3), TicksAsync("b", 100, 2), TicksAsync("c", 10, 0)).ToArrayAsync();
Console.WriteLine($"everything: {string.Join(" ", all.Order())}");

await foreach (string tick in Streams.Merge(TicksAsync("fast", 50, 100), TicksAsync("slow", 60_000, 100)))
{
    Console.WriteLine(tick);
    if (tick == "fast2")
    {
        break;
    }
}

try
{
    await foreach (string tick in Streams.Merge(TicksAsync("good", 60_000, 1), FailingAsync()))
    {
        Console.WriteLine(tick);
    }
}
catch (IOException e)
{
    Console.WriteLine($"one source failed: {e.Message}");
}

using var limit = new CancellationTokenSource(100);
try
{
    await Streams.Merge(TicksAsync("x", 60_000, 1), TicksAsync("y", 60_000, 1)).CountAsync(limit.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("canceled from outside");
}

static async IAsyncEnumerable<string> TicksAsync(string name, int milliseconds, int count, [EnumeratorCancellation] CancellationToken token = default)
{
    try
    {
        for (int n = 1; n <= count; n++)
        {
            await Task.Delay(milliseconds, token);
            yield return $"{name}{n}";
        }
    }
    finally
    {
        if (milliseconds == 60_000)
        {
            Console.WriteLine($"  {name} has been closed");
        }
    }
}

static async IAsyncEnumerable<string> FailingAsync()
{
    await Task.Delay(20);
    yield return "one element";
    throw new IOException("the connection is lost");
}

static class Streams
{
    public static IAsyncEnumerable<T> Merge<T>(params IAsyncEnumerable<T>[] sources)
    {
        ArgumentNullException.ThrowIfNull(sources);            // checked at once, not at the first element
        return MergeAsync(sources);
    }

    private static async IAsyncEnumerable<T> MergeAsync<T>(IAsyncEnumerable<T>[] sources, [EnumeratorCancellation] CancellationToken token = default)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
        var open = new List<(IAsyncEnumerator<T> Source, Task<bool> Next)>();
        try
        {
            foreach (IAsyncEnumerable<T> source in sources)
            {
                IAsyncEnumerator<T> e = source.GetAsyncEnumerator(stop.Token);
                open.Add((e, e.MoveNextAsync().AsTask()));     // every source has exactly one question in progress
            }
            while (open.Count > 0)
            {
                await Task.WhenAny(open.Select(o => o.Next));
                int i = open.FindIndex(o => o.Next.IsCompleted);
                var (source, next) = open[i];
                if (await next)                                // throws if this source has failed
                {
                    T current = source.Current;
                    open.RemoveAt(i);
                    open.Add((source, source.MoveNextAsync().AsTask()));           // to the end: everybody gets a turn
                    yield return current;
                }
                else
                {
                    open.RemoveAt(i);
                    await source.DisposeAsync();
                }
            }
        }
        finally
        {
            stop.Cancel();
            await Task.WhenAll(open.Select(o => CloseAsync(o.Source, o.Next)));    // all are closed, even if one closing fails
        }
    }

    private static async Task CloseAsync<T>(IAsyncEnumerator<T> source, Task<bool> next)
    {
        await ((Task)next).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        await source.DisposeAsync();
    }
}
