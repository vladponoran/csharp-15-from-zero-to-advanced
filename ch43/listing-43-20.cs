// Listing 43.20: one moment in many places
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

DateTimeOffset moment = new(2027, 1, 11, 16, 30, 0, TimeSpan.Zero);
string[] places = ["America/New_York", "UTC", "Europe/Bucharest", "Asia/Kolkata", "Asia/Tokyo", "Pacific/Auckland"];

Console.WriteLine("place                January                      July");
foreach (string place in places)
{
    TimeZoneInfo zone = TimeZoneInfo.FindSystemTimeZoneById(place);
    DateTimeOffset january = TimeZoneInfo.ConvertTime(moment, zone), july = TimeZoneInfo.ConvertTime(moment.AddMonths(6), zone);
    Console.WriteLine($"{place,-21}{january:ddd dd HH:mm zzz} {Dst(zone, january)}  {july:ddd dd HH:mm zzz} {Dst(zone, july)}   the same moment: {january == moment}");
}

// From a time in one city to the time in another one
TimeZoneInfo bucharest = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest"), newYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
foreach (DateTime talk in new DateTime[] { new(2027, 3, 10, 18, 0, 0), new(2027, 3, 17, 18, 0, 0), new(2027, 3, 31, 18, 0, 0) })
{
    Console.WriteLine($"{talk:dd MMM HH:mm} in Bucharest is {TimeZoneInfo.ConvertTime(talk, bucharest, newYork):HH:mm} in New York");
}
Console.WriteLine($"the day in Auckland: {DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(moment, TimeZoneInfo.FindSystemTimeZoneById("Pacific/Auckland")).DateTime):O}");

static string Dst(TimeZoneInfo zone, DateTimeOffset time) => zone.IsDaylightSavingTime(time) ? "summer" : "      ";
