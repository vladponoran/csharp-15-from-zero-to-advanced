// Exercise 40.2: several streams become one, with a channel in the middle
using System.Runtime.CompilerServices;
using System.Threading.Channels;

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
        ArgumentNullException.ThrowIfNull(sources);
        return MergeAsync(sources);
    }

    private static async IAsyncEnumerable<T> MergeAsync<T>(IAsyncEnumerable<T>[] sources, [EnumeratorCancellation] CancellationToken token = default)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
        Channel<T> merged = Channel.CreateBounded<T>(1);
        Task pumping = PumpAllAsync();
        try
        {
            await foreach (T item in merged.Reader.ReadAllAsync(token))
            {
                yield return item;
            }
        }
        finally
        {
            stop.Cancel();
            await pumping;                                     // never fails: errors travel through the channel
        }

        async Task PumpAllAsync()
        {
            Exception? failure = null;
            await Task.WhenAll(sources.Select(async source =>
            {
                try
                {
                    await foreach (T item in source.WithCancellation(stop.Token))
                    {
                        await merged.Writer.WriteAsync(item, stop.Token);
                    }
                }
                catch (Exception e)
                {
                    Interlocked.CompareExchange(ref failure, e, null);
                    stop.Cancel();                             // one has failed: the others are not needed any more
                }
            }));
            merged.Writer.Complete(failure);
        }
    }
}
