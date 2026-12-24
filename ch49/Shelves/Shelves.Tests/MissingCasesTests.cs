namespace Shelves.Tests;

public class MissingCasesTests
{
    [Theory]
    [InlineData("B twelve HER")]
    [InlineData("B 12 H3R")]
    public void Refuses_a_wrong_part(string text) => Assert.False(ShelfMark.TryParse(text, out _));

    [Fact]
    public void Parse_names_the_wrong_text() =>
        Assert.Equal("'here' is not a shelf mark", Assert.Throws<FormatException>(() => ShelfMark.Parse("here")).Message);

    [Fact]
    public void Two_books_on_one_shelf_are_sorted_by_their_letters() =>
        Assert.True(ShelfMark.Parse("B 12 ASI").CompareTo(ShelfMark.Parse("B 12 HER")) < 0);
}
