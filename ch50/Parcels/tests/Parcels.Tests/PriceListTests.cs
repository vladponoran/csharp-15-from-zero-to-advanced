using System.Globalization;

namespace Parcels.Tests;

public class PriceListTests
{
    [Theory]
    [InlineData("RO", 100, "2.00")]
    [InlineData("RO", 101, "4.50")]
    [InlineData("HU", 100, "4.00")]
    [InlineData("IT", 5000, "27.00")]
    public void Weight_and_country_decide(string country, int grams, string expected) =>
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), PriceList.For(new Parcel("Ana", country, grams)));

    [Fact]
    public void Our_own_country_is_the_cheapest() => Assert.Equal(1, Zones.FactorFor("RO"));      // internal in Parcels
}
