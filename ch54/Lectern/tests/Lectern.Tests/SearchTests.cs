using static Lectern.Tests.Story;

namespace Lectern.Tests;

public class SearchTests
{
    private readonly Story story = new Story().Given(
        new AddTitle(new Book((Ean)Ean.Parse("2000000000022").Value!, "The Making of Dune", 1984, "Ștefan Ene", 300)));

    private string[] Find(string text) => [.. story.Library.Find(text).Select(hit => hit.Title.Name)];

    [Theory]
    [InlineData("dune", "Dune|The Making of Dune")]                             // the name that begins with it comes first
    [InlineData("herb DUNE", "Dune")]                                           // every word, in any order, the author as well
    [InlineData("stefan", "The Making of Dune")]                                // without ș on the keyboard
    [InlineData("", "Dune|Emma|Harbor Master|The Making of Dune")]
    [InlineData("chess", "")]
    public void Every_word_has_to_fit(string text, string expected) => Assert.Equal(expected, string.Join('|', Find(text)));

    [Fact]
    public void A_hit_says_when_the_next_copy_comes_back()
    {
        story.Given(new Lend(Dune2, Ana)).After(4).Given(new Lend(Dune1, Ion));
        Hit dune = story.Library.Find("dune").First();
        Assert.Equal((2, 0, Day(21)), (dune.Copies, dune.OnShelf, dune.NextBack));
        Hit making = story.Library.Find("making").Single();
        Assert.Equal((0, 0, null), (making.Copies, making.OnShelf, making.NextBack));
    }

    [Fact]
    public void An_account_shows_the_place_in_line()
    {
        story.Given(new Lend(Emma, Ana), new Reserve(EmmaNumber, Ion), new Reserve(EmmaNumber, Mia));
        Assert.Equal(("Emma", 2), story.Library.AccountOf(Mia)!.Waiting.Select(waiting => (waiting.Title.Name, waiting.Place)).Single());
        Assert.Null(story.Library.AccountOf(new MemberId(99)));
    }

    [Fact]
    public void The_longest_delay_comes_first()
    {
        story.Given(new Lend(Dune1, Ana)).After(2).Given(new Lend(Harbor, Ion)).After(20);
        Assert.Equal([("Harbor Master", 13), ("Dune", 1)], story.Library.LateLoans(story.Desk.Today).Select(late => (late.Title.Name, late.Days)));
    }

    [Fact]
    public void Popularity_counts_the_loans_of_all_the_copies()
    {
        story.Given(new Lend(Emma, Ana), new Return(Emma), new Lend(Dune1, Ana), new Lend(Dune2, Ion), new Return(Dune1), new Lend(Dune1, Mia));
        Assert.Equal([("Dune", 3), ("Emma", 1)], story.Desk.History.MostPopular(story.Library).Select(pair => (pair.Title.Name, pair.Loans)));
    }

    [Fact]
    public void A_loan_by_mistake_does_not_count()
    {
        story.Given(new Lend(Dune1, Ana), new UndoLoan(Dune1, "the wrong copy"), new Lend(Dune2, Ana), new Lend(Emma, Ion), new UndoLoan(Emma, "the wrong card"));
        Assert.Equal([("Dune", 1)], story.Desk.History.MostPopular(story.Library).Select(pair => (pair.Title.Name, pair.Loans)));
    }
}
