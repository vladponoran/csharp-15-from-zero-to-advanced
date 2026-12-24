// Exercise 43.1: the logs of three servers
using System.Globalization;

string[] log =
[
    "2027-03-28T03:59:50+03:00 web: started",                      // impossible in Bucharest, but correct as a moment
    "2027-03-28T00:10:00Z mail: 12 messages sent",
    "2027-03-27T19:30:00-04:00 backup: finished",
    "2027-03-28T02:15:00+02:00 web: stopped",
    "2027-03-28 05:00 web: nobody knows where this clock stood",
    "2027-03-28T21:05:00Z mail: 3 messages sent",
    "2027-03-28T05:40:00+03:00 web: 100 visitors",
];

var entries = new List<Entry>();
foreach (string line in log)
{
    if (Entry.Parse(line) is Entry entry)
    {
        entries.Add(entry);
    }
    else
    {
        Console.WriteLine($"not understood: {line}");
    }
}

TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest");
Entry[] sorted = [.. entries.OrderBy(e => e.Moment)];
foreach (Entry entry in sorted)
{
    Console.WriteLine($"{TimeZoneInfo.ConvertTime(entry.Moment, zone):yyyy-MM-dd HH:mm:ss zzz}  {entry.Text}");
}

var (before, after) = sorted.Zip(sorted.Skip(1)).MaxBy(pair => pair.Second.Moment - pair.First.Moment);
Console.WriteLine($"longest silence: {after.Moment - before.Moment}, after '{before.Text}'");
foreach (var (day, count) in sorted.CountBy(e => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(e.Moment, zone).DateTime)))
{
    Console.WriteLine($"{day:O} in Bucharest: {count}");
}
Console.WriteLine($"by the day in UTC: {string.Join(", ", sorted.CountBy(e => DateOnly.FromDateTime(e.Moment.UtcDateTime)).Select(d => $"{d.Key:O}: {d.Value}"))}");

sealed record Entry(DateTimeOffset Moment, string Text)
{
    // The offset is required: K accepts Z as well as +02:00, but also nothing at all, so its presence is checked
    public static Entry? Parse(string line) =>
        line.Split(' ', 2) is [var time, var text]
            && time.Length > "yyyy-MM-ddTHH:mm:ss".Length
            && DateTimeOffset.TryParseExact(time, "yyyy-MM-dd'T'HH:mm:ssK", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTimeOffset moment)
            ? new Entry(moment, text) : null;
}
