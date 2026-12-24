// Listing 43.12: calculating with lengths of time
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

DateTimeOffset from = new(2027, 1, 11, 18, 5, 0, TimeSpan.FromHours(2)), to = new(2027, 1, 12, 9, 0, 0, TimeSpan.Zero);
TimeSpan loan = to - from;                                         // the offsets are taken into account
Console.WriteLine($"{loan}, half of it {loan / 2}, three times {loan * 3}, twice in reverse {-loan * 2}");
Console.WriteLine($"how many visits of 25 minutes: {loan / TimeSpan.FromMinutes(25):0.00}, longer than a day: {loan > TimeSpan.FromDays(1)}");
Console.WriteLine($"whole visits: {(long)(loan / TimeSpan.FromMinutes(25))}, left over: {new TimeSpan(loan.Ticks % TimeSpan.FromMinutes(25).Ticks)}");
Console.WriteLine($"in the other direction: {from - to}");

TimeSpan[] talks = [new(0, 45, 0), new(1, 10, 0), new(0, 20, 30)];
TimeSpan sum = talks.Aggregate(TimeSpan.Zero, (a, b) => a + b);    // there is no Sum for TimeSpan
TimeSpan average = new((long)talks.Average(t => t.Ticks));
Console.WriteLine($"sum {sum}, average {average}, longest {talks.Max()}");

// A program with one talk after another
TimeOnly start = new(18, 0);
foreach (TimeSpan talk in talks)
{
    Console.Write($"{start:HH:mm}-{start.Add(talk):HH:mm}  ");
    start = start.Add(talk + TimeSpan.FromMinutes(10));
}
Console.WriteLine();

// Rounding: a time is a number of ticks
DateTime arrival = new(2027, 1, 11, 18, 52, 40);
TimeSpan quarter = TimeSpan.FromMinutes(15);
Console.WriteLine($"{arrival:HH:mm:ss} down {Down(arrival, quarter):HH:mm}, up {Down(arrival + quarter - new TimeSpan(1), quarter):HH:mm}, nearest {Down(arrival + quarter / 2, quarter):HH:mm}");

static DateTime Down(DateTime time, TimeSpan step) => time.AddTicks(-(time.Ticks % step.Ticks));
