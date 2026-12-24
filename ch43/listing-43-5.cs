// Listing 43.5: the week and its number
using System.Globalization;

DateOnly[] days = [new(2026, 12, 27), new(2026, 12, 28), new(2026, 12, 31), new(2027, 1, 1), new(2027, 1, 3), new(2027, 1, 4), new(2027, 12, 31), new(2029, 12, 31)];
Calendar calendar = CultureInfo.InvariantCulture.Calendar;
Console.WriteLine("day                    ISO week   week by the American rule");
foreach (DateOnly day in days)
{
    int american = calendar.GetWeekOfYear(day.ToDateTime(TimeOnly.MinValue), CalendarWeekRule.FirstDay, DayOfWeek.Sunday);
    Console.WriteLine($"{day:O} {day.DayOfWeek,-11}{ISOWeek.GetYear(day)}-W{ISOWeek.GetWeekOfYear(day):00}   {american}");
}
Console.WriteLine($"weeks in 2026: {ISOWeek.GetWeeksInYear(2026)}, in 2027: {ISOWeek.GetWeeksInYear(2027)}");
Console.WriteLine($"week 2 of 2027 begins on {ISOWeek.ToDateOnly(2027, 2, DayOfWeek.Monday):O}");
