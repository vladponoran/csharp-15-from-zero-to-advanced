// Exercise 49.1: the edges of a price list
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using System.Globalization;
using Xunit;

public class PostageTests
{
    [Theory]
    [InlineData(1, "2.00")]
    [InlineData(100, "2.00")]                    // both sides of each boundary
    [InlineData(101, "4.50")]
    [InlineData(1000, "4.50")]
    [InlineData(1001, "9.00")]
    [InlineData(5000, "9.00")]
    public void Price_inside_the_country(int grams, string expected) =>
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), Postage.For(grams, abroad: false));

    [Fact]
    public void Abroad_costs_twice_as_much() => Assert.Equal(9.00m, Postage.For(500, abroad: true));

    [Theory]
    [InlineData(5001)]
    [InlineData(0)]
    [InlineData(-1)]
    public void Weights_without_a_price(int grams) =>
        Assert.Throws<ArgumentOutOfRangeException>("grams", () => Postage.For(grams, abroad: false));
}

public static class Postage
{
    public static decimal For(int grams, bool abroad)
    {
        decimal price = grams switch
        {
            <= 0 => throw new ArgumentOutOfRangeException(nameof(grams)),
            <= 100 => 2.00m,
            <= 1000 => 4.50m,
            <= 5000 => 9.00m,
            _ => throw new ArgumentOutOfRangeException(nameof(grams)),
        };
        return abroad ? 2 * price : price;
    }
}
