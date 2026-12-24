// Exercise 43.3: the next birthdays
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

(string Name, DateOnly Born)[] members =
[
    ("Ana", new(1990, 1, 11)), ("Ion", new(1985, 1, 10)), ("Mia", new(2008, 2, 29)), ("Dan", new(2001, 12, 31)), ("Eva", new(2027, 1, 2)),
];

foreach (DateOnly today in new DateOnly[] { new(2027, 1, 11), new(2028, 1, 11) })
{
    Console.WriteLine($"today is {today:O}");
    var next = from member in members
               let birthday = NextBirthday(member.Born, today)
               orderby birthday, member.Name
               select (member.Name, Birthday: birthday, Days: birthday.DayNumber - today.DayNumber, Age: birthday.Year - member.Born.Year);
    foreach (var (name, birthday, days, age) in next)
    {
        Console.WriteLine($"  {name}: {birthday:ddd dd MMM yyyy}, {(days == 0 ? "today" : $"in {days} days")}, turns {age}");
    }
}

// Always counted from the day of birth. AddYears turns 29 February into the 28th only in the years that need it
static DateOnly NextBirthday(DateOnly born, DateOnly today)
{
    ArgumentOutOfRangeException.ThrowIfGreaterThan(born, today);
    int years = today.Year - born.Year;
    DateOnly birthday = born.AddYears(years);
    return years > 0 && birthday >= today ? birthday : born.AddYears(years + 1);
}
