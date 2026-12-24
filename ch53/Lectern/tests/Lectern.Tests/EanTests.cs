namespace Lectern.Tests;

public class EanTests
{
    [Theory]
    [InlineData("9780441013593")]
    [InlineData("978-0-441-01359-3")]
    [InlineData("978 0441013593")]
    public void Hyphens_and_spaces_make_no_difference(string text) => Assert.Equal("9780441013593", Assert.IsType<Ean>(Ean.Parse(text).Value).Digits);

    [Theory]
    [InlineData("9780441013594", "9780441013594 has a wrong digit")]
    [InlineData("978044101359", "'978044101359' does not have 13 digits")]
    [InlineData("978044101359x", "'978044101359x' does not have 13 digits")]
    [InlineData("", "'' does not have 13 digits")]
    public void A_wrong_number_is_a_problem(string text, string expected) => Assert.Equal(new Problem(expected), Ean.Parse(text).Value);
}
