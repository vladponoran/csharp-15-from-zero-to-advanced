using System.Collections.Immutable;

namespace Library;

// Sends notices by mail without making the desk wait. Closing it ends every sending that is still in progress.
public sealed class MailRoom(Func<Member, string, CancellationToken, Task> sendAsync) : IAsyncDisposable
{
    private readonly CancellationTokenSource stop = new();
    private readonly List<(Member Member, Task Sending)> outbox = [];
    private bool closed;

    // An ordinary event handler: it starts the work, keeps the task and returns.
    public void OnActivity(object? sender, DeskEventArgs e)
    {
        ObjectDisposedException.ThrowIf(closed, this);
        outbox.Add((e.Member, sendAsync(e.Member, e.Message, stop.Token)));
    }

    // Gives the mails that are on their way a last chance, stops the rest, and reports what was not sent.
    public async Task<ImmutableArray<Problem>> CloseAsync(TimeSpan patience)
    {
        if (closed)
        {
            return [];
        }
        closed = true;
        stop.CancelAfter(patience);
        Task all = Task.WhenAll(outbox.Select(mail => mail.Sending));
        await all.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);   // first of all, every sending has to end
        stop.Dispose();

        var problems = ImmutableArray.CreateBuilder<Problem>();
        foreach (var (member, sending) in outbox)
        {
            try
            {
                await sending;
            }
            catch (IOException e)
            {
                problems.Add(new Problem($"no mail to {member.Name}: {e.Message}"));
            }
            catch (OperationCanceledException)
            {
                problems.Add(new Problem($"no mail to {member.Name}: the mail server is too slow"));
            }
        }
        return problems.ToImmutable();
    }

    // Nobody asked for a report: no patience, and the problems are not reported, but nothing is left running.
    public async ValueTask DisposeAsync() => await CloseAsync(TimeSpan.Zero);
}
