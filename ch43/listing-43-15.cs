// Listing 43.15: years, months and days between two dates
Console.WriteLine($"age on the day before the birthday: {Age(new(2009, 3, 5), new(2027, 3, 4))}, on the birthday: {Age(new(2009, 3, 5), new(2027, 3, 5))}");
Console.WriteLine($"born on 29 February 2008: on 28 February 2027 {Age(new(2008, 2, 29), new(2027, 2, 28))}, on 1 March {Age(new(2008, 2, 29), new(2027, 3, 1))}");
Console.WriteLine($"divided by 365: {(new DateOnly(2027, 3, 4).DayNumber - new DateOnly(2009, 3, 5).DayNumber) / 365}");

foreach (var (from, to) in new (DateOnly, DateOnly)[]
{
    (new(2027, 1, 11), new(2027, 2, 1)), (new(2024, 2, 29), new(2027, 3, 1)), (new(2027, 1, 31), new(2027, 2, 28)), (new(2027, 1, 31), new(2027, 3, 1)), (new(2027, 5, 1), new(2027, 5, 1)),
})
{
    var (years, months, days) = Between(from, to);
    Console.WriteLine($"{from:O} to {to:O}: {years} years, {months} months, {days} days; {to.DayNumber - from.DayNumber} days in all");
}

// Whole years: the difference of the years, less one if the birthday of this year is still to come
static int Age(DateOnly born, DateOnly today)
{
    int age = today.Year - born.Year;
    return (today.Month, today.Day).CompareTo((born.Month, born.Day)) < 0 ? age - 1 : age;
}

// As many whole months as fit, always counted from the first date, and then the days that are left
static (int Years, int Months, int Days) Between(DateOnly from, DateOnly to)
{
    ArgumentOutOfRangeException.ThrowIfGreaterThan(from, to);
    int months = (to.Year - from.Year) * 12 + to.Month - from.Month;
    if (from.AddMonths(months) > to)
    {
        months--;
    }
    return (months / 12, months % 12, to.DayNumber - from.AddMonths(months).DayNumber);
}
