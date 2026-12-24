// Challenge 7 (solution): validating a date without DateTime
int[] years = [2026, 2024, 2026, 2026, 2026];
int[] months = [2, 2, 4, 12, 13];
int[] days = [29, 29, 31, 31, 1];

for (int i = 0; i < years.Length; i++)
{
    int y = years[i], m = months[i], d = days[i];
    bool mine = IsValidDate(y, m, d);
    bool dotnet = m is >= 1 and <= 12 && d >= 1 && d <= DateTime.DaysInMonth(y, m);
    Console.WriteLine($"{y:D4}-{m:D2}-{d:D2}: {mine,-5} (DateTime agrees: {mine == dotnet})");
}

static bool IsValidDate(int year, int month, int day)
{
    if (year < 1 || month < 1 || month > 12)
    {
        return false;
    }
    int daysInMonth = month switch
    {
        2 => IsLeapYear(year) ? 29 : 28,
        4 or 6 or 9 or 11 => 30,
        _ => 31
    };
    return day >= 1 && day <= daysInMonth;
}

static bool IsLeapYear(int year) =>
    year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
