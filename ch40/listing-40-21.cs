// Listing 40.21: several operations at a time, and the results in the order of the source
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Channels;

foreach (int parallel in new[] { 2, 4 })
{
    int running = 0, highest = 0;
    var gate = new Lock();
    var watch = Stopwatch.StartNew();
    var pages = new List<int>();
    await foreach (int page in Enumerable.Range(1, 16).SelectInOrderAsync(parallel, ReadPageAsync))
    {
        pages.Add(page);
    }
    bool ordered = pages.SequenceEqual(Enumerable.Range(1, 16));
    Console.WriteLine($"at most {parallel}: about {(watch.ElapsedMilliseconds + 50) / 100 * 100,4} ms, in order: {ordered}, highest number at a time: {highest}");

    async Task<int> ReadPageAsync(int n, CancellationToken token)
    {
        lock (gate)
        {
            highest = Math.Max(highest, ++running);
        }
        await Task.Delay(n % 4 == 1 ? 350 : 150, token);
        lock (gate)
        {
            running--;
        }
        return n;
    }
}

int started = 0;
try
{
    await foreach (int n in Enumerable.Range(1, 1_000).SelectInOrderAsync(4, async (n, token) =>
    {
        Interlocked.Increment(ref started);
        await Task.Delay(20, token);
        return n == 6 ? throw new FormatException("page 6 cannot be read") : n;
    }))
    {
        Console.Write($"{n} ");
    }
}
catch (FormatException e)
{
    Console.WriteLine($"- {e.Message}; started fewer than 20: {started < 20}");
}

static class Streams
{
    // Runs at most parallel operations at the same time (2 or more), and yields the results in the order of the source.
    public static async IAsyncEnumerable<TOut> SelectInOrderAsync<TIn, TOut>(
        this IEnumerable<TIn> source, int parallel, Func<TIn, CancellationToken, Task<TOut>> work, [EnumeratorCancellation] CancellationToken token = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(parallel, 2);
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
        Channel<Task<TOut>> line = Channel.CreateBounded<Task<TOut>>(parallel - 1);          // the consumer holds one more
        Task starting = StartAllAsync();
        try
        {
            await foreach (Task<TOut> next in line.Reader.ReadAllAsync(stop.Token))
            {
                yield return await next;                       // the others go on running while this one is awaited
            }
        }
        finally
        {
            stop.Cancel();
            await starting.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            while (line.Reader.TryRead(out Task<TOut>? left))  // nothing is left running
            {
                await ((Task)left).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
            }
        }

        async Task StartAllAsync()
        {
            try
            {
                foreach (TIn item in source)
                {
                    await line.Writer.WaitToWriteAsync(stop.Token);                          // first a place, then the work
                    line.Writer.TryWrite(work(item, stop.Token));
                }
                line.Writer.Complete();
            }
            catch (Exception e)
            {
                line.Writer.Complete(e);                       // the source has failed, or somebody has canceled
            }
        }
    }
}
