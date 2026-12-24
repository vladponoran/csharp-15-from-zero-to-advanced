// Listing 43.27: what a TimeProvider can do
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

TimeProvider clock = TimeProvider.System;
Console.WriteLine($"now, in UTC: {(clock.GetUtcNow() - DateTimeOffset.UtcNow).Duration() < TimeSpan.FromSeconds(1)}, offset {clock.GetUtcNow().Offset}");
Console.WriteLine($"local time zone: {clock.LocalTimeZone.Equals(TimeZoneInfo.Local)}, offset of GetLocalNow: {clock.GetLocalNow().Offset == TimeZoneInfo.Local.GetUtcOffset(clock.GetLocalNow())}");

long begin = clock.GetTimestamp();
await Task.Delay(TimeSpan.FromMilliseconds(100), clock);
Console.WriteLine($"elapsed time: {clock.GetElapsedTime(begin).TotalMilliseconds is > 90 and < 1_000}");

int calls = 0;
using var third = new ManualResetEventSlim();
using (ITimer timer = clock.CreateTimer(Tick, third, dueTime: TimeSpan.Zero, period: TimeSpan.FromMilliseconds(20)))
{
    third.Wait();
    timer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);         // stops it
}
Console.WriteLine($"the timer has called at least three times: {Volatile.Read(ref calls) >= 3}");

// A clock of our own: only what is needed is replaced
TimeProvider desk = new FixedClock(new(2027, 3, 28, 0, 30, 0, TimeSpan.Zero), "Europe/Bucharest");
Console.WriteLine($"{desk.GetUtcNow():O}, at the desk {desk.GetLocalNow():yyyy-MM-dd HH:mm zzz}");

void Tick(object? state)                                                      // runs on a thread of the pool
{
    if (Interlocked.Increment(ref calls) == 3)
    {
        ((ManualResetEventSlim)state!).Set();
    }
}

sealed class FixedClock(DateTimeOffset now, string zone) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
    public override TimeZoneInfo LocalTimeZone { get; } = TimeZoneInfo.FindSystemTimeZoneById(zone);
}
