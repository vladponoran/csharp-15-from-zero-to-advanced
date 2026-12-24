namespace Shelves.Tests;

public class AuthorLettersTests
{
    [Theory]
    [InlineData("Frank Herbert", "HER")]
    [InlineData("Liu Bo", "BOX")]
    [InlineData("Flann O'Brien", "OBR")]
    [InlineData("", "XXX")]
    public void Come_from_the_last_name(string author, string expected) =>
        Assert.Equal(expected, AuthorLetters.From(author));            // internal in Shelves, visible here
}
