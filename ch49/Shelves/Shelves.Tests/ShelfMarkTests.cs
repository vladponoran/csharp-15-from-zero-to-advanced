namespace Shelves.Tests;

public class ShelfMarkTests
{
    [Fact]
    public void Reads_the_three_parts() => Assert.Equal(new ShelfMark('B', 12, "HER"), ShelfMark.Parse("B 12 HER"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("B12HER")]
    [InlineData("b 12 HER")]
    [InlineData("B 12 HERB")]
    [InlineData("B 12  HER")]
    public void Refuses_what_is_not_a_mark(string? text) => Assert.False(ShelfMark.TryParse(text, out _));

    [Fact]
    public void Sorts_by_the_number_of_the_shelf_and_not_by_its_digits()
    {
        ShelfMark[] marks = [ShelfMark.Parse("B 12 HER"), ShelfMark.Parse("B 9 AUS"), ShelfMark.Parse("A 100 KIP")];
        Assert.Equal("A 100 KIP, B 9 AUS, B 12 HER", string.Join(", ", marks.Order()));
    }
}
