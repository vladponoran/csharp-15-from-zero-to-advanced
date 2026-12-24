namespace LoanDesk;

// Equipment: not part of the collection's hierarchy, and known to the inventory under another number.
public class Laptop(string tag, int assetNumber, decimal value) : ILoanable, IAsset
{
    string ILoanable.Id => $"LT-{tag}";             // two members called Id, with different types:
    int IAsset.Id => assetNumber;                   // both are implemented explicitly

    public string Title => $"laptop {tag}";
    public string? Borrower { get; private set; }
    public decimal Value => value;
    public decimal DailyFine => 2.00m;              // replaces the default; LoanDays keeps it

    public void Lend(string borrower) => Borrower = borrower;
    public void Return() => Borrower = null;
}
