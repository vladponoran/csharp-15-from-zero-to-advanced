// Listing 43.16: working days
using System.Collections.Frozen;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

FrozenSet<DateOnly> holidays = new DateOnly[] { new(2027, 1, 1), new(2027, 1, 6), new(2027, 1, 7) }.ToFrozenSet();
var calendar = new WorkingDays(holidays);

DateOnly ordered = new(2027, 1, 4);                                // a Monday
Console.WriteLine($"ordered {ordered:ddd dd MMM}, ready after 5 working days: {calendar.Add(ordered, 5):ddd dd MMM}");
Console.WriteLine($"two working days earlier: {calendar.Add(ordered, -2):ddd dd MMM}");
Console.WriteLine($"working days in January: {calendar.Count(new(2027, 1, 1), new(2027, 2, 1))}");
Console.WriteLine($"zero days from a Sunday: {calendar.Add(new(2027, 1, 10), 0):ddd dd MMM}, the next working day: {calendar.OnOrAfter(new(2027, 1, 10)):ddd dd MMM}");

sealed class WorkingDays(IReadOnlySet<DateOnly> holidays)
{
    public bool IsWorkingDay(DateOnly day) =>
        day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) && !holidays.Contains(day);

    public DateOnly OnOrAfter(DateOnly day)
    {
        while (!IsWorkingDay(day))
        {
            day = day.AddDays(1);
        }
        return day;
    }

    public DateOnly Add(DateOnly day, int workingDays)
    {
        int step = Math.Sign(workingDays);
        for (int left = Math.Abs(workingDays); left > 0;)
        {
            day = day.AddDays(step);
            if (IsWorkingDay(day))
            {
                left--;
            }
        }
        return day;
    }

    // From the first day up to, but not including, the second
    public int Count(DateOnly from, DateOnly before) =>
        Enumerable.Range(0, before.DayNumber - from.DayNumber).Count(n => IsWorkingDay(from.AddDays(n)));
}
