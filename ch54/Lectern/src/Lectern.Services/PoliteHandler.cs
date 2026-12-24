namespace Lectern.Services;

// Keeps a distance between the beginnings of two requests, however many callers there are.
public sealed class PoliteHandler(TimeProvider clock, TimeSpan distance) : DelegatingHandler
{
    private readonly SemaphoreSlim turn = new(1);
    private long? last;                                                       // the timestamp of the last beginning, used only by whose turn it is

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        await turn.WaitAsync(cancellationToken);
        try
        {
            if (last is long timestamp && distance - clock.GetElapsedTime(timestamp) is var wait && wait > TimeSpan.Zero)
            {
                await Task.Delay(wait, clock, cancellationToken);
            }
            last = clock.GetTimestamp();
        }
        finally
        {
            turn.Release();
        }
        return await base.SendAsync(request, cancellationToken);                          // outside: the next one waits for the distance, not for this answer
    }
}
