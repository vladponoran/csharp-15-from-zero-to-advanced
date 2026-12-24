// Listing 18.31: an interface for the contract, an abstract class for the shared code
ILendable[] items = [new Book("Dune"), new Dvd("Arrival"), new MeetingRoom("Room 2")];

foreach (ILendable item in items)
{
    item.Lend("Ana");
    Console.WriteLine($"{item.Name,-14} due in {item.LoanDays,2} days  ({item.GetType().BaseType?.Name})");
}

try
{
    items[0].Lend("Dan");
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
}

interface ILendable                                     // the contract: what callers may rely on
{
    string Name { get; }
    int LoanDays { get; }
    void Lend(string borrower);
}

abstract class LendableItem(string title) : ILendable   // a convenient starting point, not required
{
    private string? borrower;

    public string Name => title;
    public abstract int LoanDays { get; }

    public void Lend(string borrower)                   // the shared rule, written once
    {
        if (this.borrower is not null)
        {
            throw new InvalidOperationException($"{Name} is already lent to {this.borrower}.");
        }
        this.borrower = borrower;
    }
}

class Book(string title) : LendableItem(title)
{
    public override int LoanDays => 21;
}

class Dvd(string title) : LendableItem(title)
{
    public override int LoanDays => 7;
}

class MeetingRoom(string name) : Room(name), ILendable  // has another base class: implements the interface directly
{
    public int LoanDays => 1;
    public void Lend(string borrower) => Console.WriteLine($"{Name} booked by {borrower}");
}

class Room(string name)
{
    public string Name { get; } = name;
}
