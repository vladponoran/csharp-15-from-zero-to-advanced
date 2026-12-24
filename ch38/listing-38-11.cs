// Listing 38.11: a limit for each attempt, and one for everything
using System.Diagnostics;

var watch = Stopwatch.StartNew();
Console.WriteLine($"answer: {await RetryAsync(AskAsync, TimeSpan.FromMilliseconds(200), TimeSpan.FromSeconds(5))}, after about {About(watch)} ms");

watch.Restart();
try
{
    await RetryAsync((_, token) => AskAsync(1, token), TimeSpan.FromMilliseconds(200), TimeSpan.FromMilliseconds(600));
}
catch (TimeoutException e)
{
    Console.WriteLine($"{e.Message}, after about {About(watch)} ms");
}

static async Task<T> RetryAsync<T>(Func<int, CancellationToken, Task<T>> job, TimeSpan perAttempt, TimeSpan total, CancellationToken token = default)
{
    using var all = CancellationTokenSource.CreateLinkedTokenSource(token);        // the caller, or the total time
    all.CancelAfter(total);
    try
    {
        for (int attempt = 1; ; attempt++)
        {
            using var one = CancellationTokenSource.CreateLinkedTokenSource(all.Token);        // ...or the time of this attempt
            one.CancelAfter(perAttempt);
            try
            {
                return await job(attempt, one.Token);
            }
            catch (OperationCanceledException) when (!all.IsCancellationRequested)
            {
                Console.WriteLine($"  attempt {attempt}: no answer in time");
            }
            await Task.Delay(50, all.Token);                   // the pause obeys the total limit too
        }
    }
    catch (OperationCanceledException e) when (!token.IsCancellationRequested)
    {
        throw new TimeoutException($"no success within {total.TotalMilliseconds} ms", e);
    }
}

// The first two attempts never get an answer
static async Task<string> AskAsync(int attempt, CancellationToken token)
{
    await Task.Delay(attempt < 3 ? Timeout.Infinite : 100, token);
    return $"attempt {attempt} succeeded";
}

static long About(Stopwatch watch) => (watch.ElapsedMilliseconds + 20) / 100 * 100;     // rounded
