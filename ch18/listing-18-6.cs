// Listing 18.6: several interfaces on one class, and an interface that extends others
Dvd dvd = new Dvd("Arrival");

ILendable lendable = dvd;                       // four views of the same object
IReservable reservable = dvd;
IDescribable describable = dvd;
IShelfItem shelfItem = dvd;

reservable.Reserve("Dan");                      // a member of IReservable
reservable.Lend("Ana");                         // a member that IReservable inherits from ILendable
Console.WriteLine(describable.Describe());
Console.WriteLine(shelfItem.Describe());        // the same method through the combined interface
Console.WriteLine(((ICatalogEntry)dvd).Describe()); // one public method implements both Describe members
Console.WriteLine($"lent: {lendable.IsLent}, reserved by: {reservable.ReservedBy}");

Console.WriteLine(dvd is ILendable);            // true: IReservable extends ILendable
Console.WriteLine(typeof(IReservable).GetInterfaces().Length);
foreach (Type type in typeof(Dvd).GetInterfaces())
{
    Console.WriteLine($"  Dvd implements {type.Name}");
}

interface ILendable
{
    bool IsLent { get; }
    void Lend(string borrower);
}

interface IReservable : ILendable               // every IReservable is also an ILendable
{
    string? ReservedBy { get; }
    void Reserve(string member);
}

interface IDescribable
{
    string Describe();
}

interface IShelfItem : IReservable, IDescribable { }   // combines two interfaces, adds nothing

interface ICatalogEntry
{
    string Describe();                          // same signature as IDescribable.Describe
}

class Dvd(string title) : IShelfItem, ICatalogEntry
{
    public string Title { get; } = title;
    public bool IsLent { get; private set; }
    public string? ReservedBy { get; private set; }

    public void Lend(string borrower) => IsLent = true;
    public void Reserve(string member) => ReservedBy = member;
    public string Describe() => $"DVD \"{Title}\"";
}
