using System.Collections.Immutable;

namespace Lectern;

// The answer to a command: these things happen, all of them or none, or there is a reason why not.
public sealed record Accepted(params ImmutableArray<Event> Events);

public union Decision(Accepted, Refusal);

public closed record Refusal;

public sealed record UnknownTitle(Ean Ean) : Refusal;
public sealed record UnknownCopy(CopyId Copy) : Refusal;
public sealed record UnknownMember(MemberId Member) : Refusal;

public sealed record NameMissing : Refusal;
public sealed record TitleExists(string Name) : Refusal;

public sealed record MembershipEnded(DateOnly On) : Refusal;
public sealed record OwesTooMuch(Money Owes) : Refusal;
public sealed record TooManyLoans(int Limit) : Refusal;
public sealed record NotAvailable(CopyState State) : Refusal;                   // the state says who has the copy, and until when

public sealed record NotOnLoan(CopyId Copy) : Refusal;
public sealed record TooManyRenewals(int Limit) : Refusal;
public sealed record OthersAreWaiting(int Count) : Refusal;

public sealed record StandsOnShelf(CopyId Copy) : Refusal;                      // nobody has to wait for it
public sealed record NoCopies : Refusal;
public sealed record AlreadyAsked : Refusal;
public sealed record NoHold : Refusal;

public sealed record WrongAmount(Money Owes) : Refusal;
public sealed record ReasonMissing : Refusal;
public sealed record AlreadyAdult : Refusal;
