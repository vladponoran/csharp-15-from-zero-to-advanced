// Exercise 43.5: the repaired loans
#:package Microsoft.Extensions.TimeProvider.Testing@11.1.0
using System.Globalization;
using Microsoft.Extensions.Time.Testing;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");  // must not make a difference to the file
string folder = Directory.CreateDirectory("files-ex-43-5").FullName, path = Path.Combine(folder, "loans.txt");
var clock = new FakeTimeProvider(new DateTimeOffset(2027, 3, 27, 16, 0, 0, TimeSpan.Zero));
clock.SetLocalTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest"));

var loans = new LoanBook(path, clock);
loans.Lend("Kim; a novel", TimeSpan.FromHours(36));                // through the night in which the clocks change
Console.Write(File.ReadAllText(path));
clock.Advance(TimeSpan.FromMinutes(5));
Console.WriteLine(loans.Left("Kim; a novel"));

loans = new LoanBook(path, clock);
loans.Load();
clock.Advance(TimeSpan.FromHours(35) + TimeSpan.FromMinutes(55));
Console.WriteLine($"{loans.Left("Kim; a novel")}, late: {loans.IsLate("Kim; a novel")}");
clock.Advance(TimeSpan.FromMinutes(90));
Console.WriteLine($"{loans.Left("Kim; a novel")}, late: {loans.IsLate("Kim; a novel")}");

Console.WriteLine($"age: {loans.Age(new(2009, 4, 1))}");
Console.WriteLine($"months: {string.Join(", ", Enumerable.Range(0, 4).Select(n => $"{LoanBook.MonthsLater(new(2027, 1, 31), n):yyyy-MM-dd}"))}");
Console.WriteLine($"in January: {LoanBook.IsInMonth(new DateTime(2027, 1, 31, 15, 0, 0), 2027, 1)}, {LoanBook.IsInMonth(new DateTime(2027, 2, 1), 2027, 1)}");

using var stop = new CancellationTokenSource();
var log = new List<string>();
Task reminding = loans.RemindAsync(new TimeOnly(9, 0), () => log.Add($"{clock.GetLocalNow().DateTime:yyyy-MM-dd HH:mm}"), stop.Token);
for (int i = 0; i < 3 * 48; i++)
{
    clock.Advance(TimeSpan.FromMinutes(30));
}
stop.Cancel();
await reminding.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
Console.WriteLine($"reminders: {string.Join(", ", log)}");
Directory.Delete(folder, recursive: true);

sealed class LoanBook(string path, TimeProvider clock)
{
    private readonly Dictionary<string, DateTimeOffset> due = [];

    public void Lend(string title, TimeSpan length)
    {
        DateTimeOffset end = clock.GetUtcNow() + length;
        due[title] = end;
        File.AppendAllText(path, $"{end.ToString("O", CultureInfo.InvariantCulture)} {title}\n");      // the time first: it contains no space
    }

    public void Load()
    {
        foreach (string line in File.ReadLines(path))
        {
            string[] parts = line.Split(' ', 2);
            due[parts[1]] = DateTimeOffset.ParseExact(parts[0], "O", CultureInfo.InvariantCulture);
        }
    }

    public bool IsLate(string title) => clock.GetUtcNow() > due[title];

    public string Left(string title)
    {
        TimeSpan left = due[title] - clock.GetUtcNow(), length = left.Duration();
        return $"{(long)length.TotalHours}:{length.Minutes:00} hours {(left < TimeSpan.Zero ? "too late" : "left")}";
    }

    public int Age(DateOnly born)
    {
        DateOnly today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        int age = today.Year - born.Year;
        return (today.Month, today.Day).CompareTo((born.Month, born.Day)) < 0 ? age - 1 : age;
    }

    public static DateOnly MonthsLater(DateOnly start, int n) => start.AddMonths(n);

    public static bool IsInMonth(DateTime time, int year, int month)
    {
        DateTime first = new(year, month, 1);
        return time >= first && time < first.AddMonths(1);
    }

    public async Task RemindAsync(TimeOnly time, Action remind, CancellationToken token)
    {
        DateOnly day = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        if (At(day, time) < clock.GetUtcNow())
        {
            day = day.AddDays(1);                                  // too late for today
        }
        for (; ; day = day.AddDays(1))
        {
            while (At(day, time) - clock.GetUtcNow() is var left && left > TimeSpan.Zero)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(Math.Min(Math.Ceiling(left.TotalMilliseconds), 1_800_000)), clock, token);
            }
            remind();
        }
    }

    // Nine in the morning exists once on every day. For other times, see listing 43.23
    private DateTimeOffset At(DateOnly day, TimeOnly time)
    {
        DateTime wall = day.ToDateTime(time);
        return new DateTimeOffset(wall, clock.LocalTimeZone.GetUtcOffset(wall));
    }
}
