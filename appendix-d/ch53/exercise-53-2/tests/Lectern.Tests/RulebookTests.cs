using static Lectern.Tests.Story;

namespace Lectern.Tests;

public class LendingTests
{
    [Fact]
    public void A_book_goes_out_for_three_weeks() =>
        new Story().When(new Lend(Dune1, Ana)).Brings(new CopyLent(Dune1, Ana, Day(21)));

    [Fact]
    public void A_game_goes_out_for_one_week() =>
        new Story().When(new Lend(Harbor, Ana)).Brings(new CopyLent(Harbor, Ana, Day(7)));

    [Fact]
    public void Nobody_can_borrow_what_somebody_else_has() =>
        new Story().Given(new Lend(Dune1, Ana)).When(new Lend(Dune1, Ion)).IsRefused(new NotAvailable(new OnLoan(Ana, Day(21), 0)));

    [Fact]
    public void A_child_borrows_three_things_at_most()
    {
        Story story = new Story().Given(new Lend(Dune1, Mia), new Lend(Emma, Mia), new Lend(Harbor, Mia));
        story.When(new Lend(Dune2, Mia)).IsRefused(new TooManyLoans(3));
        story.When(new Lend(Dune2, Ion)).Brings(new CopyLent(Dune2, Ion, Day(21)));
    }

    [Fact]
    public void A_card_is_valid_for_a_year_and_on_its_last_day()
    {
        new Story().After(366).When(new Lend(Emma, Ana)).Brings(new CopyLent(Emma, Ana, Day(366 + 21)));     // 2028 is a leap year
        new Story().After(367).When(new Lend(Emma, Ana)).IsRefused(new MembershipEnded(new DateOnly(2028, 3, 1)));
    }

    [Fact]
    public void An_unknown_number_is_refused()
    {
        new Story().When(new Lend(new CopyId(99), Ana)).IsRefused(new UnknownCopy(new CopyId(99)));
        new Story().When(new Lend(Dune1, new MemberId(99))).IsRefused(new UnknownMember(new MemberId(99)));
    }
}

public class ReturnTests
{
    [Theory]
    [InlineData(21, "EUR 0.00")]                                                // on the last day
    [InlineData(22, "EUR 0.20")]
    [InlineData(33, "EUR 2.40")]
    [InlineData(46, "EUR 5.00")]
    [InlineData(47, "EUR 5.00")]                                                // and never more
    public void Each_late_day_costs_something(int days, string fee)
    {
        Story story = new Story().Given(new Lend(Dune1, Ana)).After(days).Given(new Return(Dune1));
        Assert.Equal(fee, story.Library.Members[Ana].Owes.ToString());
    }

    [Fact]
    public void Children_never_pay() =>
        new Story().Given(new Lend(Dune1, Mia)).After(100).When(new Return(Dune1)).Brings(new CopyReturned(Dune1));

    [Fact]
    public void Who_owes_exactly_the_limit_may_still_borrow()
    {
        Story story = new Story().Given(new Lend(Dune1, Ana), new Lend(Emma, Ana)).After(46).Given(new Return(Dune1));
        story.When(new Lend(Dune1, Ana)).Brings(new CopyLent(Dune1, Ana, Day(46 + 21)));
        story.Given(new Return(Emma));
        story.When(new Lend(Emma, Ana)).IsRefused(new OwesTooMuch(new Money(10.00m)));
        story.Given(new Pay(Ana, new Money(7.50m)));
        story.When(new Lend(Emma, Ana)).Brings(new CopyLent(Emma, Ana, Day(46 + 21)));
    }

    [Fact]
    public void Nobody_pays_nothing_or_too_much()
    {
        Story story = new Story().Given(new Lend(Dune1, Ana)).After(33).Given(new Return(Dune1));
        story.When(new Pay(Ana, Money.Zero)).IsRefused(new WrongAmount(new Money(2.40m)));
        story.When(new Pay(Ana, new Money(2.41m))).IsRefused(new WrongAmount(new Money(2.40m)));
    }

    [Fact]
    public void A_fee_can_be_paid_with_one_decimal()                            // 2.40m - 2.4m has a minus sign
    {
        Story story = new Story().Given(new Lend(Dune1, Ana)).After(33).Given(new Return(Dune1), new Pay(Ana, new Money(2.4m)));
        Assert.Equal("EUR 0.00", story.Library.Members[Ana].Owes.ToString());
    }

    [Fact]
    public void A_lost_book_is_withdrawn_and_no_longer_on_loan()
    {
        Story story = new Story().Given(new Lend(Dune1, Ana));
        story.When(new Withdraw(Dune1, " ")).IsRefused(new ReasonMissing());
        story.Given(new Withdraw(Dune1, "lost"));
        Assert.Empty(story.Library.LoansOf(Ana));
        story.When(new Return(Dune1)).IsRefused(new NotOnLoan(Dune1));
        story.When(new Lend(Dune1, Ion)).IsRefused(new NotAvailable(new Withdrawn("lost")));
    }
}

public class RenewalTests
{
    [Fact]
    public void A_loan_can_be_renewed_twice()
    {
        Story story = new Story().Given(new Lend(Dune1, Ana)).After(10);
        story.When(new Renew(Dune1)).Brings(new LoanRenewed(Dune1, Day(31)));
        story.When(new Renew(Dune1)).Brings(new LoanRenewed(Dune1, Day(31)));
        story.When(new Renew(Dune1)).IsRefused(new TooManyRenewals(2));
    }

    [Fact]
    public void A_renewal_is_no_way_around_the_fee() =>
        new Story().Given(new Lend(Dune1, Ana)).After(24).When(new Renew(Dune1))
            .Brings(new FeeCharged(Ana, new Money(0.60m), Dune1), new LoanRenewed(Dune1, Day(24 + 21)));

    [Fact]
    public void Who_makes_others_wait_cannot_renew() =>
        new Story().Given(new Lend(Emma, Ana), new Reserve(EmmaNumber, Ion)).When(new Renew(Emma)).IsRefused(new OthersAreWaiting(1));
}

public class HoldTests
{
    [Fact]
    public void What_stands_on_the_shelf_is_not_reserved() =>
        new Story().Given(new Lend(Dune1, Ana)).When(new Reserve(DuneNumber, Ion)).IsRefused(new StandsOnShelf(Dune2));

    [Fact]
    public void A_returned_copy_goes_to_the_first_in_line()
    {
        Story story = new Story().Given(new Lend(Emma, Ana), new Reserve(EmmaNumber, Ion), new Reserve(EmmaNumber, Mia)).After(3);
        story.When(new Return(Emma)).Brings(new CopyReturned(Emma), new CopySetAside(Emma, Ion, Day(3 + 5)));
        story.When(new Lend(Emma, Mia)).IsRefused(new NotAvailable(new SetAside(Ion, Day(8))));
        story.When(new Lend(Emma, Ion)).Brings(new CopyLent(Emma, Ion, Day(3 + 21)));
        Assert.Equal([new Hold(EmmaNumber, Mia)], story.Library.Holds);
    }

    [Fact]
    public void Two_copies_left_behind_go_to_two_different_members()
    {
        Story story = new Story().Given(new Join("Eva Lazăr", MemberKind.Adult));
        var eva = new MemberId(4);
        story.Given(new Lend(Dune1, Ana), new Lend(Dune2, Ana), new Reserve(DuneNumber, Ion), new Reserve(DuneNumber, Mia), new Reserve(DuneNumber, eva));
        story.Given(new Return(Dune1), new Return(Dune2)).After(6);
        story.When(new CloseDay()).Brings(
            new CopyReleased(Dune1), new CopySetAside(Dune1, eva, Day(6 + 5)),
            new CopyReleased(Dune2));
        story.When(new CloseDay()).Brings();                                    // a second time, there is nothing left to do
    }

    [Fact]
    public void Who_cancels_makes_room_for_the_next()
    {
        Story story = new Story().Given(new Lend(Emma, Ana), new Reserve(EmmaNumber, Ion), new Reserve(EmmaNumber, Mia), new Return(Emma));
        story.When(new Cancel(EmmaNumber, Ion)).Brings(new CopyReleased(Emma), new CopySetAside(Emma, Mia, Day(5)));
        story.When(new Cancel(EmmaNumber, Ion)).IsRefused(new NoHold());
    }

    [Fact]
    public void Nobody_waits_twice_or_for_what_they_have()
    {
        Story story = new Story().Given(new Lend(Emma, Ana), new Reserve(EmmaNumber, Ion));
        story.When(new Reserve(EmmaNumber, Ion)).IsRefused(new AlreadyAsked());
        story.When(new Reserve(EmmaNumber, Ana)).IsRefused(new AlreadyAsked());
    }

    [Fact]
    public void A_new_copy_goes_to_the_first_in_line() =>
        new Story().Given(new Lend(Emma, Ana), new Reserve(EmmaNumber, Ion)).When(new AddCopy(EmmaNumber))
            .Brings(new CopyAdded(new CopyId(5), EmmaNumber), new CopySetAside(new CopyId(5), Ion, Day(5)));
}

public class CorrectionTests
{
    [Fact]
    public void A_loan_by_mistake_costs_nothing()
    {
        Story story = new Story().Given(new Lend(Dune1, Ion)).After(30);
        story.When(new UndoLoan(Dune1, "it was Ana")).Brings(new LoanUndone(Dune1, Ion, "it was Ana"));
        Assert.IsType<OnShelf>(story.Library.Copies[Dune1].State);
        story.When(new UndoLoan(Dune1, "it was Ana")).IsRefused(new NotOnLoan(Dune1));
    }

    [Fact]
    public void After_a_mistake_the_copy_goes_to_the_first_in_line() =>
        new Story().Given(new Lend(Emma, Ana), new Reserve(EmmaNumber, Mia)).When(new UndoLoan(Emma, "the wrong copy"))
            .Brings(new LoanUndone(Emma, Ana, "the wrong copy"), new CopySetAside(Emma, Mia, Day(5)));

    [Fact]
    public void A_fee_can_be_waived_but_not_more_than_the_fee()
    {
        Story story = new Story().Given(new Lend(Dune1, Ana)).After(33).Given(new Return(Dune1));
        story.When(new Waive(Ana, new Money(2.41m), "we were closed")).IsRefused(new WrongAmount(new Money(2.40m)));
        story.When(new Waive(Ana, new Money(2.4m), "we were closed")).Brings(new FeeWaived(Ana, new Money(2.40m), "we were closed"));
        Assert.Equal("EUR 0.00", story.Library.Members[Ana].Owes.ToString());
    }

    [Fact]
    public void A_correction_needs_a_reason()
    {
        Story story = new Story().Given(new Lend(Dune1, Ana));
        story.When(new UndoLoan(Dune1, " ")).IsRefused(new ReasonMissing());
        story.When(new Waive(Ana, new Money(1), "")).IsRefused(new ReasonMissing());
    }
}

public class MemberTests
{
    [Fact]
    public void Who_extends_early_loses_nothing() =>
        new Story().After(100).When(new Extend(Ana)).Brings(new MembershipExtended(Ana, new DateOnly(2029, 3, 1)));

    [Fact]
    public void Who_extends_late_does_not_pay_for_the_time_in_between() =>
        new Story().After(400).When(new Extend(Ana)).Brings(new MembershipExtended(Ana, new DateOnly(2029, 4, 4)));

    [Fact]
    public void Who_grows_up_may_borrow_more_and_has_to_pay()
    {
        Story story = new Story().Given(new Lend(Dune1, Mia), new Lend(Dune2, Mia), new Lend(Emma, Mia));
        story.When(new Lend(Harbor, Mia)).IsRefused(new TooManyLoans(3));
        story.When(new GrowUp(Mia)).Brings(new MemberGrewUp(Mia));
        story.When(new Lend(Harbor, Mia)).Brings(new CopyLent(Harbor, Mia, Day(7)));
        story.After(22).When(new Return(Dune1)).Brings(new CopyReturned(Dune1), new FeeCharged(Mia, new Money(0.20m), Dune1));
        story.When(new GrowUp(Mia)).IsRefused(new AlreadyAdult());
    }

    [Fact]
    public void Nobody_joins_without_a_name() => new Story().When(new Join("  ", MemberKind.Adult)).IsRefused(new NameMissing());

    [Fact]
    public void A_number_belongs_to_one_title() =>
        new Story().When(new AddTitle(new Book(DuneNumber, "Dune Messiah", 1969, "Frank Herbert", 256))).IsRefused(new TitleExists("Dune"));
}
