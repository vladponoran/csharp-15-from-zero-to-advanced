// Listing 18.15: what else an interface body may contain: private, sealed and protected members, overrides in derived interfaces
ILendable book = new Book("Dune");
ILendable dvd = new Dvd("Arrival");

Console.WriteLine(book.Summary());
Console.WriteLine(dvd.Summary());
Console.WriteLine(book.Receipt("Ana"));
Console.WriteLine(dvd.Receipt("Dan"));

interface ILendable
{
    string Name { get; }

    string Summary() => $"{Name}, {DaysText()}";                // public and virtual: may be replaced

    sealed string Receipt(string borrower) =>                   // sealed: no class can replace it
        $"Receipt: {Name} for {borrower}, return within {DaysText()}";

    private string DaysText() => $"{LoanDays()} days";          // private: a helper for the bodies above

    protected int LoanDays() => 14;                             // protected: for derived interfaces
}

interface IShortLoan : ILendable
{
    int ILendable.LoanDays() => 3;                              // overrides the base interface's body

    string ILendable.Summary() => $"{Name} (short loan)";       // overrides in interfaces always use this form
}

class Book(string title) : ILendable
{
    public string Name => title;
}

class Dvd(string title) : IShortLoan
{
    public string Name => title;
}
