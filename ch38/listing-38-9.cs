// Listing 38.9: a time limit, and the difference between "too slow" and "no longer wanted"
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

using (var limit = new CancellationTokenSource(TimeSpan.FromMilliseconds(100)))    // cancels itself
{
    var watch = Stopwatch.StartNew();
    try
    {
        await DownloadAsync(5_000, limit.Token);
    }
    catch (OperationCanceledException e)
    {
        Console.WriteLine($"{e.GetType().Name} after about {About(watch)} ms: {e.Message}");
    }
}

using var user = new CancellationTokenSource();
Console.WriteLine(await TryAsync(10, user.Token));
Console.WriteLine(await TryAsync(5_000, user.Token));
user.CancelAfter(50);                                          // the user presses a button after 50 ms
Console.WriteLine(await TryAsync(5_000, user.Token));

static async Task<string> TryAsync(int milliseconds, CancellationToken token)
{
    try
    {
        return await DownloadWithLimitAsync(milliseconds, TimeSpan.FromSeconds(0.2), token);
    }
    catch (TimeoutException e)
    {
        return $"timeout:  {e.Message}";
    }
    catch (OperationCanceledException)
    {
        return "canceled: the caller asked for it";
    }
}

static async Task<string> DownloadWithLimitAsync(int milliseconds, TimeSpan limit, CancellationToken token)
{
    using var stop = CancellationTokenSource.CreateLinkedTokenSource(token);
    stop.CancelAfter(limit);
    try
    {
        return await DownloadAsync(milliseconds, stop.Token);
    }
    catch (OperationCanceledException e) when (!token.IsCancellationRequested)     // not the caller, so the clock
    {
        throw new TimeoutException($"no answer within {limit.TotalSeconds} s", e);
    }
}

static async Task<string> DownloadAsync(int milliseconds, CancellationToken token)
{
    await Task.Delay(milliseconds, token);
    return "success:  the text";
}

static long About(Stopwatch watch) => (watch.ElapsedMilliseconds + 20) / 100 * 100;     // rounded
