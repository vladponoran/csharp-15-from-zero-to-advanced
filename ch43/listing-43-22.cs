// Listing 43.22: an hour that does not exist, and an hour that exists twice
TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest");
DateTime[] times =
[
    new(2027, 3, 28, 2, 59, 59), new(2027, 3, 28, 3, 0, 0), new(2027, 3, 28, 3, 30, 0), new(2027, 3, 28, 4, 0, 0),
    new(2027, 10, 31, 2, 59, 59), new(2027, 10, 31, 3, 0, 0), new(2027, 10, 31, 3, 30, 0), new(2027, 10, 31, 4, 0, 0),
];
foreach (DateTime time in times)
{
    string kind = zone.IsInvalidTime(time) ? "does not exist" : zone.IsAmbiguousTime(time) ? $"twice: {string.Join(" and ", zone.GetAmbiguousTimeOffsets(time))}" : "once";
    Console.WriteLine($"{time:yyyy-MM-dd HH:mm:ss}  {kind,-29} GetUtcOffset {zone.GetUtcOffset(time)}");
}

try
{
    TimeZoneInfo.ConvertTimeToUtc(times[2], zone);
}
catch (ArgumentException e)
{
    Console.WriteLine($"in the gap: {e.Message}");
}
Console.WriteLine($"in the overlap: {TimeZoneInfo.ConvertTimeToUtc(times[6], zone):O}");   // no exception, a silent choice

// The way from UTC is always clear
DateTimeOffset first = new(2027, 10, 31, 0, 30, 0, TimeSpan.Zero), second = first.AddHours(1);
Console.WriteLine($"{first:HH:mm} UTC is {TimeZoneInfo.ConvertTime(first, zone):HH:mm zzz}, {second:HH:mm} UTC is {TimeZoneInfo.ConvertTime(second, zone):HH:mm zzz}");
