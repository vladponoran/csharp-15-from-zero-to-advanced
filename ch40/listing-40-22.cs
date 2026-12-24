// Listing 40.22: batches that are full, or old enough
using System.Runtime.CompilerServices;
using System.Threading.Channels;

Channel<int> scans = Channel.CreateUnbounded<int>();
Task scanning = Task.Run(async () =>
{
    foreach (var (count, pause) in new[] { (7, 0), (2, 600), (1, 600) })
    {
        await Task.Delay(pause);
        for (int i = 0; i < count; i++)
        {
            scans.Writer.TryWrite(i);
        }
    }
    scans.Writer.Complete();
});
await foreach (List<int> batch in scans.Reader.BatchesAsync(3, TimeSpan.FromMilliseconds(200)))
{
    Console.WriteLine($"{batch.Count} in one go");
}
await scanning;

static class Batching
{
    // Collects up to size elements, but keeps none of them waiting for the others longer than patience.
    public static async IAsyncEnumerable<List<T>> BatchesAsync<T>(
        this ChannelReader<T> source, int size, TimeSpan patience, [EnumeratorCancellation] CancellationToken token = default)
    {
        while (await source.WaitToReadAsync(token))            // no batch has begun: here any wait is fine
        {
            var batch = new List<T>(size);
            using (var clock = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                clock.CancelAfter(patience);
                try
                {
                    do
                    {
                        while (batch.Count < size && source.TryRead(out T? item))
                        {
                            batch.Add(item);
                        }
                    }
                    while (batch.Count < size && await source.WaitToReadAsync(clock.Token));
                }
                catch (OperationCanceledException) when (!token.IsCancellationRequested)
                {
                    // the time is up: the batch goes out as it is
                }
            }
            if (batch.Count > 0)                               // another reader may have been faster
            {
                yield return batch;
            }
        }
    }
}
