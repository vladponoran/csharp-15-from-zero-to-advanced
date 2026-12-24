namespace LoanDesk;

// The contract that the loan desk relies on. Classes from any hierarchy may implement it.
public interface ILoanable
{
    string Id { get; }
    string Title { get; }
    string? Borrower { get; }

    void Lend(string borrower);
    void Return();

    // Defaults, added after the first version; implementations may replace them.
    int LoanDays => 14;
    decimal DailyFine => 0.10m;

    string Status() => Borrower is null ? "available" : $"lent to {Borrower}";

    // Not meant to be replaced: the fine always follows from DailyFine.
    sealed decimal FineFor(int daysLate) => daysLate <= 0 ? 0 : daysLate * DailyFine;

    // A static helper that works with any implementation.
    static ILoanable? Find(ILoanable[] items, string id)
    {
        foreach (ILoanable item in items)
        {
            if (string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase))
            {
                return item;
            }
        }
        return null;
    }
}
