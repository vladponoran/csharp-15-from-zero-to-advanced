// Listing 43.32: a task for every day at nine, through the night in which the clocks change
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
using System.Globalization;
using Microsoft.Extensions.Time.Testing;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest");
await TryAsync("every 24 hours", EveryDayWrongAsync);
await TryAsync("every day at nine", EveryDayAsync);

async Task TryAsync(string name, Func<TimeProvider, Action, CancellationToken, Task> run)
{
    var clock = new FakeTimeProvider(new DateTimeOffset(2027, 3, 26, 5, 0, 0, TimeSpan.Zero));
    clock.SetLocalTimeZone(zone);
    using var stop = new CancellationTokenSource();
    var log = new List<string>();
    Task running = run(clock, () => log.Add($"{clock.GetLocalNow():ddd HH:mm}"), stop.Token);
    for (int i = 0; i < 4 * 24 * 4; i++)                            // four days in steps of a quarter of an hour
    {
        clock.Advance(TimeSpan.FromMinutes(15));
    }
    stop.Cancel();
    await running.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
    Console.WriteLine($"{name,-18}{string.Join(", ", log)}");
}

static async Task EveryDayWrongAsync(TimeProvider clock, Action work, CancellationToken token)
{
    await Task.Delay(TimeSpan.FromHours(2), clock, token);          // it is seven: the first time in two hours
    using var timer = new PeriodicTimer(TimeSpan.FromDays(1), clock);
    do
    {
        work();
    }
    while (await timer.WaitForNextTickAsync(token));
}

static async Task EveryDayAsync(TimeProvider clock, Action work, CancellationToken token)
{
    DateOnly day = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
    while (true)
    {
        DateTime wall = day.ToDateTime(new TimeOnly(9, 0));
        var next = new DateTimeOffset(wall, clock.LocalTimeZone.GetUtcOffset(wall));
        while (next - clock.GetUtcNow() is var left && left > TimeSpan.Zero)
        {
            await Task.Delay(left < TimeSpan.FromHours(1) ? left : TimeSpan.FromHours(1), clock, token);     // looks at the clock again and again
        }
        work();
        day = day.AddDays(1);
    }
}
