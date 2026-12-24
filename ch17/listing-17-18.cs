// Listing 17.18: An abstract class with abstract and concrete members
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

LibraryItem[] items = new LibraryItem[3];     // an array of an abstract type is allowed
items[0] = new Book("Dune", 412);
items[1] = new Dvd("Arrival", 116);
items[2] = new Magazine("Wired", 11);

foreach (LibraryItem item in items)
{
    Console.WriteLine($"{item.Kind,-8} {item.Title,-8} {item.Size(),-10} {item.LoanDays,2} days  fee/day {item.DailyFee():F2}  late 3 days: {item.LateFee(3):F2}");
}

abstract class LibraryItem
{
    // Called only by derived constructors, so protected
    protected LibraryItem(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Title = title;
    }

    public string Title { get; }

    // Abstract members: no body here, every concrete derived class must supply one
    public abstract string Kind { get; }
    public abstract string Size();

    // Virtual members: a default that derived classes may replace
    public virtual int LoanDays => 14;
    public virtual decimal DailyFee() => 0.20m;

    // A concrete member that relies on the virtual ones
    public decimal LateFee(int daysLate) => daysLate * DailyFee();
}

class Book : LibraryItem
{
    public Book(string title, int pages) : base(title) => Pages = pages;

    public int Pages { get; }

    public override string Kind => "book";
    public override string Size() => $"{Pages} pages";
    public override int LoanDays => 21;
}

class Dvd : LibraryItem
{
    public Dvd(string title, int minutes) : base(title) => Minutes = minutes;

    public int Minutes { get; }

    public override string Kind => "DVD";
    public override string Size() => $"{Minutes} min";
    public override int LoanDays => 7;
    public override decimal DailyFee() => 1.00m;
}

class Magazine : LibraryItem
{
    public Magazine(string title, int issue) : base(title) => Issue = issue;

    public int Issue { get; }

    public override string Kind => "magazine";
    public override string Size() => $"issue {Issue}";
}
