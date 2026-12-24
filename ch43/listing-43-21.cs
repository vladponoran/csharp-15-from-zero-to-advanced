// Listing 43.21: when do the clocks change?
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

foreach (string id in new[] { "Europe/Bucharest", "Europe/London", "America/New_York", "Australia/Lord_Howe", "Asia/Tokyo" })
{
    TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(id);
    Console.WriteLine($"{id}: {(Changes(zone, 2027).Any() ? "" : "no change")}");
    foreach (var (moment, before, after) in Changes(zone, 2027))
    {
        Console.WriteLine($"  {moment:yyyy-MM-dd HH:mm} UTC: {moment.ToOffset(before):ddd HH:mm} becomes {moment.ToOffset(after):HH:mm}, offset {before:hh\\:mm} -> {after:hh\\:mm}");
    }
}

// Every moment of a year in which the offset changes. Steps of 15 minutes find each change exactly.
static IEnumerable<(DateTimeOffset Moment, TimeSpan Before, TimeSpan After)> Changes(TimeZoneInfo zone, int year)
{
    DateTimeOffset moment = new(year, 1, 1, 0, 0, 0, TimeSpan.Zero);
    TimeSpan before = zone.GetUtcOffset(moment);
    while (moment.Year == year)
    {
        moment = moment.AddMinutes(15);
        TimeSpan after = zone.GetUtcOffset(moment);
        if (after != before)
        {
            yield return (moment, before, after);
            before = after;
        }
    }
}
