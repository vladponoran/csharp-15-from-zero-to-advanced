// Listing 15.22: static readonly freezes the reference, not the array or the object behind it
Console.WriteLine($"before: {string.Join(", ", Calendar.Weekdays)}; default theme: {Calendar.Default.Theme}");

Calendar.Weekdays[0] = "Holiday";                   // compiles: the array itself is not read-only
Calendar.Default.Theme = "dark";                    // compiles: the object is not read-only
Console.WriteLine($"after:  {string.Join(", ", Calendar.Weekdays)}; default theme: {Calendar.Default.Theme}");

string[] copy = SafeCalendar.GetWeekdays();
copy[0] = "Holiday";                                // changes the copy only
Console.WriteLine($"safe:   {string.Join(", ", SafeCalendar.GetWeekdays())}; " +
    $"{SafeCalendar.WeekdayCount} days, first {SafeCalendar.GetWeekday(0)}");

class CalendarSettings
{
    public string Theme { get; set; } = "light";
}

class Calendar
{
    public static readonly string[] Weekdays = ["Mon", "Tue", "Wed", "Thu", "Fri"];
    public static readonly CalendarSettings Default = new CalendarSettings();
}

class SafeCalendar
{
    private static readonly string[] weekdays = ["Mon", "Tue", "Wed", "Thu", "Fri"];

    public static int WeekdayCount => weekdays.Length;

    public static string GetWeekday(int index) => weekdays[index];

    public static string[] GetWeekdays() => [.. weekdays];   // a new copy for every caller
}
