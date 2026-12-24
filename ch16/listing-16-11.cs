// Listing 16.11: protected members and a protected constructor
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Book book = new Book("Dune", 12.00m);
Dvd dvd = new Dvd("Arrival", 3);
book.Damage();
dvd.Damage();
Console.WriteLine(book.Describe());
Console.WriteLine(dvd.Describe());
Console.WriteLine($"replacement cost: {book.ReplacementCost():F2} and {dvd.ReplacementCost():F2}");
// Item generic = new Item("?", 0m);                // CS0122: the constructor is protected

class Item
{
    protected Item(string title, decimal price)     // only derived classes may call it
    {
        Title = title;
        Price = price;
    }

    public string Title { get; }
    protected decimal Price { get; }                // visible to derived classes, not to other code
    protected int damageCount;                      // a protected field: possible, but see the text

    public void Damage() => damageCount++;
    public string Describe() => $"{Title}: price {Price:F2}, damaged {damageCount} time(s)";

    protected decimal Fee(decimal percent) => Math.Round(Price * percent / 100, 2);
}

class Book : Item
{
    public Book(string title, decimal price) : base(title, price) { }

    public decimal ReplacementCost() => Price + Fee(25);       // protected members of the base
}

class Dvd : Item
{
    public Dvd(string title, int discs) : base(title, discs * 8.50m) => Discs = discs;

    public int Discs { get; }

    public decimal ReplacementCost() => Price + Fee(10) * damageCount;
}
