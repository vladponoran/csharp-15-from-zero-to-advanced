// Listing 18.14: default interface methods: members added to an interface without breaking its classes
ILendable[] items = [new Book("Dune"), new Laptop("LT-07")];

foreach (ILendable item in items)
{
    item.Lend("Ana");
    Console.WriteLine(item.Summary());
    Console.WriteLine($"  {item.MaxDays} days allowed, overdue after 10 days: {item.IsOverdue(10)}");
}

Laptop laptop = new Laptop("LT-08");
Console.WriteLine(laptop.MaxDays);              // Laptop declares MaxDays itself
Book book = new Book("Emma");
// Console.WriteLine(book.MaxDays);             // error CS1061: Book does not inherit the default
Console.WriteLine(((ILendable)book).MaxDays);

interface ILendable
{
    // version 1 of the interface
    string Name { get; }
    string? Borrower { get; }
    void Lend(string borrower);

    // added in version 2, with bodies: existing classes keep compiling
    int MaxDays => 14;
    bool IsOverdue(int daysOut) => daysOut > MaxDays;
    string Summary() => $"{Name}: {(Borrower is null ? "available" : $"lent to {Borrower}")}";
}

class Book(string title) : ILendable            // written for version 1, unchanged
{
    public string Name => title;
    public string? Borrower { get; private set; }
    public void Lend(string borrower) => Borrower = borrower;
}

class Laptop(string tag) : ILendable            // replaces two of the defaults
{
    public string Name => $"laptop {tag}";
    public string? Borrower { get; private set; }
    public void Lend(string borrower) => Borrower = borrower;

    public int MaxDays => 3;
    public string Summary() => $"{Name} (charger included): lent to {Borrower ?? "nobody"}";
}
