// Exercise 7.1 (solution): leap years
foreach (int year in (int[])[1900, 2000, 2024, 2026])
{
    Console.WriteLine($"{year}: {IsLeapYear(year)}, {IsLeapYearShort(year)}");
}

static bool IsLeapYear(int year)
{
    if (year % 400 == 0)
    {
        return true;
    }
    else if (year % 100 == 0)
    {
        return false;
    }
    else if (year % 4 == 0)
    {
        return true;
    }
    else
    {
        return false;
    }
}

static bool IsLeapYearShort(int year) =>
    year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
