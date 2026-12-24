// Listing 30.21: moving the clock out of the logic
var due = new DateOnly(2027, 1, 25);

// The decision is a pure function of its arguments
Console.WriteLine($"on 2027-01-20: {LoanRules.Describe(due, new DateOnly(2027, 1, 20))}");
Console.WriteLine($"on 2027-02-03: {LoanRules.Describe(due, new DateOnly(2027, 2, 3))}");

// The edge of the program asks a clock for "today" and passes the value in
var desk = new ReturnsDesk(new FixedClock(new DateTimeOffset(2027, 1, 28, 9, 0, 0, TimeSpan.Zero)));
Console.WriteLine($"desk with a fixed clock: {desk.Check(due)}");
var realDesk = new ReturnsDesk(TimeProvider.System);       // what the real program passes
Console.WriteLine($"the system clock is a {TimeProvider.System.GetType().Name}");

static class LoanRules
{
    public static string Describe(DateOnly due, DateOnly today)
    {
        int days = today.DayNumber - due.DayNumber;
        return days > 0 ? $"{days} days late" : $"due in {-days} days";
    }
}

sealed class ReturnsDesk(TimeProvider clock)
{
    public string Check(DateOnly due)
    {
        DateOnly today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);   // the one impure line
        return $"{today:yyyy-MM-dd}: {LoanRules.Describe(due, today)}";
    }
}

sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
