namespace Library.Tests;

public class RulesTests
{
    private static Book Book(int pages = 300, int year = 1990, string author = "Popescu") => new("978-0000000002", "Title", author, year, pages);

    public static IEnumerable<TheoryDataRow<Publication, string>> Places =>
    [
        new(Book(pages: 1001, year: 1815), "reference"),
        new(Book(pages: 1000, year: 1815), "classics, Popescu"),
        new(Book(year: 1899, author: "Herbert"), "classics, Herbert"),
        new(Book(year: 1900), "general"),
        new(Book(author: "ASIMOV"), "science fiction"),
        new(new Magazine("0027-9358", 1, "National Geographic", 1888, 98), "first issues"),
        new(new Magazine("0027-9358", 2, "National Geographic", 1888, 98), "periodicals"),
    ];

    [Theory]
    [MemberData(nameof(Places))]
    public void Shelf(Publication item, string expected) => Assert.Equal(expected, Rules.Shelf(item));

    [Theory]
    [InlineData(800, false, 21)]
    [InlineData(800, true, 14)]
    [InlineData(801, false, 28)]
    [InlineData(801, true, 28)]
    public void Loan_days(int pages, bool warned, int expected) => Assert.Equal(expected, Rules.LoanDays(Book(pages), warned));

    [Theory]
    [InlineData(400, -1, "overdue")]
    [InlineData(400, 0, "due today")]
    [InlineData(400, 3, "due soon")]
    [InlineData(400, 4, "on time")]
    [InlineData(401, 7, "due soon, and it is a long book")]
    [InlineData(401, 8, "on time")]
    public void Urgency(int pages, int daysLeft, string expected)
    {
        var loan = new Loan(Book(pages), Samples.Ana, Samples.Today.AddDays(daysLeft));
        Assert.Equal(expected, Rules.Urgency(loan, Samples.Today));
    }
}
