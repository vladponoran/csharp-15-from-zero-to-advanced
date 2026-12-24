// Listing 49.9: cases that do not fit into an attribute
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class ShelfTests
{
    // A public static member. The type of each row says which arguments the test needs.
    public static IEnumerable<TheoryDataRow<Publication, string>> Places =>
    [
        new(new Book("Dune", 1965, 412), "general"),
        new(new Book("Emma", 1815, 474), "classics"),
        new(new Book("The Lord of the Rings", 1954, 1178), "reference") { Label = "a very long book" },
        new(new Magazine("National Geographic", 1888, 1), "first issues"),
        new(new Magazine("National Geographic", 1888, 7), "periodicals") { Skip = "the rule for old magazines is not decided" },
    ];

    [Theory]
    [MemberData(nameof(Places))]
    public void Place(Publication item, string expected) => Assert.Equal(expected, Shelves.For(item));

    // Every combination of the values: 3 * 2 tests
    public static MatrixTheoryData<int, bool> Combinations => new([1, 400, 2000], [false, true]);

    [Theory]
    [MemberData(nameof(Combinations))]
    public void A_warned_member_never_gets_more_time(int pages, bool magazine)
    {
        Publication item = magazine ? new Magazine("M", 2000, pages) : new Book("B", 2000, pages);
        Assert.True(Shelves.Days(item, warned: true) <= Shelves.Days(item, warned: false));
    }
}

public closed record Publication(string Title, int Year);

public record Book(string Title, int Year, int Pages) : Publication(Title, Year);

public record Magazine(string Title, int Year, int Issue) : Publication(Title, Year);

public static class Shelves
{
    public static string For(Publication item) => item switch
    {
        Book { Pages: > 1000 } => "reference",
        Book { Year: < 1900 } => "classics",
        Book => "general",
        Magazine { Issue: 1 } => "first issues",
        Magazine => "periodicals",
    };

    public static int Days(Publication item, bool warned) => (item, warned) switch
    {
        (Magazine, _) => 7,
        (Book, true) => 14,
        (Book { Pages: > 800 }, false) => 28,
        (Book, false) => 21,
    };
}
