using static Lectern.Tests.Story;

namespace Lectern.Tests;

public class DeskTests
{
    [Fact]
    public void What_cannot_be_written_has_not_happened()
    {
        var story = new Story();
        story.Store.IsFull = true;
        Assert.Throws<IOException>(() => story.When(new Lend(Dune1, Ana)));
        Assert.IsType<OnShelf>(story.Library.Copies[Dune1].State);

        story.Store.IsFull = false;
        story.When(new Lend(Dune1, Ion)).Brings(new CopyLent(Dune1, Ion, Day(21)));
    }

    [Fact]
    public void A_refusal_is_not_written_down()
    {
        var story = new Story();
        int before = story.Store.Entries.Count;
        story.When(new Return(Dune1)).IsRefused(new NotOnLoan(Dune1));
        story.When(new CloseDay()).Brings();
        Assert.Equal(before, story.Store.Entries.Count);
    }

    [Fact]
    public void New_rules_do_not_change_the_past()
    {
        Story story = new Story().Given(new Lend(Dune1, Ana));
        Desk desk = story.Reopen(new Policy(BookDays: 28));
        Assert.Equal(new OnLoan(Ana, Day(21), 0), desk.Library.Copies[Dune1].State);
        desk.Handle(new Lend(Dune2, Ana)).Brings(new CopyLent(Dune2, Ana, Day(28)));
    }

    [Fact]
    public void Entries_that_make_no_sense_are_a_problem()
    {
        var store = new MemoryStore();
        store.Append(new Entry(DateTimeOffset.UnixEpoch, [new CopyReturned(Dune1)]));
        var problem = Assert.IsType<Problem>(Desk.Open(store, new Rulebook(new Policy()), TimeProvider.System).Value);
        Assert.StartsWith("entry 1 does not fit", problem.Message);
    }
}
