// Listing 43.26: a time that is repeated
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest");

// Every day at 09:00, as a moment
foreach (DateTimeOffset moment in Daily(new(2027, 3, 26), new(9, 0), zone).Take(4))
{
    Console.WriteLine($"{moment:ddd dd MMM HH:mm zzz} = {moment.UtcDateTime:HH:mm} UTC");
}

// On the last day of each month: always counted from the beginning
DateOnly start = new(2027, 1, 31);
Console.WriteLine($"from the start:    {string.Join(", ", Enumerable.Range(0, 5).Select(n => $"{start.AddMonths(n):dd MMM}"))}");
var drifting = new List<DateOnly> { start };
while (drifting.Count < 5)
{
    drifting.Add(drifting[^1].AddMonths(1));
}
Console.WriteLine($"from the last one: {string.Join(", ", drifting.Select(d => $"{d:dd MMM}"))}");
Console.WriteLine($"second Tuesday:    {string.Join(", ", Enumerable.Range(1, 5).Select(month => $"{Nth(2027, month, DayOfWeek.Tuesday, 2):dd MMM}"))}");
Console.WriteLine($"last Friday:       {string.Join(", ", Enumerable.Range(1, 5).Select(month => $"{Last(2027, month, DayOfWeek.Friday):dd MMM}"))}");

static IEnumerable<DateTimeOffset> Daily(DateOnly first, TimeOnly time, TimeZoneInfo zone)
{
    for (DateOnly day = first; ; day = day.AddDays(1))
    {
        DateTime wall = day.ToDateTime(time);
        yield return new DateTimeOffset(wall, zone.GetUtcOffset(wall));                          // asked again for each day
    }
}

static DateOnly Nth(int year, int month, DayOfWeek wanted, int n)
{
    DateOnly first = new(year, month, 1);
    return first.AddDays((wanted - first.DayOfWeek + 7) % 7 + 7 * (n - 1));
}

static DateOnly Last(int year, int month, DayOfWeek wanted)
{
    DateOnly last = new(year, month, DateTime.DaysInMonth(year, month));
    return last.AddDays(-((last.DayOfWeek - wanted + 7) % 7));
}
