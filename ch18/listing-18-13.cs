// Listing 18.13: an explicit implementation cannot be abstract
interface ILendable
{
    void Lend(string borrower);
    int LoanDays { get; }
}

abstract class Item : ILendable                 // the wrong way
{
    abstract void ILendable.Lend(string borrower);
    abstract int ILendable.LoanDays { get; }
}

abstract class Medium : ILendable               // the right way: explicit, calling protected abstract members
{
    void ILendable.Lend(string borrower) => LendCore(borrower);
    int ILendable.LoanDays => LoanDaysCore;

    protected abstract void LendCore(string borrower);
    protected abstract int LoanDaysCore { get; }
}
