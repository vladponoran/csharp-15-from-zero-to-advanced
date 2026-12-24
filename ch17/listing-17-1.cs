// Listing 17.1: the same call on an array of items: non-virtual and virtual
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Item[] items = [new Item("Old map", 3), new Book("Dune", 5), new Dvd("Arrival", 5)];

foreach (Item item in items)
{
    Console.WriteLine($"{item.Title,-8} {item.GetType().Name,-5} Kind(): {item.Kind(),-5} | DailyFee(): {item.DailyFee():F2} | LateFee(5): {item.LateFee(5):F2}");
}

class Item
{
    public Item(string title, int maxDays)
    {
        Title = title;
        MaxDays = maxDays;
    }

    public string Title { get; }
    public int MaxDays { get; }

    public string Kind() => "item";                         // not virtual: chosen by the compiler
    public virtual decimal DailyFee() => 0.10m;             // virtual: chosen at run time

    public decimal LateFee(int daysLate) => daysLate * DailyFee();   // calls the virtual method
}

class Book : Item
{
    public Book(string title, int maxDays) : base(title, maxDays) { }

    public new string Kind() => "book";                     // hides Item.Kind (section 17.2)
    public override decimal DailyFee() => 0.25m;            // replaces Item.DailyFee
}

class Dvd : Item
{
    public Dvd(string title, int maxDays) : base(title, maxDays) { }

    public new string Kind() => "dvd";
    public override decimal DailyFee() => 1.00m;
}
