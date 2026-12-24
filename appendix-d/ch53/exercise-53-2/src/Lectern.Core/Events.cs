using System.Text.Json.Serialization;

namespace Lectern;

// Everything that can happen in the library. An event is a fact: it is never refused, changed or deleted.
// The names in quotation marks are written into the file. They stay, even if a class gets another name.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "event")]
[JsonDerivedType(typeof(TitleAdded), "title added")]
[JsonDerivedType(typeof(CopyAdded), "copy added")]
[JsonDerivedType(typeof(CopyWithdrawn), "copy withdrawn")]
[JsonDerivedType(typeof(MemberJoined), "member joined")]
[JsonDerivedType(typeof(MembershipExtended), "membership extended")]
[JsonDerivedType(typeof(MemberGrewUp), "member grew up")]
[JsonDerivedType(typeof(CopyLent), "copy lent")]
[JsonDerivedType(typeof(LoanRenewed), "loan renewed")]
[JsonDerivedType(typeof(CopyReturned), "copy returned")]
[JsonDerivedType(typeof(HoldPlaced), "hold placed")]
[JsonDerivedType(typeof(HoldCancelled), "hold cancelled")]
[JsonDerivedType(typeof(CopySetAside), "copy set aside")]
[JsonDerivedType(typeof(CopyReleased), "copy released")]
[JsonDerivedType(typeof(FeeCharged), "fee charged")]
[JsonDerivedType(typeof(FeePaid), "fee paid")]
[JsonDerivedType(typeof(LoanUndone), "loan undone")]
[JsonDerivedType(typeof(FeeWaived), "fee waived")]
public closed record Event;

public sealed record TitleAdded(Title Title) : Event;
public sealed record CopyAdded(CopyId Copy, Ean Ean) : Event;
public sealed record CopyWithdrawn(CopyId Copy, string Reason) : Event;

public sealed record MemberJoined(MemberId Member, string Name, MemberKind Kind, DateOnly Until) : Event;
public sealed record MembershipExtended(MemberId Member, DateOnly Until) : Event;
public sealed record MemberGrewUp(MemberId Member) : Event;

public sealed record CopyLent(CopyId Copy, MemberId Member, DateOnly Due) : Event;
public sealed record LoanRenewed(CopyId Copy, DateOnly Due) : Event;
public sealed record CopyReturned(CopyId Copy) : Event;

public sealed record HoldPlaced(Ean Ean, MemberId Member) : Event;
public sealed record HoldCancelled(Ean Ean, MemberId Member) : Event;
public sealed record CopySetAside(CopyId Copy, MemberId Member, DateOnly Until) : Event;     // the member leaves the line
public sealed record CopyReleased(CopyId Copy) : Event;                                     // nobody has picked it up

public sealed record FeeCharged(MemberId Member, Money Amount, CopyId Copy) : Event;
public sealed record FeePaid(MemberId Member, Money Amount) : Event;

public sealed record LoanUndone(CopyId Copy, MemberId Member, string Reason) : Event;       // the loan was a mistake, and still it stays in the history
public sealed record FeeWaived(MemberId Member, Money Amount, string Reason) : Event;       // the member owes less, but nobody has paid
