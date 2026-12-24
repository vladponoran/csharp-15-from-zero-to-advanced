namespace Lectern;

// One object on a shelf: it has a label with a number, and it is always in exactly one state.
public sealed record Copy(CopyId Id, Ean Ean, CopyState State);

public closed record CopyState;
public sealed record OnShelf : CopyState;
public sealed record OnLoan(MemberId By, DateOnly Due, int Renewals) : CopyState;
public sealed record SetAside(MemberId For, DateOnly Until) : CopyState;        // behind the desk, for the first member in line
public sealed record Withdrawn(string Reason) : CopyState;                      // lost, damaged, sold: the number is never used again
