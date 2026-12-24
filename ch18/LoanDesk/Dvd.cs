namespace LoanDesk;

// Takes LoanDays and Status from IReservable, the most specific implementation.
public class Dvd(string id, string title) : LoanItem(id, title), IReservable
{
    public string? ReservedBy { get; private set; }

    public void Reserve(string member)
    {
        if (Borrower is null)
        {
            throw new InvalidOperationException($"{Title} is available: lend it instead of reserving it.");
        }
        ReservedBy = member;
    }
}
