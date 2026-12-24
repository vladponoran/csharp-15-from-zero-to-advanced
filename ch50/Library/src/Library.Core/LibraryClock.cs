namespace Library;

// Which moment it is, and which day and time that is on the wall of the reading room. The computer may stand anywhere.
public sealed class LibraryClock(TimeProvider source, TimeZoneInfo zone)
{
    public DateTimeOffset Now => TimeZoneInfo.ConvertTime(source.GetUtcNow(), zone);

    public DateOnly Today => DateOnly.FromDateTime(Now.DateTime);

    public DateTimeOffset InLibrary(DateTimeOffset moment) => TimeZoneInfo.ConvertTime(moment, zone);

    // The moment at which the clock on the wall shows this time. Moved forward if it is skipped on that day, the first one if it comes twice.
    public DateTimeOffset At(DateOnly day, TimeOnly time)
    {
        DateTime wall = day.ToDateTime(time);
        if (zone.IsAmbiguousTime(wall))
        {
            return new DateTimeOffset(wall, zone.GetAmbiguousTimeOffsets(wall).Max());
        }
        return zone.IsInvalidTime(wall)
            ? InLibrary(new DateTimeOffset(wall, zone.GetUtcOffset(wall.AddDays(-1))))
            : new DateTimeOffset(wall, zone.GetUtcOffset(wall));
    }

    // Waits in short pieces and looks at the clock after each of them: a computer can sleep, and its clock can be corrected.
    public async Task WaitUntilAsync(DateTimeOffset moment, CancellationToken token = default)
    {
        while (moment - source.GetUtcNow() is var left && left > TimeSpan.Zero)
        {
            TimeSpan pause = TimeSpan.FromMilliseconds(Math.Ceiling(left.TotalMilliseconds));     // Delay would drop the rest of a millisecond
            await Task.Delay(pause < longestPause ? pause : longestPause, source, token);
        }
    }

    // Does something once a day at the same time on the wall, until it is told to stop.
    public async Task EveryDayAsync(TimeOnly time, Action<DateOnly> work, CancellationToken token)
    {
        DateOnly day = At(Today, time) < Now ? Today.AddDays(1) : Today;
        while (true)
        {
            await WaitUntilAsync(At(day, time), token);
            day = Today;                                                      // later than planned, if the computer was asleep
            work(day);
            day = day.AddDays(1);
        }
    }

    private static readonly TimeSpan longestPause = TimeSpan.FromMinutes(30);
}
