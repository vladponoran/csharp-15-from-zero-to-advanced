// Listing 18.19: default members are reached only through the interface
Book book = new Book("Dune");
Console.WriteLine(book.Summary());              // the default is not a member of Book
Console.WriteLine(book.LoanDays());             // protected: only for derived interfaces
Console.WriteLine(Book.Created);                // static members are not inherited either

interface ILendable
{
    string Name { get; }
    string Summary() => Name;
    protected int LoanDays() => 14;
    static int Created { get; set; }
}

class Book : ILendable
{
    public Book(string title)
    {
        Name = title;
        ILendable.Created++;                    // correct: through the interface's name
        Created++;                              // not visible by its simple name
    }

    public string Name { get; }

    public string Describe() => Summary() + ", " + base(ILendable).Summary();   // neither form exists
}
