using System.Threading.Channels;

namespace Lectern.Services;

// Everybody who wants something from the desk stands in this line. One flow serves them, one after the other.
public sealed class FrontDesk : IAsyncDisposable
{
    private readonly Channel<Job> line = Channel.CreateUnbounded<Job>(new UnboundedChannelOptions { SingleReader = true });
    private readonly Task serving;

    // From now on, the desk belongs to this object, and nobody else may use it.
    public FrontDesk(Desk desk) => serving = Task.Run(() => ServeAsync(desk));

    // The work must return something finished, and not a query that would look at the desk later.
    public async Task<T> AskAsync<T>(Func<Desk, T> work)
    {
        var job = new Job<T>(work);
        if (!line.Writer.TryWrite(job))
        {
            await line.Reader.Completion;                                       // throws the exception that has ended the work
            throw new InvalidOperationException("the desk is closed");
        }
        return await job.Answer;
    }

    // Serves everybody who already stands in the line, and nobody after them.
    public async ValueTask DisposeAsync()
    {
        line.Writer.TryComplete();
        await serving.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);    // whoever has asked, has got the exception
    }

    private async Task ServeAsync(Desk desk)
    {
        try
        {
            await foreach (Job job in line.Reader.ReadAllAsync())
            {
                job.Do(desk);
            }
        }
        catch (Exception e)                                                     // nobody knows how the desk is now, so the work ends for all of them
        {
            line.Writer.TryComplete(e);
            while (line.Reader.TryRead(out Job? job))
            {
                job.Fail(e);
            }
            throw;
        }
    }

    private abstract class Job
    {
        public abstract void Do(Desk desk);
        public abstract void Fail(Exception e);
    }

    private sealed class Job<T>(Func<Desk, T> work) : Job
    {
        private readonly TaskCompletionSource<T> answer = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task<T> Answer => answer.Task;

        public override void Do(Desk desk)
        {
            try
            {
                answer.SetResult(work(desk));
            }
            catch (Exception e)
            {
                answer.SetException(e);
                throw;
            }
        }

        public override void Fail(Exception e) => answer.SetException(e);
    }
}
