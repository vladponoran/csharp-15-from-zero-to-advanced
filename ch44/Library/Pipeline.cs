using System.Runtime.ExceptionServices;
using System.Threading.Channels;

namespace Library;

// Stages that run at the same time, connected by bounded channels. If one fails, or the caller gives up, all of them end.
// Built with From, Stage and Batch; nothing is finished before RunAsync, the last stage, has been awaited.
public sealed class Pipeline(int capacity, CancellationToken token = default)
{
    private readonly CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(token);
    private readonly List<Task> stages = [];
    private Exception? failure;                                               // the first one

    public ChannelReader<T> From<T>(IAsyncEnumerable<T> source) =>
        Start<T>(1, async (output, token) =>
        {
            await foreach (T item in source.WithCancellation(token))
            {
                await output.WriteAsync(item, token);
            }
        });

    // With more than one worker, the results come in the order in which they are ready.
    public ChannelReader<TOut> Stage<TIn, TOut>(ChannelReader<TIn> input, int workers, Func<TIn, CancellationToken, Task<TOut>> work) =>
        Start<TOut>(workers, async (output, token) =>
        {
            await foreach (TIn item in input.ReadAllAsync(token))
            {
                await output.WriteAsync(await work(item, token), token);
            }
        });

    // Groups of size elements; the last one may be smaller.
    public ChannelReader<List<T>> Batch<T>(ChannelReader<T> input, int size) =>
        Start<List<T>>(1, async (output, token) =>
        {
            var batch = new List<T>(size);
            await foreach (T item in input.ReadAllAsync(token))
            {
                batch.Add(item);
                if (batch.Count == size)
                {
                    await output.WriteAsync(batch, token);                    // the next stage owns the list from now on
                    batch = new List<T>(size);
                }
            }
            if (batch.Count > 0)
            {
                await output.WriteAsync(batch, token);
            }
        });

    // Ends when all the stages have ended, and throws the first failure.
    public async Task RunAsync<T>(ChannelReader<T> input, Action<T> work)
    {
        try
        {
            await foreach (T item in input.ReadAllAsync(stop.Token))
            {
                stop.Token.ThrowIfCancellationRequested();                    // elements that are already waiting are not processed
                work(item);
            }
        }
        catch (Exception e)
        {
            Fail(e);
        }
        await Task.WhenAll(stages);                                           // these tasks never fail: their errors are in the field
        stop.Dispose();
        if (failure is not null)
        {
            ExceptionDispatchInfo.Throw(failure);
        }
    }

    private ChannelReader<T> Start<T>(int workers, Func<ChannelWriter<T>, CancellationToken, Task> body)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(workers);
        Channel<T> output = Channel.CreateBounded<T>(capacity);
        stages.Add(Task.Run(async () =>
        {
            await Task.WhenAll(Enumerable.Range(0, workers).Select(_ => WorkAsync()));
            output.Writer.Complete(failure);                                  // after the last worker; null if all is well
        }));
        return output.Reader;

        async Task WorkAsync()
        {
            try
            {
                await body(output.Writer, stop.Token);
            }
            catch (Exception e)
            {
                Fail(e);
            }
        }
    }

    private void Fail(Exception e)
    {
        Interlocked.CompareExchange(ref failure, e, null);                    // only the first one is kept
        stop.Cancel();                                                        // and all the others are asked to end
    }
}
