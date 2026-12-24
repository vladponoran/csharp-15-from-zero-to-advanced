// Challenge 43: a timetable that lets a year pass in an instant
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
using System.Diagnostics;
using System.Globalization;
using Microsoft.Extensions.Time.Testing;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

TimeZoneInfo bucharest = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest"), newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
DateTimeOffset start = new(2026, 12, 31, 22, 0, 0, TimeSpan.Zero);                             // midnight in Bucharest, the beginning of 2027
var clock = new FakeTimeProvider(start);
var log = new List<(string Job, DateTimeOffset At)>();

var timetable = new Timetable(clock);
Add("reminders", new Daily(new(9, 0)), bucharest);
Add("backup", new Daily(new(3, 30)), bucharest);                                                // skipped once in spring, twice there in autumn
Add("newsletter", new Weekly(DayOfWeek.Friday, new(12, 0)), newYork);
Add("invoices", new Monthly(31, new(8, 0)), bucharest);
timetable.Add("broken", new Weekly(DayOfWeek.Monday, new(10, 0)), bucharest, () => throw new IOException("no paper"));

using var stop = new CancellationTokenSource();
long begin = Stopwatch.GetTimestamp();
Task running = timetable.RunAsync(stop.Token);
while (clock.GetUtcNow() < start.AddDays(365))
{
    clock.Advance(TimeSpan.FromMinutes(30));
}
stop.Cancel();
await running.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);

Console.WriteLine($"a year in less than five seconds: {Stopwatch.GetElapsedTime(begin) < TimeSpan.FromSeconds(5)}, the timetable is {running.Status}");
foreach (var job in log.GroupBy(entry => entry.Job))
{
    TimeZoneInfo zone = job.Key == "newsletter" ? newYork : bucharest;
    var times = job.CountBy(e => $"{TimeZoneInfo.ConvertTime(e.At, zone):HH:mm}").OrderBy(t => t.Key).Select(t => $"{t.Value} x {t.Key}");
    Console.WriteLine($"{job.Key,-11}{job.Count()} times: {string.Join(", ", times)}; in UTC {string.Join(", ", job.CountBy(e => $"{e.At:HH:mm}").OrderBy(t => t.Key).Select(t => $"{t.Value} x {t.Key}"))}");
}
Console.WriteLine($"invoices: {string.Join(", ", log.Where(e => e.Job == "invoices").Select(e => $"{e.At:dd MMM}"))}");
Console.WriteLine($"backup around the changes: {string.Join(", ", log.Where(e => e.Job == "backup" && e.At is { Month: 3, Day: >= 27 and <= 29 } or { Month: 10, Day: >= 30 }).Select(e => $"{TimeZoneInfo.ConvertTime(e.At, bucharest):dd MMM HH:mm zzz}"))}");
Console.WriteLine($"in the right order: {log.Zip(log.Skip(1)).All(pair => pair.First.At <= pair.Second.At)}, failures: {timetable.Failures.Count}, the last one: {timetable.Failures[^1].Message}");

void Add(string name, Schedule schedule, TimeZoneInfo zone) => timetable.Add(name, schedule, zone, () => log.Add((name, clock.GetUtcNow())));

// When something happens, in the words of a person: days and a time on the wall
closed record Schedule(TimeOnly Time);
sealed record Daily(TimeOnly Time) : Schedule(Time);
sealed record Weekly(DayOfWeek Day, TimeOnly Time) : Schedule(Time);
sealed record Monthly(int Day, TimeOnly Time) : Schedule(Time);    // the last day, if the month is shorter

sealed class Timetable(TimeProvider clock)
{
    private sealed record Job(string Name, Schedule Schedule, TimeZoneInfo Zone, Action Work);

    private static readonly TimeSpan longestPause = TimeSpan.FromMinutes(30);
    private readonly PriorityQueue<(Job Job, DateOnly Day), DateTimeOffset> next = new();
    private readonly List<Exception> failures = [];

    public IReadOnlyList<Exception> Failures => failures;

    public void Add(string name, Schedule schedule, TimeZoneInfo zone, Action work)
    {
        var job = new Job(name, schedule, zone, work);
        DateTimeOffset now = clock.GetUtcNow();
        DateOnly day = FirstDay(schedule, DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime));
        if (ToMoment(day, schedule.Time, zone) < now)
        {
            day = FirstDay(schedule, day.AddDays(1));
        }
        next.Enqueue((job, day), ToMoment(day, schedule.Time, zone));
    }

    // One loop for all jobs: the one that comes first is at the head of the queue
    public async Task RunAsync(CancellationToken token)
    {
        while (next.TryPeek(out var item, out DateTimeOffset moment))
        {
            while (moment - clock.GetUtcNow() is var left && left > TimeSpan.Zero)
            {
                TimeSpan pause = TimeSpan.FromMilliseconds(Math.Ceiling(left.TotalMilliseconds));
                await Task.Delay(pause < longestPause ? pause : longestPause, clock, token);
            }
            token.ThrowIfCancellationRequested();
            next.Dequeue();
            var (job, day) = item;
            try
            {
                job.Work();
            }
            catch (Exception e)
            {
                failures.Add(e);                                   // one job that fails does not stop the others
            }
            DateOnly following = FirstDay(job.Schedule, day.AddDays(1));      // counted from the planned day, not from now
            next.Enqueue((job, following), ToMoment(following, job.Schedule.Time, job.Zone));
        }
    }

    // The first day on or after the given one that belongs to the schedule
    private static DateOnly FirstDay(Schedule schedule, DateOnly from) => schedule switch
    {
        Daily => from,
        Weekly(var day, _) => from.AddDays((day - from.DayOfWeek + 7) % 7),
        Monthly(var day, _) when InMonth(from, day) is var date => date >= from ? date : InMonth(from.AddMonths(1), day),
        Monthly => throw new UnreachableException(),
    };

    private static DateOnly InMonth(DateOnly any, int day) =>
        new(any.Year, any.Month, Math.Min(day, DateTime.DaysInMonth(any.Year, any.Month)));

    // In the gap: later by its length. In the overlap: only the first time
    private static DateTimeOffset ToMoment(DateOnly day, TimeOnly time, TimeZoneInfo zone)
    {
        DateTime wall = day.ToDateTime(time);
        return zone.IsAmbiguousTime(wall) ? new DateTimeOffset(wall, zone.GetAmbiguousTimeOffsets(wall).Max())
            : zone.IsInvalidTime(wall) ? new DateTimeOffset(wall, zone.GetUtcOffset(wall.AddDays(-1)))
            : new DateTimeOffset(wall, zone.GetUtcOffset(wall));
    }
}
