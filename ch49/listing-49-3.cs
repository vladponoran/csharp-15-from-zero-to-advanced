// Listing 49.3: a mistake that a reader has reported, written down as a test
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class FineTests
{
    private static readonly DateOnly due = new(2027, 3, 22);

    [Fact]
    public void Two_days_late_cost_fifty_cents() => Assert.Equal(0.50m, Fines.For(due, due.AddDays(2)));

    [Fact]
    public void On_the_last_day_there_is_no_fine() => Assert.Equal(0m, Fines.For(due, due));

    // Reported by Ana on March 21: "I brought the book back early, and now you owe me 25 cents."
    [Fact]
    public void Whoever_comes_early_pays_nothing() => Assert.Equal(0m, Fines.For(due, due.AddDays(-1)));
}

public static class Fines
{
    public static decimal For(DateOnly due, DateOnly returned) => (returned.DayNumber - due.DayNumber) * 0.25m;
}
