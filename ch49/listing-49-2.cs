// Listing 49.2: the same tests with xUnit
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class RulesTests
{
    [Fact]
    public void A_short_book_may_be_kept_for_two_weeks()
    {
        int days = Rules.LoanDays(120);

        Assert.Equal(14, days);
    }

    [Fact]
    public void A_long_book_may_be_kept_for_three_weeks()
    {
        int days = Rules.LoanDays(412);

        Assert.Equal(21, days);
    }

    [Fact]
    public void A_book_with_exactly_300_pages_is_long()
    {
        int days = Rules.LoanDays(300);

        Assert.Equal(21, days);
    }
}

public static class Rules
{
    // A book with 300 pages or more may be kept for three weeks, a shorter one for two.
    public static int LoanDays(int pages) => pages > 300 ? 21 : 14;
}
