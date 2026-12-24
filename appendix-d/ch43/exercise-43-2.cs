// Exercise 43.2: an hour that suits everybody
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Office[] offices = [new("Europe/Bucharest"), new("Europe/London"), new("America/New_York")];

foreach (DateOnly day in new DateOnly[] { new(2027, 3, 10), new(2027, 3, 17), new(2027, 3, 31), new(2027, 3, 13) })
{
    Console.WriteLine($"{day:ddd dd MMM}: {(Common(day, offices) is Slot slot ? Describe(slot) : "no common hour")}");
}
Console.WriteLine($"with Kolkata: {(Common(new(2027, 3, 10), [.. offices, new("Asia/Kolkata")]) is Slot s ? Describe(s) : "no common hour")}");

string Describe(Slot slot) =>
    $"{(slot.End - slot.Start).TotalHours} h: " + string.Join(", ", offices.Select(o => $"{TimeZoneInfo.ConvertTime(slot.Start, o.Zone):HH:mm}-{TimeZoneInfo.ConvertTime(slot.End, o.Zone):HH:mm} {o.Name}"));

// The common part of several intervals begins with the last beginning and ends with the first end
static Slot? Common(DateOnly day, IReadOnlyList<Office> offices)
{
    if (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
    {
        return null;
    }
    Slot[] slots = [.. offices.Select(o => o.WorkingTime(day))];
    var common = new Slot(slots.Max(s => s.Start), slots.Min(s => s.End));
    return common.Start < common.End ? common : null;
}

readonly record struct Slot(DateTimeOffset Start, DateTimeOffset End);

sealed class Office(string id)
{
    private static readonly TimeOnly opens = new(9, 0), closes = new(17, 0);

    public TimeZoneInfo Zone { get; } = TimeZoneInfo.FindSystemTimeZoneById(id);
    public string Name => id.Split('/')[^1].Replace('_', ' ');
    public Slot WorkingTime(DateOnly day) => new(At(day, opens), At(day, closes));

    // Nowhere do the clocks change between nine and five, so there is no gap to think of
    private DateTimeOffset At(DateOnly day, TimeOnly time)
    {
        DateTime wall = day.ToDateTime(time);
        return new DateTimeOffset(wall, Zone.GetUtcOffset(wall));
    }
}
