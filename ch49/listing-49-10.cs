// Listing 49.10: mistakes that the compiler reports, thanks to the analyzers of xUnit
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

class HiddenTests
{
    [Fact]
    public void Nobody_finds_me() { }
}

public class WrongTests
{
    [Fact]
    public void A_fact_with_a_parameter(int pages) => Assert.True(pages > 0);

    [Theory]
    public void A_theory_without_data(int pages) => Assert.True(pages > 0);

    [Theory]
    [InlineData(300)]
    [InlineData("many", 21)]
    [InlineData(300, 21)]
    [InlineData(300, 21)]
    public void Data_that_does_not_fit(int pages, int days) => Assert.Equal(days, pages / 100 * 7);

    [Fact]
    public void Expected_and_actual()
    {
        int days = 14;
        Assert.Equal(days, 14);
        Assert.True(days == 14);
        Assert.Equal(true, days > 0);
        Assert.Equal(1, new[] { days }.Length);
    }

    public void Forgotten() => Assert.Equal(4, 2 + 2);
}
