// Listing 49.15: the same test in several cultures
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using System.Globalization;
using Xunit;

public class LabelTests
{
    [CulturedFact(["en-US", "ro-RO", "tr-TR"])]
    public void The_price() => Assert.Equal("Dune: 9.50", Labels.Price("Dune", 9.5m));

    [CulturedTheory(["en-US", "ro-RO", "tr-TR"])]
    [InlineData("Dune", "DUNE")]
    [InlineData("Middlemarch", "MIDDLEMARCH")]
    public void The_heading(string title, string expected) => Assert.Equal(expected, Labels.Heading(title));
}

public static class Labels
{
    public static string Price(string title, decimal price) => string.Create(CultureInfo.InvariantCulture, $"{title}: {price:0.00}");

    public static string Heading(string title) => title.ToUpper();
}
