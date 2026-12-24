// Listing 43.28: a clock that is moved by hand
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
using System.Globalization;
using Microsoft.Extensions.Time.Testing;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var clock = new FakeTimeProvider(new DateTimeOffset(2027, 1, 11, 9, 0, 0, TimeSpan.Zero));
Console.WriteLine($"start: {clock.GetUtcNow():O}, zone {clock.LocalTimeZone.Id}, without an argument: {new FakeTimeProvider().GetUtcNow():O}");

var sessions = new Sessions(clock, idle: TimeSpan.FromMinutes(20), longest: TimeSpan.FromHours(8));
sessions.Begin("Ana");
Check("at once");
clock.Advance(TimeSpan.FromMinutes(19));
Check("after 19 minutes");                                          // the question counts as an activity
clock.Advance(TimeSpan.FromMinutes(20));
Check("after another 20");

sessions.Begin("Ana");
for (int i = 0; i < 33; i++)
{
    clock.Advance(TimeSpan.FromMinutes(15));
    if (!sessions.Touch("Ana"))
    {
        Console.WriteLine($"active every 15 minutes, and out after {TimeSpan.FromMinutes(15) * (i + 1)}");
        break;
    }
}

clock.SetUtcNow(new DateTimeOffset(2027, 2, 1, 0, 0, 0, TimeSpan.Zero));
Console.WriteLine($"set: {clock.GetUtcNow():O}");
try
{
    clock.SetUtcNow(new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero));
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"backwards: {e.GetType().Name}");
}

void Check(string when) => Console.WriteLine($"{when,-18}{(sessions.Touch("Ana") ? "still logged in" : "logged out")}");

// A reader at a computer of the library is logged out after some time without activity, and in any case after eight hours
sealed class Sessions(TimeProvider clock, TimeSpan idle, TimeSpan longest)
{
    private readonly Dictionary<string, (long Began, long LastSeen)> active = [];

    public void Begin(string name) => active[name] = (clock.GetTimestamp(), clock.GetTimestamp());

    public bool Touch(string name)
    {
        if (!active.TryGetValue(name, out var session))
        {
            return false;
        }
        if (clock.GetElapsedTime(session.LastSeen) >= idle || clock.GetElapsedTime(session.Began) >= longest)
        {
            active.Remove(name);
            return false;
        }
        active[name] = session with { LastSeen = clock.GetTimestamp() };
        return true;
    }
}
