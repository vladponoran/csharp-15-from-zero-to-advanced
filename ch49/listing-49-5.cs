// Listing 49.5: the assertions that one needs most often
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using System.Globalization;
using Xunit;

public class AssertionTests
{
    private static readonly string[] titles = ["Dune", "Emma", "Kim"];

    [Fact]
    public void Values()
    {
        Assert.Equal(3, titles.Length);                        // expected first, actual second
        Assert.NotEqual("Emma", titles[0]);
        Assert.InRange(titles[0].Length, 1, 10);               // both ends belong to the range
        Assert.True(char.IsUpper(titles[0][0]), "a title begins with a capital letter");
        Assert.Equal(0.3, 0.1 + 0.2, tolerance: 1e-9);
        Assert.Equal(1.2346m, 1.23456m, precision: 4);         // both are rounded to four digits
    }

    [Fact]
    public void Texts()
    {
        string line = string.Create(CultureInfo.InvariantCulture, $"Dune: {9.5m:0.00}\r\n");
        Assert.StartsWith("Dune", line);
        Assert.Contains("9.50", line);
        Assert.DoesNotContain("Emma", line);
        Assert.Matches("^[A-Z][a-z]+: [0-9.]+", line);
        Assert.Equal("dune: 9.50\n", line, ignoreCase: true, ignoreLineEndingDifferences: true);
    }

    [Fact]
    public void Collections()
    {
        Assert.Equal(["Dune", "Emma", "Kim"], titles);         // element by element
        Assert.Contains("Kim", titles);
        Assert.All(titles, title => Assert.NotEmpty(title));
        Assert.Collection(titles,                              // exactly three elements, and one check for each
            first => Assert.Equal("Dune", first),
            second => Assert.StartsWith("E", second),
            third => Assert.Equal(3, third.Length));
        Assert.Distinct(titles);
    }

    [Fact]
    public void Assertions_that_return_something()
    {
        object found = new Book("Dune", 412);
        Book book = Assert.IsType<Book>(found);                // exactly this type; the result has it
        Assert.Equal(412, book.Pages);

        string only = Assert.Single(titles, title => title.StartsWith('K'));
        Assert.Equal("Kim", only);

        string? remark = "damaged";
        Assert.NotNull(remark);                                // afterwards, the compiler knows it, too
        Assert.Equal(7, remark.Length);
    }

    [Fact]
    public void Objects()
    {
        var book = new Book("Dune", 412);
        Book copy = book with { };
        Assert.Equal(book, copy);                              // records compare their contents
        Assert.NotSame(book, copy);                            // but these are two objects
        Assert.Null(titles.FirstOrDefault(title => title == "Ulysses"));
    }
}

public record Book(string Title, int Pages);
