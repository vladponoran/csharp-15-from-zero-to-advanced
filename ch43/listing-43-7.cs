// Listing 43.7: from one type to another, and intervals with an open end
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

DateOnly day = new(2027, 1, 31);
TimeOnly time = new(23, 59, 59, 500);
DateTime both = day.ToDateTime(time);
Console.WriteLine($"together: {both:O}, apart: {DateOnly.FromDateTime(both):O} and {TimeOnly.FromDateTime(both):O}");
(DateOnly d, TimeOnly t) = both;                                   // DateTime has a Deconstruct for this
var (year, month, _) = d;
Console.WriteLine($"deconstructed: {d:O} {t:O}, year {year}, month {month}");
Console.WriteLine($"with an offset: {new DateTimeOffset(day, time, TimeSpan.FromHours(2)):O}");

DateTime[] loans = [new(2027, 1, 1), new(2027, 1, 31, 9, 30, 0), both, new(2027, 2, 1)];
DateTime from = new(2027, 1, 1), last = new(2027, 1, 31), next = new(2027, 2, 1);
Console.WriteLine($"up to 31 January:          {loans.Count(l => l >= from && l <= last)}");
Console.WriteLine($"up to 31 January 23:59:59: {loans.Count(l => l >= from && l <= last.AddDays(1).AddSeconds(-1))}");
Console.WriteLine($"before 1 February:         {loans.Count(l => l >= from && l < next)}");

// Two intervals overlap if each of them begins before the other one ends
var hall = new Booking(new(2027, 1, 11, 9, 0, 0), new(2027, 1, 11, 11, 0, 0));
Booking[] wishes = [new(hall.End, hall.End.AddHours(1)), new(hall.Start.AddHours(1), hall.End.AddHours(1)), new(hall.Start.AddHours(-1), hall.End.AddHours(1))];
Console.WriteLine($"overlaps: {string.Join(", ", wishes.Select(w => w.Overlaps(hall)))}");

readonly record struct Booking(DateTime Start, DateTime End)
{
    public bool Overlaps(Booking other) => Start < other.End && other.Start < End;
}
