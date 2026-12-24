// Listing 43.24: a day does not always have 24 hours
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest");

foreach (DateOnly day in new DateOnly[] { new(2027, 3, 27), new(2027, 3, 28), new(2027, 10, 31) })
{
    DateTimeOffset start = StartOf(day), end = StartOf(day.AddDays(1));
    Console.WriteLine($"{day:O}: from {start:HH:mm zzz} to {end:HH:mm zzz}, {(end - start).TotalHours} hours, in UTC {start.UtcDateTime:dd HH:mm} to {end.UtcDateTime:dd HH:mm}");
}

// Tomorrow at the same time, or 24 hours later?
DateTimeOffset saturday = new(2027, 3, 27, 18, 0, 0, TimeSpan.FromHours(2));
DateTimeOffset wrong = saturday.AddDays(1), hours = TimeZoneInfo.ConvertTime(saturday.AddHours(24), zone);
DateTime wall = saturday.DateTime.AddDays(1);
DateTimeOffset sameTime = new(wall, zone.GetUtcOffset(wall));
Console.WriteLine($"AddDays(1):            {wrong:ddd HH:mm zzz}   an offset that is not valid there any more");
Console.WriteLine($"24 hours later:        {hours:ddd HH:mm zzz}");
Console.WriteLine($"tomorrow at this time: {sameTime:ddd HH:mm zzz}   {(sameTime - saturday).TotalHours} hours later");

// The clock on the wall is no stopwatch
DateTime from = new(2027, 10, 31, 2, 30, 0), to = new(2027, 10, 31, 4, 30, 0);
Console.WriteLine($"by the clock {(to - from).TotalHours} hours, in truth {(new DateTimeOffset(to, zone.GetUtcOffset(to)) - new DateTimeOffset(from, zone.GetUtcOffset(from))).TotalHours}");

DateTimeOffset StartOf(DateOnly day)
{
    DateTime midnight = day.ToDateTime(TimeOnly.MinValue);         // comes exactly once on every day in this zone, but not in all of them
    return new DateTimeOffset(midnight, zone.GetUtcOffset(midnight));
}
