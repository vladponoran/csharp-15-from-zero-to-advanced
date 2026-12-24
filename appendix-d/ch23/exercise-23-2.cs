// Exercise 23.2: working days for a library
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

DateOnly[] loans = [new DateOnly(2026, 12, 16), new DateOnly(2026, 12, 19), DateOnly.FirstOfMonth(2027, 1)];
foreach (DateOnly loan in loans)
{
    DateOnly due = loan.AddWorkingDays(15);
    Console.WriteLine($"{loan:ddd yyyy-MM-dd} weekend: {loan.IsWeekend,-5} -> due {due:ddd yyyy-MM-dd} " +
                      $"({loan.WorkingDaysUntil(due)} working days)");
}
Console.WriteLine($"next working day after Sat 2026-12-19: {new DateOnly(2026, 12, 19).NextWorkingDay:ddd yyyy-MM-dd}");

static class LibraryDates
{
    extension(DateOnly date)
    {
        public bool IsWeekend => date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

        public DateOnly NextWorkingDay
        {
            get
            {
                DateOnly next = date.AddDays(1);
                while (next.IsWeekend) next = next.AddDays(1);
                return next;
            }
        }

        public DateOnly AddWorkingDays(int days)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(days);
            DateOnly result = date;
            for (int i = 0; i < days; i++) result = result.NextWorkingDay;
            return result;
        }

        public int WorkingDaysUntil(DateOnly end)
        {
            int count = 0;
            for (DateOnly day = date.AddDays(1); day <= end; day = day.AddDays(1))
            {
                if (!day.IsWeekend) count++;
            }
            return count;
        }
    }

    extension(DateOnly)
    {
        public static DateOnly FirstOfMonth(int year, int month) => new DateOnly(year, month, 1);
    }
}
