// Listing 43.14: from text to a length of time
using System.Globalization;

CultureInfo invariant = CultureInfo.InvariantCulture;
foreach (string text in new[] { "5", "5:30", "0:05:30", "23:59", "24:00", "23:59:59", "24:00:00", "1.12:00", "-0:30", "90 min" })
{
    string result;
    try
    {
        result = $"{TimeSpan.Parse(text, invariant)}";
    }
    catch (Exception e) when (e is FormatException or OverflowException)
    {
        result = e.GetType().Name;
    }
    Console.WriteLine($"{text,-10}{result}");
}

Console.WriteLine($"minutes and seconds: {TimeSpan.ParseExact("5:30", "m\\:ss", invariant)}");
Console.WriteLine($"24:00 by hand: {ParseHours("24:00")}, 130:15: {ParseHours("130:15")}, 1:75: {ParseHours("1:75")?.ToString() ?? "no"}");

// Hours without a limit, and minutes below 60
static TimeSpan? ParseHours(string text) => text.Split(':') switch
{
    [var h, { Length: 2 } m] when int.TryParse(h, NumberStyles.None, CultureInfo.InvariantCulture, out int hours)
        && int.TryParse(m, NumberStyles.None, CultureInfo.InvariantCulture, out int minutes) && minutes < 60 => TimeSpan.FromHours(hours, minutes),
    _ => null,
};
