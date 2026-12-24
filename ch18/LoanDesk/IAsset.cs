namespace LoanDesk;

// The inventory's view of equipment: its own numbering, unrelated to loans.
public interface IAsset
{
    int Id { get; }                                 // an inventory number, not a loan id
    decimal Value { get; }
}
