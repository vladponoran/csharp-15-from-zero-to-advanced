// Exercise 49.4: a class that can be tested
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class VisitorReportTests
{
    private static string Report(DateTimeOffset now, params string[] lines)
    {
        var output = new StringWriter { NewLine = "\n" };
        new VisitorReport(lines, output, new StoppedClock(now)).Print();
        return output.ToString();
    }

    private static readonly DateTimeOffset monday = new(2027, 3, 1, 18, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Counts_only_the_visitors_of_today() =>
        Assert.Equal("2027-03-01: 2 visitors\n", Report(monday, "2027-03-01 Ana", "2027-02-28 Ion", "2027-03-01 Mara"));

    [Fact]
    public void One_visitor_is_not_called_visitors() => Assert.Equal("2027-03-01: 1 visitor\n", Report(monday, "2027-03-01 Ana"));

    [Fact]
    public void Nobody_came() => Assert.Equal("2027-03-01: 0 visitors\n", Report(monday));

    [Fact]
    public void Today_is_the_day_in_the_library_and_not_in_Greenwich() =>
        Assert.StartsWith("2027-03-02", Report(new DateTimeOffset(2027, 3, 1, 22, 30, 0, TimeSpan.Zero)));
}

public sealed class StoppedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
    public override TimeZoneInfo LocalTimeZone { get; } =
        TimeZoneInfo.CreateCustomTimeZone("Library", TimeSpan.FromHours(2), "Library", "Library");
}

public class VisitorReport(IEnumerable<string> lines, TextWriter output, TimeProvider clock)
{
    public void Print()
    {
        string today = clock.GetLocalNow().ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        int count = lines.Count(line => line.StartsWith(today, StringComparison.Ordinal));
        output.WriteLine($"{today}: {count} visitor{(count == 1 ? "" : "s")}");
    }
}
