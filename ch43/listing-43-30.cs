// Listing 43.30: hours of retries in an instant
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
using System.Diagnostics;
using System.Globalization;
using Microsoft.Extensions.Time.Testing;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

long begin = Stopwatch.GetTimestamp();
var clock = new FakeTimeProvider(new DateTimeOffset(2027, 1, 11, 18, 0, 0, TimeSpan.Zero));
int calls = 0;
Task<string> result = RetryAsync(() =>
{
    calls++;
    Console.WriteLine($"  {clock.GetUtcNow():ddd HH:mm}  attempt {calls}");
    return calls < 5 ? Task.FromException<string>(new IOException("the mail server does not answer")) : Task.FromResult("sent");
}, attempts: 6, firstPause: TimeSpan.FromHours(1), clock);

// The pauses should be 1, 2, 4 and 8 hours. The clock moves in small steps until the work is done
int steps = 0;
while (!result.IsCompleted && steps < 1_000)
{
    clock.Advance(TimeSpan.FromMinutes(10));
    steps++;
}
Console.WriteLine($"{await result} after {clock.GetUtcNow() - clock.Start} on the clock and {steps} steps");
Console.WriteLine($"less than two seconds of real time: {Stopwatch.GetElapsedTime(begin) < TimeSpan.FromSeconds(2)}");

static async Task<T> RetryAsync<T>(Func<Task<T>> work, int attempts, TimeSpan firstPause, TimeProvider clock, CancellationToken token = default)
{
    for (int attempt = 1; ; attempt++)
    {
        try
        {
            return await work();
        }
        catch (IOException) when (attempt < attempts)
        {
            await Task.Delay(firstPause * (1 << (attempt - 1)), clock, token);
        }
    }
}
