namespace Lectern;

// The numbers in the rules. They are decided by the town, and not by the program.
public sealed record Policy(
    int BookDays = 21,
    int AudioBookDays = 14,
    int GameDays = 7,
    int FilmDays = 3,
    int AdultLimit = 5,
    int ChildLimit = 3,
    int Renewals = 2,
    int PickupDays = 5,
    decimal FeePerDay = 0.20m,
    decimal LargestFee = 5.00m,
    decimal DebtLimit = 5.00m)
{
    public int DaysFor(Title title) => title switch
    {
        Book => BookDays,
        AudioBook => AudioBookDays,
        Game => GameDays,
        Film => FilmDays,
    };

    public int LimitFor(MemberKind kind) => kind == MemberKind.Child ? ChildLimit : AdultLimit;

    // Children never pay.
    public Money FeeFor(MemberKind kind, DateOnly due, DateOnly today)
    {
        int late = today.DayNumber - due.DayNumber;
        return late <= 0 || kind == MemberKind.Child ? Money.Zero : new Money(Math.Min(late * FeePerDay, LargestFee));
    }
}
