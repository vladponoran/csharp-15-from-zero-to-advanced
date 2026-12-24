using System.Collections.Immutable;

namespace Lectern;

// All the rules of the library, and nothing else: no files, no clock, no text for people.
// The same library, command and day always lead to the same decision.
public sealed class Rulebook(Policy policy)
{
    public Decision Decide(Library library, Command command, DateOnly today) => command switch
    {
        AddTitle(var title) => NewTitle(library, title),
        AddCopy(var ean) => NewCopy(library, ean, today),
        Withdraw(var copy, var reason) => Withdrawal(library, copy, reason),
        Join(var name, var kind) => NewMember(library, name, kind, today),
        Extend(var member) => Extension(library, member, today),
        GrowUp(var member) => Growth(library, member),
        Lend(var copy, var member) => Loan(library, copy, member, today),
        Renew(var copy) => Renewal(library, copy, today),
        Return(var copy) => Arrival(library, copy, today),
        Reserve(var ean, var member) => NewHold(library, ean, member, today),
        Cancel(var ean, var member) => Cancellation(library, ean, member, today),
        Pay(var member, var amount) => Payment(library, member, amount),
        UndoLoan(var copy, var reason) => Undoing(library, copy, reason, today),
        Waive(var member, var amount, var reason) => Waiver(library, member, amount, reason),
        CloseDay => EndOfDay(library, today),
    };

    private static Decision NewTitle(Library library, Title title)
    {
        if (string.IsNullOrWhiteSpace(title.Name))
        {
            return new NameMissing();
        }
        return library.Titles.TryGetValue(title.Ean, out Title? existing) ? new TitleExists(existing.Name) : new Accepted(new TitleAdded(title));
    }

    private Decision NewCopy(Library library, Ean ean, DateOnly today)
    {
        if (!library.Titles.ContainsKey(ean))
        {
            return new UnknownTitle(ean);
        }
        var id = new CopyId(library.Copies.Count + 1);                          // no number disappears, so the next one is free
        return new Accepted([new CopyAdded(id, ean), .. NextInLine(library, id, ean, today)]);
    }

    private static Decision Withdrawal(Library library, CopyId id, string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            return new ReasonMissing();
        }
        if (!library.Copies.TryGetValue(id, out Copy? copy))
        {
            return new UnknownCopy(id);
        }
        return copy.State switch
        {
            OnShelf or OnLoan => new Accepted(new CopyWithdrawn(id, reason.Trim())),    // a reader can lose a book
            SetAside or Withdrawn => new NotAvailable(copy.State),
        };
    }

    private static Decision NewMember(Library library, string name, MemberKind kind, DateOnly today) =>
        string.IsNullOrWhiteSpace(name)
            ? new NameMissing()
            : new Accepted(new MemberJoined(new MemberId(library.Members.Count + 1), name.Trim(), kind, today.AddYears(1)));

    // Who extends early does not lose the days that are left.
    private static Decision Extension(Library library, MemberId id, DateOnly today) =>
        library.Members.TryGetValue(id, out Member? member)
            ? new Accepted(new MembershipExtended(id, (member.Until > today ? member.Until : today).AddYears(1)))
            : new UnknownMember(id);

    private static Decision Growth(Library library, MemberId id)
    {
        if (!library.Members.TryGetValue(id, out Member? member))
        {
            return new UnknownMember(id);
        }
        return member.Kind == MemberKind.Adult ? new AlreadyAdult() : new Accepted(new MemberGrewUp(id));
    }

    private Decision Loan(Library library, CopyId copyId, MemberId memberId, DateOnly today)
    {
        if (!library.Copies.TryGetValue(copyId, out Copy? copy))
        {
            return new UnknownCopy(copyId);
        }
        if (!library.Members.TryGetValue(memberId, out Member? member))
        {
            return new UnknownMember(memberId);
        }
        bool available = copy.State switch
        {
            OnShelf => true,
            SetAside(var reader, _) => reader == memberId,
            OnLoan or Withdrawn => false,
        };
        if (!available)
        {
            return new NotAvailable(copy.State);
        }
        if (member.Until < today)
        {
            return new MembershipEnded(member.Until);
        }
        if (member.Owes.Amount > policy.DebtLimit)
        {
            return new OwesTooMuch(member.Owes);
        }
        int limit = policy.LimitFor(member.Kind);
        if (library.LoansOf(memberId).Count() >= limit)
        {
            return new TooManyLoans(limit);
        }
        return new Accepted(new CopyLent(copyId, memberId, today.AddDays(policy.DaysFor(library.Titles[copy.Ean]))));
    }

    private Decision Renewal(Library library, CopyId id, DateOnly today)
    {
        if (!library.Copies.TryGetValue(id, out Copy? copy))
        {
            return new UnknownCopy(id);
        }
        if (copy.State is not OnLoan loan)
        {
            return new NotOnLoan(id);
        }
        Member member = library.Members[loan.By];
        if (member.Until < today)
        {
            return new MembershipEnded(member.Until);
        }
        if (library.Holds.Count(hold => hold.Ean == copy.Ean) is > 0 and var waiting)
        {
            return new OthersAreWaiting(waiting);
        }
        if (loan.Renewals >= policy.Renewals)
        {
            return new TooManyRenewals(policy.Renewals);
        }
        // The days that are already late are paid for. Otherwise, a renewal would be a way around the fee.
        return new Accepted(
            [.. Fee(member, copy, loan, today), new LoanRenewed(id, today.AddDays(policy.DaysFor(library.Titles[copy.Ean])))]);
    }

    private Decision Arrival(Library library, CopyId id, DateOnly today)
    {
        if (!library.Copies.TryGetValue(id, out Copy? copy))
        {
            return new UnknownCopy(id);
        }
        if (copy.State is not OnLoan loan)
        {
            return new NotOnLoan(id);
        }
        return new Accepted(
            [new CopyReturned(id), .. Fee(library.Members[loan.By], copy, loan, today), .. NextInLine(library, id, copy.Ean, today)]);
    }

    private static Decision NewHold(Library library, Ean ean, MemberId memberId, DateOnly today)
    {
        if (!library.Titles.ContainsKey(ean))
        {
            return new UnknownTitle(ean);
        }
        if (!library.Members.TryGetValue(memberId, out Member? member))
        {
            return new UnknownMember(memberId);
        }
        if (member.Until < today)
        {
            return new MembershipEnded(member.Until);
        }
        Copy[] copies = [.. library.CopiesOf(ean).Where(copy => copy.State is not Withdrawn)];
        if (copies is [])
        {
            return new NoCopies();
        }
        if (copies.FirstOrDefault(copy => copy.State is OnShelf) is Copy free)
        {
            return new StandsOnShelf(free.Id);
        }
        bool asked = library.Holds.Contains(new Hold(ean, memberId)) || copies.Any(copy => Holder(copy) == memberId);
        return asked ? new AlreadyAsked() : new Accepted(new HoldPlaced(ean, memberId));
    }

    private Decision Cancellation(Library library, Ean ean, MemberId memberId, DateOnly today)
    {
        if (library.Holds.Contains(new Hold(ean, memberId)))
        {
            return new Accepted(new HoldCancelled(ean, memberId));
        }
        return library.CopiesOf(ean).FirstOrDefault(copy => copy.State is SetAside && Holder(copy) == memberId) is Copy waiting
            ? new Accepted([new CopyReleased(waiting.Id), .. NextInLine(library, waiting.Id, ean, today)])
            : new NoHold();
    }

    private static Decision Payment(Library library, MemberId id, Money amount)
    {
        if (!library.Members.TryGetValue(id, out Member? member))
        {
            return new UnknownMember(id);
        }
        return amount == Money.Zero || amount > member.Owes ? new WrongAmount(member.Owes) : new Accepted(new FeePaid(id, amount));
    }

    // The loan should never have existed, so there is no fee. The copy goes on like any other copy that becomes free.
    private Decision Undoing(Library library, CopyId id, string reason, DateOnly today)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            return new ReasonMissing();
        }
        if (!library.Copies.TryGetValue(id, out Copy? copy))
        {
            return new UnknownCopy(id);
        }
        return copy.State is OnLoan loan
            ? new Accepted([new LoanUndone(id, loan.By, reason.Trim()), .. NextInLine(library, id, copy.Ean, today)])
            : new NotOnLoan(id);
    }

    // The same limits as for a payment. Only the event is a different one.
    private static Decision Waiver(Library library, MemberId id, Money amount, string reason) =>
        string.IsNullOrWhiteSpace(reason) ? new ReasonMissing()
            : Payment(library, id, amount) is Refusal refusal ? refusal
            : new Accepted(new FeeWaived(id, amount, reason.Trim()));

    // Two copies of one title can be left on the same evening. The second one must not go to the same member as the first.
    private Accepted EndOfDay(Library library, DateOnly today)
    {
        var events = ImmutableArray.CreateBuilder<Event>();
        foreach (Copy copy in library.Copies.Values.Where(copy => copy.State is SetAside aside && aside.Until < today).OrderBy(copy => copy.Id.Value))
        {
            Event[] next = [new CopyReleased(copy.Id), .. NextInLine(library, copy.Id, copy.Ean, today)];
            events.AddRange(next);
            library = library.Apply(next);                                      // only our own view of it: nothing has happened yet
        }
        return new Accepted(events.ToImmutable());
    }

    private Event[] Fee(Member member, Copy copy, OnLoan loan, DateOnly today) =>
        policy.FeeFor(member.Kind, loan.Due, today) is var fee && fee > Money.Zero ? [new FeeCharged(member.Id, fee, copy.Id)] : [];

    // A copy becomes free: if somebody waits for the title, it goes behind the desk and not back to the shelf.
    private Event[] NextInLine(Library library, CopyId copy, Ean ean, DateOnly today) =>
        library.Holds.Find(hold => hold.Ean == ean) is Hold first ? [new CopySetAside(copy, first.For, today.AddDays(policy.PickupDays))] : [];

    private static MemberId? Holder(Copy copy) => copy.State switch
    {
        OnLoan loan => loan.By,
        SetAside aside => aside.For,
        OnShelf or Withdrawn => null,
    };
}
