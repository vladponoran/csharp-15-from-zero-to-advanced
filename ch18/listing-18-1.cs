// Listing 18.1: an interface, implemented by classes from different hierarchies
ILendable[] lendables = [new Book("Dune", "Frank Herbert"), new Laptop("LT-07"), new Book("Emma", "Jane Austen")];

foreach (ILendable item in lendables)
{
    item.Lend("Ana");
}
lendables[1].Return();

foreach (ILendable item in lendables)
{
    Console.WriteLine($"{item.Name,-22} lent to: {item.Borrower ?? "-"}");
}

Item[] items = [new Book("Dune", "Frank Herbert"), new Magazine("Wired", 7)];
foreach (Item item in items)
{
    string verdict = item is ILendable ? "can be lent" : "reading room only";
    Console.WriteLine($"{item.Title,-6} {verdict}");
}

interface ILendable
{
    string Name { get; }
    string? Borrower { get; }
    void Lend(string borrower);
    void Return();
}

abstract class Item(string title)
{
    public string Title { get; } = title;
}

class Book(string title, string author) : Item(title), ILendable
{
    public string Author { get; } = author;
    public string Name => $"{Title} ({Author})";
    public string? Borrower { get; private set; }

    public void Lend(string borrower)
    {
        if (Borrower is not null)
        {
            throw new InvalidOperationException($"{Title} is already lent.");
        }
        Borrower = borrower;
    }

    public void Return() => Borrower = null;
}

class Magazine(string title, int issue) : Item(title)
{
    public int Issue { get; } = issue;
}

class Laptop(string tag) : ILendable                    // no base class except object
{
    public string Name => $"laptop {tag}";
    public string? Borrower { get; private set; }
    public int Loans { get; private set; }

    public void Lend(string borrower)
    {
        Borrower = borrower;
        Loans++;
    }

    public void Return() => Borrower = null;
}
