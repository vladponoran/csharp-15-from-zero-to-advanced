// Listing 40.19: a pipeline whose stages end together
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading.Channels;

Console.WriteLine($"everything in order: {await ImportAsync(pages: 100, brokenPage: 0)}");
Console.WriteLine($"a broken page:       {await ImportAsync(pages: 1_000_000, brokenPage: 5)}");
using var limit = new CancellationTokenSource(100);
Console.WriteLine($"canceled:            {await ImportAsync(pages: 1_000_000, brokenPage: 0, limit.Token)}");

static async Task<string> ImportAsync(int pages, int brokenPage, CancellationToken token = default)
{
    int stored = 0;
    bool closed = false;
    try
    {
        var pipeline = new Pipeline(capacity: 2, token);
        ChannelReader<int> scanned = pipeline.From(ScanAsync(pages, () => closed = true));
        ChannelReader<string> read = pipeline.Stage(scanned, async (n, token) =>
        {
            await Task.Delay(1, token);
            return n == brokenPage ? throw new FormatException($"page {n} cannot be read") : $"text of page {n}";
        });
        await pipeline.RunAsync(read, (text, token) =>
        {
            stored++;
            return Task.CompletedTask;
        });
        return $"stored {stored}, scanner closed: {closed}";
    }
    catch (Exception e)
    {
        return $"{e.GetType().Name}, stored all: {stored == pages}, scanner closed: {closed}";
    }
}

static async IAsyncEnumerable<int> ScanAsync(int pages, Action close, [EnumeratorCancellation] CancellationToken token = default)
{
    try
    {
        for (int n = 1; n <= pages; n++)
        {
            await Task.Yield();
            yield return n;
        }
    }
    finally
    {
        close();
    }
}

// Stages that run at the same time, connected by bounded channels. If one fails, all of them end.
sealed class Pipeline(int capacity, CancellationToken token = default)
{
    private readonly CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(token);
    private readonly List<Task> stages = [];
    private Exception? failure;                                // the first one

    public ChannelReader<T> From<T>(IAsyncEnumerable<T> source) =>
        Start<T>(async (output, token) =>
        {
            await foreach (T item in source.WithCancellation(token))
            {
                await output.WriteAsync(item, token);
            }
        });

    public ChannelReader<TOut> Stage<TIn, TOut>(ChannelReader<TIn> input, Func<TIn, CancellationToken, Task<TOut>> work) =>
        Start<TOut>(async (output, token) =>
        {
            await foreach (TIn item in input.ReadAllAsync(token))
            {
                await output.WriteAsync(await work(item, token), token);
            }
        });

    // The last stage. Ends when all the stages have ended, and throws the first failure.
    public async Task RunAsync<T>(ChannelReader<T> input, Func<T, CancellationToken, Task> work)
    {
        try
        {
            await foreach (T item in input.ReadAllAsync(stop.Token))
            {
                await work(item, stop.Token);
            }
        }
        catch (Exception e)
        {
            Fail(e);
        }
        await Task.WhenAll(stages);                            // these tasks never fail: their errors are in the field
        stop.Dispose();
        if (failure is not null)
        {
            ExceptionDispatchInfo.Throw(failure);
        }
    }

    private ChannelReader<T> Start<T>(Func<ChannelWriter<T>, CancellationToken, Task> body)
    {
        Channel<T> output = Channel.CreateBounded<T>(capacity);
        stages.Add(Task.Run(async () =>
        {
            try
            {
                await body(output.Writer, stop.Token);
                output.Writer.Complete();
            }
            catch (Exception e)
            {
                Fail(e);
                output.Writer.Complete(e);
            }
        }));
        return output.Reader;
    }

    private void Fail(Exception e)
    {
        Interlocked.CompareExchange(ref failure, e, null);     // only the first one is kept
        stop.Cancel();                                         // and all the others are asked to end
    }
}
