// Exercise 43.4: a cache whose values get old
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
using Microsoft.Extensions.Time.Testing;

var clock = new FakeTimeProvider();
int questions = 0;
using var cache = new TimedCache<string, int>(isbn => { questions++; return isbn.Length * 100; }, TimeSpan.FromMinutes(10), clock);

Console.WriteLine($"first: {cache.Get("Dune")}, again: {cache.Get("Dune")}, questions: {questions}");
clock.Advance(TimeSpan.FromMinutes(10) - TimeSpan.FromTicks(1));
cache.Get("Dune");
Console.WriteLine($"one tick before the end: {questions}");
clock.Advance(TimeSpan.FromTicks(1));
cache.Get("Dune");
Console.WriteLine($"after ten minutes: {questions}");

cache.Get("Emma");
Console.WriteLine($"in the cache: {cache.Count}");
clock.Advance(TimeSpan.FromMinutes(5));
cache.Get("Kim");
for (int minute = 1; minute <= 10; minute++)
{
    clock.Advance(TimeSpan.FromMinutes(1));
    if (minute is 4 or 5 or 9 or 10)
    {
        Console.WriteLine($"  {minute} minutes later: {cache.Count}");
    }
}

// A value is asked for once and is valid for a certain time. A timer removes what is too old, so that nothing stays for ever
sealed class TimedCache<TKey, TValue> : IDisposable where TKey : notnull
{
    private readonly Lock gate = new();
    private readonly Dictionary<TKey, (TValue Value, long Created)> values = [];
    private readonly Func<TKey, TValue> source;
    private readonly TimeSpan lifetime;
    private readonly TimeProvider clock;
    private readonly ITimer cleaning;

    public TimedCache(Func<TKey, TValue> source, TimeSpan lifetime, TimeProvider clock)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(lifetime, TimeSpan.Zero);
        (this.source, this.lifetime, this.clock) = (source, lifetime, clock);
        TimeSpan pause = TimeSpan.FromMinutes(1);
        cleaning = clock.CreateTimer(_ => Clean(), null, pause, pause);
    }

    public int Count { get { lock (gate) { return values.Count; } } }

    public TValue Get(TKey key)
    {
        lock (gate)                                                // simple: all keys wait while one value is being fetched
        {
            if (values.TryGetValue(key, out var found) && IsFresh(found.Created))
            {
                return found.Value;
            }
            TValue value = source(key);
            values[key] = (value, clock.GetTimestamp());
            return value;
        }
    }

    public void Dispose() => cleaning.Dispose();

    // A timestamp and not the time of day: a correction of the clock makes no value younger or older
    private bool IsFresh(long created) => clock.GetElapsedTime(created) < lifetime;

    private void Clean()
    {
        lock (gate)
        {
            foreach (TKey key in values.Where(v => !IsFresh(v.Value.Created)).Select(v => v.Key).ToList())
            {
                values.Remove(key);
            }
        }
    }
}
