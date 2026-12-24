// Listing 43.1: four types for four questions
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

DateOnly published = new(1965, 8, 1);                              // a day in the calendar
TimeOnly opens = new(9, 30);                                       // a time on the clock, on no particular day
DateTime meeting = new(2027, 1, 11, 18, 0, 0);                     // both, as they stand on a poster
DateTimeOffset lent = new(2027, 1, 11, 18, 5, 0, TimeSpan.FromHours(2));      // a moment: the same all over the world

Console.WriteLine($"DateOnly        {published}   year {published.Year}, day {published.DayOfYear} of the year, a {published.DayOfWeek}");
Console.WriteLine($"TimeOnly        {opens}   hour {opens.Hour}, minute {opens.Minute}");
Console.WriteLine($"DateTime        {meeting}   date {meeting.Date:d}, time of day {meeting.TimeOfDay}");
Console.WriteLine($"DateTimeOffset  {lent}   offset {lent.Offset}, in UTC {lent.UtcDateTime}");

Console.WriteLine($"smallest: {DateTime.MinValue:O}, {DateOnly.MinValue:O}, {TimeOnly.MinValue:O}");
Console.WriteLine($"largest:  {DateTime.MaxValue:O}, {DateOnly.MaxValue:O}, {TimeOnly.MaxValue:O}");
Console.WriteLine($"default:  {default(DateTime):O}, the same as MinValue: {default(DateTime) == DateTime.MinValue}");
Console.WriteLine($"ticks:    {meeting.Ticks} since the beginning, {TimeSpan.TicksPerSecond} in each second");

Try(() => new DateOnly(2027, 2, 29));
Try(() => new DateTime(2027, 1, 11, 24, 0, 0));
Try(() => DateOnly.MaxValue.AddDays(1));

static void Try<T>(Func<T> create)
{
    try
    {
        Console.WriteLine(create());
    }
    catch (ArgumentOutOfRangeException e)
    {
        Console.WriteLine($"{e.GetType().Name}: {e.Message.ReplaceLineEndings(" ")}");
    }
}
