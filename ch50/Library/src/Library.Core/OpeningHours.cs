using System.Collections.Frozen;

namespace Library;

// When the library is open. All times are those on the wall of the reading room, so there is no zone in this class.
public sealed class OpeningHours
{
    private readonly FrozenDictionary<DayOfWeek, (TimeOnly Opens, TimeOnly Closes)> week;
    private readonly FrozenSet<DateOnly> closed;

    public OpeningHours(IReadOnlyDictionary<DayOfWeek, (TimeOnly Opens, TimeOnly Closes)> week, IEnumerable<DateOnly> closed)
    {
        ArgumentOutOfRangeException.ThrowIfZero(week.Count);                  // otherwise OnOrAfter would search to the end of the calendar
        this.week = week.ToFrozenDictionary();
        this.closed = closed.ToFrozenSet();
    }

    public bool IsOpen(DateOnly day) => week.ContainsKey(day.DayOfWeek) && !closed.Contains(day);

    public bool IsOpen(DateTimeOffset now)
    {
        var (day, time) = now.DateTime;
        return IsOpen(day) && week[day.DayOfWeek] is var (opens, closes) && time.IsBetween(opens, closes);
    }

    public DateOnly OnOrAfter(DateOnly day)
    {
        while (!IsOpen(day))
        {
            day = day.AddDays(1);
        }
        return day;
    }

    // "open until 18:00", or when it opens again
    public string Describe(DateTimeOffset now)
    {
        var (today, time) = now.DateTime;
        if (IsOpen(now))
        {
            return $"open until {week[today.DayOfWeek].Closes:HH:mm}";
        }
        bool laterToday = IsOpen(today) && time < week[today.DayOfWeek].Opens;
        DateOnly next = laterToday ? today : OnOrAfter(today.AddDays(1));
        return $"closed, opens {(laterToday ? "today" : $"on {next:dddd, d MMMM}")} at {week[next.DayOfWeek].Opens:HH:mm}";
    }
}
