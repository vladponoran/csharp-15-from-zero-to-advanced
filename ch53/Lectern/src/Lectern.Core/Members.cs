namespace Lectern;

public enum MemberKind { Adult, Child }

public sealed record Member(MemberId Id, string Name, MemberKind Kind, DateOnly Until, Money Owes);

// A place in the line for a title. Which copy it will be is not known yet.
public sealed record Hold(Ean Ean, MemberId For);
