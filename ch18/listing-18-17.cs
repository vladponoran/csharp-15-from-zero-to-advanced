// Listing 18.17: three ways to settle the diamond
ILendable[] items = [new Book("Dune"), new Dvd("Arrival"), new Magazine("Wired")];
foreach (ILendable item in items)
{
    Console.WriteLine(item.Summary());
}

interface ILendable
{
    string Name { get; }
    string Summary() => Name;
}

interface IReservable : ILendable
{
    string ILendable.Summary() => ReservableSummary(Name);
    protected static string ReservableSummary(string name) => $"{name} (can be reserved)";
}

interface IRenewable : ILendable
{
    string ILendable.Summary() => RenewableSummary(Name);
    protected static string RenewableSummary(string name) => $"{name} (can be renewed)";
}

// 1. The class implements the member itself; the most specific implementation is then the class's.
class Book(string title) : IReservable, IRenewable
{
    public string Name => title;
    public string Summary() => $"{Name} (can be reserved and renewed)";
}

// 2. An interface derived from both overrides the member once more.
interface IFlexible : IReservable, IRenewable
{
    string ILendable.Summary() => $"{Name} (flexible loan)";
}

class Dvd(string title) : IFlexible
{
    public string Name => title;
}

// 3. The class reuses one interface's code through a static helper, since base(IReservable) does not exist.
class Magazine(string title) : IReservable, IRenewable
{
    public string Name => title;
    string ILendable.Summary() => IReservable.ReservableSummary(Name) + " (renewal on request)";
}
