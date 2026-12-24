using System.Collections.Immutable;
using System.Runtime.ExceptionServices;
using System.Threading.Channels;

namespace Lectern.Services;

// The copy has its number and stands in the library. If the title was new, it is there as well.
public sealed record Arrived(ImmutableArray<Event> Events);

// What has become of a scan: it is done, or somebody has to do something, and the case says what.
public union Outcome(Arrived, Incomplete, NotKnown, NoAnswer);

public sealed record News(Ean Ean, Outcome Outcome);

// New books come in as fast as somebody can scan them. Several workers ask the service, and the desk gets the answers one after the other.
public sealed class Intake : IAsyncDisposable
{
    private readonly Channel<Ean> scans = Channel.CreateBounded<Ean>(500);
    private readonly Channel<News> news = Channel.CreateUnbounded<News>();      // not bounded: see the text
    private readonly CancellationTokenSource closing = new();
    private readonly FrontDesk desk;
    private readonly ITitleSource source;
    private readonly Task working;

    public Intake(FrontDesk desk, ITitleSource source, int workers)
    {
        (this.desk, this.source) = (desk, source);
        working = Task.Run(() => RunAsync(workers));
    }

    // For every scan that was accepted by ScanAsync with null, there is exactly one piece of news, in the order in which they are ready.
    public ChannelReader<News> News => news.Reader;

    // One more copy. If the title is known, it is there at once. Otherwise the answer is null, and the rest will be in the news.
    public async Task<Arrived?> ScanAsync(Ean ean)
    {
        Arrived? arrived = await desk.AskAsync(desk => AddKnown(desk, ean));
        if (arrived is null)
        {
            try
            {
                await scans.Writer.WriteAsync(ean);                             // waits if the channel is full
            }
            catch (ChannelClosedException e) when (e.InnerException is not null)
            {
                ExceptionDispatchInfo.Throw(e.InnerException);                  // the reason why a worker has closed it, for example a full disk
            }
        }
        return arrived;
    }

    // No more scans, and nobody waits for the internet any more. What has no answer yet becomes a NoAnswer.
    public async Task StopAsync()
    {
        scans.Writer.TryComplete();
        await closing.CancelAsync();
        await working;
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync().ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        closing.Dispose();
    }

    private async Task RunAsync(int workers)
    {
        try
        {
            await Task.WhenAll(Enumerable.Range(0, workers).Select(_ => WorkAsync()));
            news.Writer.Complete();
        }
        catch (Exception e)
        {
            news.Writer.Complete(e);
            throw;
        }
    }

    private async Task WorkAsync()
    {
        try
        {
            await foreach (Ean ean in scans.Reader.ReadAllAsync())              // without a token: every scan gets its piece of news
            {
                news.Writer.TryWrite(new News(ean, await ReceiveAsync(ean, closing.Token)));
            }
        }
        catch (Exception e)
        {
            scans.Writer.TryComplete(e);                                        // otherwise the other workers would wait forever
            throw;
        }
    }

    private async Task<Outcome> ReceiveAsync(Ean ean, CancellationToken token)
    {
        try
        {
            token.ThrowIfCancellationRequested();
            if (await desk.AskAsync(desk => AddKnown(desk, ean)) is Arrived arrived)
            {
                return arrived;                                                 // somebody has added the title since the scan
            }
            return await source.FindAsync(ean, token) switch
            {
                Book book => await desk.AskAsync(desk => Add(desk, book)),
                Incomplete incomplete => incomplete,
                NotKnown notKnown => notKnown,
                NoAnswer noAnswer => noAnswer,
            };
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return new NoAnswer("the program was closed");
        }
    }

    // These two run at the desk. Nobody can get in between the question and the commands.
    private static Arrived? AddKnown(Desk desk, Ean ean) =>
        desk.Library.Titles.ContainsKey(ean) ? new Arrived(Accept(desk, new AddCopy(ean))) : null;

    private static Arrived Add(Desk desk, Book book) =>
        AddKnown(desk, book.Ean) ?? new Arrived([.. Accept(desk, new AddTitle(book)), .. Accept(desk, new AddCopy(book.Ean))]);

    private static ImmutableArray<Event> Accept(Desk desk, Command command) => desk.Handle(command) switch
    {
        Accepted(var events) => events,
        Refusal refusal => throw new InvalidOperationException($"{command} was refused: {refusal}"),      // no rule does this
    };
}
