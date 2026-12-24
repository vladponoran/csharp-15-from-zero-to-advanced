// Exercise 49.1: the edges of a price list
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using System.Globalization;
using Xunit;

public class PostageTests
{
    [Theory]
    [InlineData(50, "2.00")]
    [InlineData(500, "4.50")]
    [InlineData(3000, "9.00")]
    public void Price_inside_the_country(int grams, string expected) =>
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), Postage.For(grams, abroad: false));
}

public static class Postage
{
    public static decimal For(int grams, bool abroad)
    {
        decimal price = grams switch
        {
            < 100 => 2.00m,
            <= 1000 => 4.50m,
            <= 5000 => 9.00m,
            _ => throw new ArgumentOutOfRangeException(nameof(grams)),
        };
        return abroad ? 2 * price : price;
    }
}
