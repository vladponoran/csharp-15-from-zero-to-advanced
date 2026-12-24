// Listing 18.12: explicit implementations cannot be virtual, so they call a protected virtual method
ILendable[] items = [new Book("Dune"), new RareBook("Codex"), new Atlas("World atlas")];

foreach (ILendable item in items)
{
    item.Lend("Ana");
}

interface ILendable
{
    void Lend(string borrower);
}

class Book(string title) : ILendable
{
    public string Title { get; } = title;

    void ILendable.Lend(string borrower) => LendCore(borrower);        // not virtual itself

    protected virtual void LendCore(string borrower) =>                // the extension point
        Console.WriteLine($"{Title}: lent to {borrower} for 14 days");
}

class RareBook(string title) : Book(title)
{
    protected override void LendCore(string borrower) =>
        Console.WriteLine($"{Title}: lent to {borrower} for 3 days, with a deposit");
}

class Atlas(string title) : Book(title), ILendable                     // re-implements the interface
{
    void ILendable.Lend(string borrower) =>
        Console.WriteLine($"{Title}: an atlas stays in the reading room, {borrower}");
}
