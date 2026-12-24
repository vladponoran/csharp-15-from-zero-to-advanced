// Listing 43.6: times on the clock
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

TimeOnly opens = new(9, 0), closes = new(18, 0);
foreach (TimeOnly time in new TimeOnly[] { new(8, 59, 59), new(9, 0), new(17, 59, 59), new(18, 0) })
{
    Console.WriteLine($"{time:HH:mm:ss} open: {time.IsBetween(opens, closes)}");
}

// A night shift passes midnight
TimeOnly begin = new(22, 0), end = new(6, 0);
Console.WriteLine($"23:30 in the night shift: {new TimeOnly(23, 30).IsBetween(begin, end)}, 03:00: {new TimeOnly(3, 0).IsBetween(begin, end)}, 12:00: {new TimeOnly(12, 0).IsBetween(begin, end)}");
Console.WriteLine($"compared by hand, 23:30: {new TimeOnly(23, 30) >= begin && new TimeOnly(23, 30) < end}");
Console.WriteLine($"length of the shift: {end - begin}, the other way: {begin - end}");

// Adding goes around the clock
TimeOnly later = begin.AddHours(27, out int days);
Console.WriteLine($"22:00 plus 27 hours: {later} and {days} days");
Console.WriteLine($"23:59 plus 2 minutes: {new TimeOnly(23, 59).AddMinutes(2)}");
Console.WriteLine($"the last moment of a day: {TimeOnly.MaxValue:O}");
