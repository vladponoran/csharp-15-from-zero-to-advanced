// Listing 43.31: one large step, and a clock that stops at every timer
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
using System.Globalization;
using Microsoft.Extensions.Time.Testing;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

DateTimeOffset start = new(2027, 1, 11, 18, 0, 0, TimeSpan.Zero);

var fake = new FakeTimeProvider(start);
Task first = ThreePausesAsync("FakeTimeProvider", fake);
fake.Advance(TimeSpan.FromHours(10));                              // more than enough for 1 + 2 + 4 hours
Console.WriteLine($"  finished: {first.IsCompleted}");
fake.Advance(TimeSpan.FromHours(10));
fake.Advance(TimeSpan.FromHours(10));
Console.WriteLine($"  finished after two more steps: {first.IsCompleted}");

var manual = new ManualClock(start);
Task second = ThreePausesAsync("ManualClock", manual);
manual.Advance(TimeSpan.FromHours(10));
Console.WriteLine($"  finished: {second.IsCompleted}, now {manual.GetUtcNow():ddd HH:mm}, timers waiting: {manual.Waiting}");

static async Task ThreePausesAsync(string name, TimeProvider clock)
{
    Console.WriteLine(name);
    foreach (int hours in new[] { 1, 2, 4 })
    {
        await Task.Delay(TimeSpan.FromHours(hours), clock);
        Console.WriteLine($"  a pause of {hours} h ended at {clock.GetUtcNow():ddd HH:mm}");
    }
}

// Moves from one timer to the next, so that each of them sees the time for which it was set
sealed class ManualClock(DateTimeOffset start) : TimeProvider
{
    private readonly Lock gate = new();
    private readonly List<ManualTimer> timers = [];
    private DateTimeOffset now = start;

    public int Waiting { get { lock (gate) { return timers.Count; } } }

    public override DateTimeOffset GetUtcNow() { lock (gate) { return now; } }
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => GetUtcNow().Ticks;      // elapsed time follows the same clock
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = new ManualTimer(this, callback, state);
        timer.Change(dueTime, period);
        return timer;
    }

    public void Advance(TimeSpan span)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(span, TimeSpan.Zero);
        DateTimeOffset end = GetUtcNow() + span;
        while (true)
        {
            ManualTimer? next;
            lock (gate)
            {
                next = timers.Where(t => t.Due <= end).MinBy(t => t.Due);
                now = next is null ? end : next.Due > now ? next.Due : now;
                next?.Reschedule(now);
            }
            if (next is null)
            {
                return;
            }
            next.Call();                                           // outside the lock: it may create a new timer
        }
    }

    private sealed class ManualTimer(ManualClock clock, TimerCallback callback, object? state) : ITimer
    {
        private TimeSpan period;
        private bool disposed;

        public DateTimeOffset Due { get; private set; }

        public void Call() => callback(state);

        public void Reschedule(DateTimeOffset now)
        {
            if (period > TimeSpan.Zero)
            {
                Due = now + period;
            }
            else
            {
                clock.timers.Remove(this);
            }
        }

        public bool Change(TimeSpan dueTime, TimeSpan period)
        {
            lock (clock.gate)
            {
                if (disposed)
                {
                    return false;
                }
                clock.timers.Remove(this);
                this.period = period;
                if (dueTime != Timeout.InfiniteTimeSpan)
                {
                    Due = clock.now + dueTime;
                    clock.timers.Add(this);
                }
                return true;
            }
        }

        public void Dispose()
        {
            lock (clock.gate)
            {
                disposed = true;
                clock.timers.Remove(this);
            }
        }

        public ValueTask DisposeAsync()
        {
            Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
