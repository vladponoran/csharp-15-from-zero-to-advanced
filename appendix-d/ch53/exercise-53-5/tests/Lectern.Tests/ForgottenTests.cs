using static Lectern.Tests.Story;

namespace Lectern.Tests;

public class ForgottenTests
{
    private static readonly Ean unknown = (Ean)Ean.Parse("2000000000046").Value!;
    private static readonly DateOnly lastDay = new(2028, 3, 1);

    [Fact]
    public void Who_has_an_old_card_cannot_renew() =>
        new Story().After(360).Given(new Lend(Dune1, Ana)).After(10).When(new Renew(Dune1)).IsRefused(new MembershipEnded(lastDay));

    [Fact]
    public void Who_has_an_old_card_cannot_wait() =>
        new Story().Given(new Lend(Emma, Ana)).After(367).When(new Reserve(EmmaNumber, Ion)).IsRefused(new MembershipEnded(lastDay));

    [Fact]
    public void Nobody_waits_for_a_title_without_copies()
    {
        Story story = new Story().Given(new Withdraw(Emma, "damaged"));
        story.When(new Reserve(EmmaNumber, Ana)).IsRefused(new NoCopies());
    }

    [Fact]
    public void A_copy_behind_the_desk_is_not_withdrawn()
    {
        Story story = new Story().Given(new Lend(Emma, Ana), new Reserve(EmmaNumber, Ion), new Return(Emma));
        story.When(new Withdraw(Emma, "damaged")).IsRefused(new NotAvailable(new SetAside(Ion, Day(5))));
    }

    [Fact]
    public void Unknown_numbers_are_refused_everywhere()
    {
        var story = new Story();
        CopyId copy = new(99);
        MemberId member = new(99);
        foreach (Command command in (Command[])[new Withdraw(copy, "lost"), new Renew(copy), new Return(copy)])
        {
            story.When(command).IsRefused(new UnknownCopy(copy));
        }
        foreach (Command command in (Command[])[new Extend(member), new Reserve(EmmaNumber, member), new Pay(member, new Money(1))])
        {
            story.When(command).IsRefused(new UnknownMember(member));
        }
        foreach (Command command in (Command[])[new AddCopy(unknown), new Reserve(unknown, Ana)])
        {
            story.When(command).IsRefused(new UnknownTitle(unknown));
        }
        story.When(new Renew(Dune1)).IsRefused(new NotOnLoan(Dune1));
        story.When(new AddTitle(new Book(unknown, " ", 2020, "Eva Lazăr", 100))).IsRefused(new NameMissing());
    }
}
