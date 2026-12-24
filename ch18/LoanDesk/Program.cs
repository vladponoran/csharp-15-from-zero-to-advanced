using System.Globalization;
using LoanDesk;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Laptop laptop = new Laptop("07", 50_123, 899m);
ILoanable[] items =
[
    new Book("B-1", "Dune", "Frank Herbert"),
    new Book("B-2", "Emma", "Jane Austen"),
    new Dvd("D-1", "Arrival"),
    laptop,
];

ILoanable.Find(items, "b-1")?.Lend("Ana");
ILoanable.Find(items, "D-1")?.Lend("Dan");
ILoanable.Find(items, "LT-07")?.Lend("Eva");
((IReservable)items[2]).Reserve("Ana");

Catalog.Print<TextFormat>(items);
Console.WriteLine();
Catalog.Print<CsvFormat>(items);

Console.WriteLine();
Console.WriteLine("Fines after 25 days:");
decimal total = Catalog.TotalFines(items, 25);
Console.WriteLine($"  total {total:F2}");

IAsset asset = laptop;
Console.WriteLine($"\nInventory: asset {asset.Id}, value {asset.Value:F2}, loan id {((ILoanable)laptop).Id}");

string[] attempts = ["lend B-1", "reserve B-2", "reserve D-2"];
foreach (string attempt in attempts)
{
    string[] parts = attempt.Split(' ');
    try
    {
        ILoanable item = ILoanable.Find(items, parts[1])
            ?? throw new ArgumentException($"No item with id {parts[1]}.");
        if (parts[0] == "lend")
        {
            item.Lend("Ion");
        }
        else if (item is IReservable reservable)
        {
            reservable.Reserve("Ion");
        }
        else
        {
            Console.WriteLine($"{attempt}: {item.Title} cannot be reserved");
        }
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"{attempt}: {e.Message}");
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"{attempt}: {e.Message}");
    }
}
