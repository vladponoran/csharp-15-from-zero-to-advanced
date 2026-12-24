// Listing 43.4: calculating with days, months and years
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

DateOnly lent = new(2027, 1, 11), due = lent.AddDays(21);
Console.WriteLine($"lent {lent:O}, due {due:O}, a {due.DayOfWeek}; days between: {due.DayNumber - lent.DayNumber}, earlier: {lent < due}");
_ = lent.AddDays(100);                                             // a new value, and lent is what it was
Console.WriteLine($"still {lent:O}");

// Months have different lengths, so AddMonths stops at the last day
DateOnly end = new(2027, 1, 31);
Console.WriteLine($"one month: {end.AddMonths(1):O}, and one more: {end.AddMonths(1).AddMonths(1):O}, two at once: {end.AddMonths(2):O}");
Console.WriteLine($"there and back: {end.AddMonths(1).AddMonths(-1):O}");
DateOnly leapDay = new(2028, 2, 29);
Console.WriteLine($"leap day: plus one year {leapDay.AddYears(1):O}, plus four {leapDay.AddYears(4):O}");
Console.WriteLine($"leap years: {string.Join(", ", new[] { 1900, 2000, 2027, 2028, 2100 }.Where(DateTime.IsLeapYear))}");

// First and last day of a month, of a week
DateOnly first = new(lent.Year, lent.Month, 1);
Console.WriteLine($"month: {first:O} to {first.AddMonths(1).AddDays(-1):O}, {DateTime.DaysInMonth(2027, 2)} days in February");
DateOnly day = new(2027, 1, 17);
int sinceMonday = ((int)day.DayOfWeek + 6) % 7;                    // Sunday is 0 in .NET
Console.WriteLine($"{day:O} is a {day.DayOfWeek} ({(int)day.DayOfWeek}); its week began on {day.AddDays(-sinceMonday):O}");
Console.WriteLine($"the next Friday: {Next(day, DayOfWeek.Friday):O}, the next Sunday: {Next(day, DayOfWeek.Sunday):O}");

static DateOnly Next(DateOnly day, DayOfWeek wanted) => day.AddDays((wanted - day.DayOfWeek + 6) % 7 + 1);
