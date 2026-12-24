using System.Globalization;

namespace Library.Tests;

public class LendingDeskTests
{
    private readonly KeyedStore<string, Book> books = Samples.NewStore();
    private readonly LendingDesk desk;

    public LendingDeskTests() => desk = new LendingDesk(books, [Samples.Kim.Isbn], Fines.PerDay(0.25m));

    private string Lend(Book book, Member member, int day = 0) => desk.Lend(book.Isbn, member, Samples.Today.AddDays(day));

    private string Return(Book book, int day) => desk.Return(book.Isbn, Samples.Today.AddDays(day));

    [Fact]
    public void A_book_on_loan_stays_in_the_store()
    {
        Lend(Samples.Dune, Samples.Ana);
        Assert.Equal(new Problem("Dune (1965) stays in the store: it is on loan to Ana"), books.Remove(Samples.Dune.Isbn).Value);
        Assert.Equal("Dune returned", Return(Samples.Dune, day: 2));             // the desk still works
    }

    [Fact]
    public void After_its_return_a_book_can_be_removed()
    {
        Lend(Samples.Dune, Samples.Ana);
        Return(Samples.Dune, day: 2);
        Assert.Equal(Samples.Dune, books.Remove(Samples.Dune.Isbn).Value);
        Assert.Equal("no book with the ISBN 978-0441013593", Lend(Samples.Dune, Samples.Ion, day: 3));
    }

    [Fact]
    public void A_returned_book_goes_to_the_first_reader_in_line_and_stays_in_the_store()
    {
        Lend(Samples.Dune, Samples.Ana);
        Lend(Samples.Dune, Samples.Ion);
        Lend(Samples.Dune, Samples.Mara);

        Return(Samples.Dune, day: 5);

        Assert.Equal(new Loan(Samples.Dune, Samples.Ion, Samples.Today.AddDays(5 + 21)), Assert.Single(desk.Loans()));
        Assert.Equal([Samples.Mara], desk.Waiting(Samples.Dune.Isbn));
        Assert.IsType<Problem>(books.Remove(Samples.Dune.Isbn).Value);
    }

    [Theory]
    [InlineData(21, "0.00")]                                                   // on the last day
    [InlineData(22, "0.25")]
    [InlineData(31, "2.50")]
    public void Only_a_late_return_costs_something(int day, string expected)
    {
        var fines = new List<Money>();
        desk.Activity += (_, e) => { if (e.Kind == DeskEventKind.Fine) { fines.Add(e.Fine); } };
        Lend(Samples.Dune, Samples.Ana);

        Return(Samples.Dune, day);

        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), fines.Sum(fine => fine.Amount));
    }

    [Fact]
    public void Who_was_warned_gets_the_next_book_for_a_shorter_time()
    {
        Lend(Samples.Dune, Samples.Ana);
        Assert.Single(desk.Overdue(Samples.Today.AddDays(22)));
        Assert.Equal("lent: Emma to Ana, due 2027-04-06", Lend(Samples.Emma, Samples.Ana, day: 22));
    }

    [Fact]
    public void A_listener_that_fails_does_not_stop_the_others()
    {
        var heard = new List<string>();
        desk.Activity += (_, _) => throw new IOException("the printer is out of paper");
        desk.Activity += (_, e) => heard.Add(e.Message);

        Lend(Samples.Dune, Samples.Ana);

        Assert.Equal(["Ana borrowed Dune"], heard);
        Assert.IsType<IOException>(Assert.Single(desk.ListenerFailures!.InnerExceptions));
    }

    [Fact]
    public void A_reference_book_is_not_lent()
    {
        Assert.Equal("Kim is for reference only", Lend(Samples.Kim, Samples.Ana));
        Assert.Empty(desk.Loans());
    }
}
