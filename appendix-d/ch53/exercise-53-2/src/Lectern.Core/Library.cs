using System.Collections.Immutable;

namespace Lectern;

// The library at one moment. It never changes: each event leads to the next one.
public sealed record Library
{
    public static readonly Library Empty = new();

    private Library() { }

    public ImmutableDictionary<Ean, Title> Titles { get; private init; } = ImmutableDictionary<Ean, Title>.Empty;
    public ImmutableDictionary<CopyId, Copy> Copies { get; private init; } = ImmutableDictionary<CopyId, Copy>.Empty;
    public ImmutableDictionary<MemberId, Member> Members { get; private init; } = ImmutableDictionary<MemberId, Member>.Empty;
    public ImmutableList<Hold> Holds { get; private init; } = [];               // in the order in which they were placed

    public IEnumerable<Copy> CopiesOf(Ean ean) => Copies.Values.Where(copy => copy.Ean == ean).OrderBy(copy => copy.Id.Value);

    public IEnumerable<Copy> LoansOf(MemberId member) =>
        Copies.Values.Where(copy => copy.State is OnLoan loan && loan.By == member).OrderBy(copy => copy.Id.Value);

    public Library Apply(IEnumerable<Event> events) => events.Aggregate(this, (library, next) => library.Apply(next));

    // What an event changes. No rules here: the event has already happened.
    public Library Apply(Event happened) => happened switch
    {
        TitleAdded(var title) => this with { Titles = Titles.Add(title.Ean, title) },
        CopyAdded(var copy, var ean) => this with { Copies = Copies.Add(copy, new Copy(copy, Titles[ean].Ean, new OnShelf())) },
        CopyWithdrawn(var copy, var reason) => With(copy, new Withdrawn(reason)),

        MemberJoined(var id, var name, var kind, var until) => this with { Members = Members.Add(id, new Member(id, name, kind, until, Money.Zero)) },
        MembershipExtended(var id, var until) => With(Members[id] with { Until = until }),
        MemberGrewUp(var id) => With(Members[id] with { Kind = MemberKind.Adult }),

        CopyLent(var copy, var member, var due) => With(copy, new OnLoan(Members[member].Id, due, 0)),
        LoanRenewed(var copy, var due) => Copies[copy].State is OnLoan loan
            ? With(copy, loan with { Due = due, Renewals = loan.Renewals + 1 })
            : throw new InvalidOperationException($"the copy {copy} is not on loan"),
        CopyReturned(var copy) => With(copy, new OnShelf()),

        HoldPlaced(var ean, var member) => this with { Holds = Holds.Add(new Hold(Titles[ean].Ean, Members[member].Id)) },
        HoldCancelled(var ean, var member) => this with { Holds = Holds.Remove(new Hold(ean, member)) },
        CopySetAside(var copy, var member, var until) =>
            With(copy, new SetAside(member, until)) with { Holds = Holds.Remove(new Hold(Copies[copy].Ean, member)) },
        CopyReleased(var copy) => With(copy, new OnShelf()),

        FeeCharged(var id, var amount, _) => With(Members[id] with { Owes = Members[id].Owes + amount }),
        FeePaid(var id, var amount) => With(Members[id] with { Owes = Members[id].Owes - amount }),

        LoanUndone(var copy, _, _) => With(copy, new OnShelf()),
        FeeWaived(var id, var amount, _) => With(Members[id] with { Owes = Members[id].Owes - amount }),
    };

    private Library With(CopyId id, CopyState state) => this with { Copies = Copies.SetItem(id, Copies[id] with { State = state }) };

    private Library With(Member member) => this with { Members = Members.SetItem(member.Id, member) };
}
