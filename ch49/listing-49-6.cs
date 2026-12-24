// Listing 49.6: what a report looks like (every test fails on purpose)
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class FailingTests
{
    private static readonly string[] titles = ["Dune", "Emma", "Kim"];

    [Fact]
    public void Text() => Assert.Equal("The Left Hand of Darkness", "The Left Hand of Darknes");

    [Fact]
    public void List() => Assert.Equal(["Dune", "Kim", "Emma"], titles);

    [Fact]
    public void Truth() => Assert.True(titles.Contains("Ulysses"));

    [Fact]
    public void Truth_with_a_message() => Assert.True(titles.Contains("Ulysses"), "Ulysses should be on the shelf");

    [Fact]
    public void Search() => Assert.Contains("Ulysses", titles);

    [Fact]
    public void Each_element() => Assert.All(titles, title => Assert.Equal(4, title.Length));

    [Fact]
    public void Type() => Assert.IsType<Publication>(new Book("Dune", 412));

    [Fact]
    public void Several_at_once()
    {
        var book = new Book("Dune", 412);
        Assert.Multiple(
            () => Assert.Equal("Emma", book.Title),
            () => Assert.Equal(412, book.Pages),
            () => Assert.InRange(book.Pages, 1, 400));
    }
}

public record Publication(string Title);

public record Book(string Title, int Pages) : Publication(Title);
