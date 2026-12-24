// Challenge 40: in order for each key, at the same time for different keys
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading.Channels;

var done = new ConcurrentQueue<(string Account, int Number)>();
int running = 0, highest = 0;
var gate = new Lock();
var watch = Stopwatch.StartNew();
await using (var payments = new KeyedProcessor<string, (string Account, int Number)>(
    lanes: 8, capacity: 10, p => p.Account, async (payment, token) =>
    {
        lock (gate)
        {
            highest = Math.Max(highest, ++running);
        }
        await Task.Delay(10, token);
        done.Enqueue(payment);
        lock (gate)
        {
            running--;
        }
    }))
{
    for (int n = 1; n <= 20; n++)
    {
        for (int account = 1; account <= 20; account++)
        {
            await payments.PostAsync(($"RO{account:00}", n));
        }
    }
    await payments.CompleteAsync();
}
bool ordered = done.GroupBy(p => p.Account).All(a => a.Select(p => p.Number).SequenceEqual(Enumerable.Range(1, 20)));
Console.WriteLine($"payments: {done.Count}, in order for each account: {ordered}");
Console.WriteLine($"several at a time: {highest > 1}, never more than 8: {highest <= 8}, faster than one after another: {watch.ElapsedMilliseconds < 400 * 10}");

// One payment fails: the processor ends, and whoever posts or waits learns the reason
await using var failing = new KeyedProcessor<string, (string Account, int Number)>(
    4, 2, p => p.Account, (p, token) => p.Number == 30 ? throw new InvalidOperationException("payment 30 is not valid") : Task.CompletedTask);
int posted = 0;
try
{
    for (int n = 1; n <= 100_000; n++)
    {
        await failing.PostAsync(($"RO{n % 7}", n));
        posted++;
    }
    await failing.CompleteAsync();
}
catch (ChannelClosedException e)
{
    Console.WriteLine($"posting ended early: {posted < 100_000}, reason: {e.InnerException?.Message}");
}

sealed class KeyedProcessor<TKey, TItem> : IAsyncDisposable where TKey : notnull
{
    private readonly CancellationTokenSource stop = new();
    private readonly Channel<TItem>[] lanes;
    private readonly Func<TItem, TKey> keyOf;
    private readonly Task working;
    private bool disposed;

    public KeyedProcessor(int lanes, int capacity, Func<TItem, TKey> keyOf, Func<TItem, CancellationToken, Task> work)
    {
        this.keyOf = keyOf;
        this.lanes = [.. Enumerable.Range(0, lanes).Select(_ => Channel.CreateBounded<TItem>(new BoundedChannelOptions(capacity) { SingleReader = true }))];
        working = Task.WhenAll(this.lanes.Select(lane => Task.Run(() => WorkAsync(lane.Reader, work))));
    }

    // Elements with the same key always go to the same lane, and a lane has one worker.
    public ValueTask PostAsync(TItem item, CancellationToken token = default)
    {
        int lane = (int)((uint)keyOf(item).GetHashCode() % (uint)lanes.Length);
        return lanes[lane].Writer.WriteAsync(item, token);
    }

    // No new elements; ends when all the old ones have been processed, or throws the first failure.
    public Task CompleteAsync()
    {
        foreach (Channel<TItem> lane in lanes)
        {
            lane.Writer.TryComplete();
        }
        return working;
    }

    private async Task WorkAsync(ChannelReader<TItem> lane, Func<TItem, CancellationToken, Task> work)
    {
        try
        {
            await foreach (TItem item in lane.ReadAllAsync(stop.Token))
            {
                await work(item, stop.Token);
            }
        }
        catch (Exception e)
        {
            foreach (Channel<TItem> other in lanes)
            {
                other.Writer.TryComplete(e);                   // writers that wait for a place are set free
            }
            stop.Cancel();
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (disposed)
        {
            return;
        }
        disposed = true;
        stop.Cancel();                                         // has no effect if everything has been processed
        await CompleteAsync().ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        stop.Dispose();
    }
}
