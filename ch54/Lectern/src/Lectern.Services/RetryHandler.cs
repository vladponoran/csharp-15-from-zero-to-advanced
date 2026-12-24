using System.Net;

namespace Lectern.Services;

// Tries again when a failure is probably a passing one.
// The pauses are 1, 2, 4, ... seconds, each multiplied by a random number from 0.5 to 1.
public sealed class RetryHandler(TimeProvider clock, Func<double>? random = null, int maxAttempts = 4) : DelegatingHandler
{
    private static readonly TimeSpan firstPause = TimeSpan.FromSeconds(1), longestPause = TimeSpan.FromSeconds(30);
    private readonly Func<double> random = random ?? Random.Shared.NextDouble;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        for (int attempt = 1; ; attempt++)
        {
            bool last = attempt == maxAttempts || !MayBeRepeated(request.Method);
            TimeSpan pause = firstPause * Math.Pow(2, attempt - 1) * (0.5 + random() / 2);
            try
            {
                HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
                TimeSpan? wish = response.Headers.RetryAfter switch
                {
                    { Delta: TimeSpan span } => span,
                    { Date: DateTimeOffset date } => date - clock.GetUtcNow(),
                    _ => null,
                };
                if (last || !IsPassing(response.StatusCode) || wish > longestPause)
                {
                    return response;
                }
                pause = wish > pause ? wish.Value : pause;         // the server knows best when to come back
                response.Dispose();
            }
            catch (HttpRequestException e) when (!last && e.HttpRequestError != HttpRequestError.SecureConnectionError)
            {
                // no answer at all: the same pause. Only a refused certificate will not get better
            }
            await Task.Delay(pause < longestPause ? pause : longestPause, clock, cancellationToken);
        }
    }

    // Methods for which twice means the same as once
    private static bool MayBeRepeated(HttpMethod method) =>
        method == HttpMethod.Get || method == HttpMethod.Head || method == HttpMethod.Put || method == HttpMethod.Delete || method == HttpMethod.Options;

    private static bool IsPassing(HttpStatusCode status) => status is
        HttpStatusCode.RequestTimeout or HttpStatusCode.TooManyRequests or HttpStatusCode.InternalServerError
        or HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout;
}

// Gives the rest of the chain a limited time to begin with an answer
public sealed class LimitHandler(TimeProvider clock, TimeSpan limit) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var end = new CancellationTokenSource(limit, clock);
        using var either = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, end.Token);
        try
        {
            return await base.SendAsync(request, either.Token);
        }
        catch (OperationCanceledException e) when (!cancellationToken.IsCancellationRequested)
        {
            throw new HttpRequestException($"no answer within {limit.TotalSeconds} s", new TimeoutException(e.Message, e));
        }
    }
}
