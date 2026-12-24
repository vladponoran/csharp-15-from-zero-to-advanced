namespace LoanDesk;

// Items that members can reserve while they are lent. Reserved items are lent for a shorter time.
public interface IReservable : ILoanable
{
    string? ReservedBy { get; }
    void Reserve(string member);

    int ILoanable.LoanDays => 7;                    // overrides the default of ILoanable

    string ILoanable.Status()
    {
        string status = Borrower is null ? "available" : $"lent to {Borrower}";
        return ReservedBy is null ? status : $"{status}, reserved by {ReservedBy}";
    }
}
