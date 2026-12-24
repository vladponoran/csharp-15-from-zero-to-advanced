// Listing 18.2: conversions between classes and interfaces
Book book = new Book("Dune");
ILendable lendable = book;                      // implicit: every Book is an ILendable
object obj = lendable;                          // implicit: every interface value is an object

Console.WriteLine(lendable.ToString());         // object's members are available through an interface
Console.WriteLine(ReferenceEquals(book, lendable));

Book back = (Book)lendable;                     // explicit: not every ILendable is a Book
Console.WriteLine(back.Title);

IPrintable? printable = lendable as IPrintable; // from one interface to another: checked at run time
Console.WriteLine(printable is null ? "a Book is not printable" : "printable");

Map map = new Map("Old map");
if (obj is not IPrintable && map is IPrintable p)
{
    p.Print();
}

try
{
    ILendable wrong = (ILendable)map;           // compiles: a class derived from Map could be lendable
}
catch (InvalidCastException e)
{
    Console.WriteLine(e.Message);
}

ILendable? none = null;
Console.WriteLine(none is ILendable);           // false: null is never of any type

interface ILendable
{
    void Lend(string borrower);
}

interface IPrintable
{
    void Print();
}

class Book(string title) : ILendable
{
    public string Title { get; } = title;
    public void Lend(string borrower) => Console.WriteLine($"{Title} lent to {borrower}");
    public override string ToString() => $"Book: {Title}";
}

class Map(string title) : IPrintable
{
    public string Title { get; } = title;
    public void Print() => Console.WriteLine($"printing {Title}");
}
