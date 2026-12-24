namespace LoanDesk;

// Shared code for the items of the collection. Classes that cannot derive from it implement ILoanable directly.
public abstract class LoanItem : ILoanable
{
    protected LoanItem(string id, string title)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("An item needs an id.", nameof(id));
        }
        Id = id;
        Title = title;
    }

    public string Id { get; }
    public string Title { get; }
    public string? Borrower { get; private set; }

    public void Lend(string borrower)
    {
        if (Borrower is not null)
        {
            throw new InvalidOperationException($"{Title} is already lent to {Borrower}.");
        }
        Borrower = borrower;
    }

    public void Return() => Borrower = null;

    public override string ToString() => $"{Id} {Title}";
}
