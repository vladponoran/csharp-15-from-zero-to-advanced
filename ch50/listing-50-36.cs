// Listing 50.36: two directions in which a program can grow
Reader ana = new("Ana", Age: 12, Years: 1), ion = new("Ion", Age: 40, Years: 8);

// Open for new kinds: whoever writes a new discount adds a class, and Checkout stays as it is
var checkout = new Checkout(new ChildDiscount(), new LoyaltyDiscount(years: 5));
Console.WriteLine(FormattableString.Invariant($"{ana.Name} pays {checkout.Fee(ana, 10m):0.00}, {ion.Name} pays {checkout.Fee(ion, 10m):0.00}"));

// Open for new operations: the kinds are fixed, and each function treats all of them
foreach (Item item in (Item[])[new PaperBook(412), new AudioBook(TimeSpan.FromHours(21)), new Map(3)])
{
    Console.WriteLine($"{item}: {Shelf(item)}, {(CanBePosted(item) ? "by post" : "not by post")}");
}

static string Shelf(Item item) => item switch
{
    PaperBook { Pages: > 1000 } => "heavy shelf",
    PaperBook => "shelf",
    AudioBook => "server",
    Map => "drawer",
};

static bool CanBePosted(Item item) => item switch
{
    PaperBook(var pages) => pages <= 1000,
    AudioBook => false,
    Map(var sheets) => sheets == 1,
};

public sealed record Reader(string Name, int Age, int Years);

public interface IDiscount
{
    decimal For(Reader reader);                                               // a part of the price, from 0 to 1
}

public sealed class ChildDiscount : IDiscount
{
    public decimal For(Reader reader) => reader.Age < 14 ? 0.5m : 0m;
}

public sealed class LoyaltyDiscount(int years) : IDiscount
{
    public decimal For(Reader reader) => reader.Years >= years ? 0.2m : 0m;
}

public sealed class Checkout(params IReadOnlyList<IDiscount> discounts)
{
    public decimal Fee(Reader reader, decimal price) => price * (1 - discounts.Select(d => d.For(reader)).DefaultIfEmpty(0m).Max());
}

public closed record Item;
public sealed record PaperBook(int Pages) : Item;
public sealed record AudioBook(TimeSpan Length) : Item;
public sealed record Map(int Sheets) : Item;
