// Listing 18.18: a default and a derived class: which LoanDays does the interface use?
ILoanable[] items = [new Book("Dune"), new ListedBook("Emma"), new Dvd("Arrival")];
foreach (ILoanable item in items)
{
    Console.WriteLine($"{item.GetType().Name,-10} through ILoanable: {item.LoanDays,2} days");
}
Book book = new Book("Dune");
Console.WriteLine($"Book       through Book:      {book.LoanDays,2} days");

interface ILoanable
{
    string Title { get; }
    int LoanDays => 14;                         // a default
}

abstract class LoanItem(string title) : ILoanable   // maps ILoanable, without a LoanDays of its own
{
    public string Title { get; } = title;
}

class Book(string title) : LoanItem(title)          // does not list ILoanable: its LoanDays is ignored
{
    public int LoanDays => 21;
}

class ListedBook(string title) : LoanItem(title), ILoanable   // lists it again: re-implementation
{
    public int LoanDays => 21;
}

abstract class Medium(string title) : ILoanable     // the robust design: a virtual member in the base class
{
    public string Title { get; } = title;
    public virtual int LoanDays => 14;
}

class Dvd(string title) : Medium(title)
{
    public override int LoanDays => 7;
}
