// Listing 49.8: one test for many cases
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using System.Globalization;
using Xunit;

public class RulesTests
{
    [Theory]
    [InlineData(1, 14)]
    [InlineData(299, 14)]
    [InlineData(300, 21)]
    [InlineData(301, 21)]
    [InlineData(800, 21)]
    [InlineData(801, 28)]
    public void The_length_of_a_loan(int pages, int days) => Assert.Equal(days, Rules.LoanDays(pages));

    [Theory]
    [InlineData(0, "0")]
    [InlineData(3, "0.75")]                                        // a text, because an attribute cannot contain a decimal
    [InlineData(1000, "10")]
    public void The_fine(int daysLate, string fine) =>
        Assert.Equal(decimal.Parse(fine, CultureInfo.InvariantCulture), Rules.Fine(daysLate));

    [Theory]
    [InlineData("dune", "Dune")]
    [InlineData("", "")]
    [InlineData(null, "")]
    [InlineData("war and peace", "War And Peace", Label = "every word")]
    public void A_title_for_the_shelf(string? typed, string shown) => Assert.Equal(shown, Rules.Title(typed));
}

public static class Rules
{
    public static int LoanDays(int pages) => pages switch { >= 800 => 28, >= 300 => 21, _ => 14 };

    public static decimal Fine(int daysLate) => Math.Min(daysLate * 0.25m, 10m);

    public static string Title(string? text) =>
        string.Join(' ', (text ?? "").Split(' ').Select(word => word is [var first, .. var rest] ? char.ToUpperInvariant(first) + rest : ""));
}
