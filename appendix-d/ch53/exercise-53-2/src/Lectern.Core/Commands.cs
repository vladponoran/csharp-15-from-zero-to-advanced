namespace Lectern;

// What somebody would like to do. A command is a wish: the rules decide what becomes of it.
public closed record Command;

public sealed record AddTitle(Title Title) : Command;
public sealed record AddCopy(Ean Ean) : Command;
public sealed record Withdraw(CopyId Copy, string Reason) : Command;

public sealed record Join(string Name, MemberKind Kind) : Command;
public sealed record Extend(MemberId Member) : Command;
public sealed record GrowUp(MemberId Member) : Command;

public sealed record Lend(CopyId Copy, MemberId Member) : Command;
public sealed record Renew(CopyId Copy) : Command;
public sealed record Return(CopyId Copy) : Command;

public sealed record Reserve(Ean Ean, MemberId Member) : Command;
public sealed record Cancel(Ean Ean, MemberId Member) : Command;

public sealed record Pay(MemberId Member, Money Amount) : Command;

public sealed record UndoLoan(CopyId Copy, string Reason) : Command;            // it was typed in by mistake
public sealed record Waive(MemberId Member, Money Amount, string Reason) : Command;

public sealed record CloseDay : Command;                                        // every evening: what was not picked up goes on
