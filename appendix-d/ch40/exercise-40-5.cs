// Exercise 40.5: an indexer that ends, reports its failures, and limits its queue
using System.Runtime.ExceptionServices;
using System.Threading.Channels;

string[] files = [.. Enumerable.Range(1, 200).Select(n => $"page{n}")];

IReadOnlyDictionary<string, int> index = await Indexer.RunAsync(files, async (file, token) =>
{
    await Task.Delay(1, token);
    return file.Length;
});
Console.WriteLine($"indexed {index.Count}, sum {index.Values.Sum()}");

try
{
    await Indexer.RunAsync(files, (file, token) => file == "page50" ? throw new IOException($"{file} is damaged") : Task.FromResult(1));
}
catch (IOException e)
{
    Console.WriteLine($"failed: {e.Message}");
}

using var limit = new CancellationTokenSource(100);
try
{
    await Indexer.RunAsync(files, async (file, token) => { await Task.Delay(60_000, token); return 1; }, limit.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("canceled");
}

static class Indexer
{
    private const int Workers = 4;

    public static async Task<IReadOnlyDictionary<string, int>> RunAsync(
        IEnumerable<string> files, Func<string, CancellationToken, Task<int>> readAsync, CancellationToken token = default)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
        Channel<string> names = Channel.CreateBounded<string>(2 * Workers);
        Channel<(string File, int Size)> sizes = Channel.CreateBounded<(string, int)>(2 * Workers);

        Task naming = GuardAsync(async () =>
        {
            foreach (string file in files)
            {
                await names.Writer.WriteAsync(file, stop.Token);
            }
            names.Writer.Complete();
        });
        Task reading = GuardAsync(async () =>
        {
            await Task.WhenAll(Enumerable.Range(0, Workers).Select(_ => GuardAsync(async () =>
            {
                await foreach (string file in names.Reader.ReadAllAsync(stop.Token))
                {
                    await sizes.Writer.WriteAsync((file, await readAsync(file, stop.Token)), stop.Token);
                }
            })));
            sizes.Writer.Complete();
        });
        var index = new Dictionary<string, int>();             // belongs to this flow alone
        Task collecting = GuardAsync(async () =>
        {
            await foreach (var (file, size) in sizes.Reader.ReadAllAsync(stop.Token))
            {
                index.Add(file, size);
            }
        });

        Task all = Task.WhenAll(naming, reading, collecting);
        await all.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        token.ThrowIfCancellationRequested();
        if (all.IsFaulted)                                     // the real failures, not the cancellations that they caused
        {
            ExceptionDispatchInfo.Throw(all.Exception.InnerExceptions[0]);
        }
        return index;

        async Task GuardAsync(Func<Task> work)
        {
            try
            {
                await work();
            }
            catch
            {
                stop.Cancel();                                 // the others must not wait for a stage that has ended
                throw;
            }
        }
    }
}
