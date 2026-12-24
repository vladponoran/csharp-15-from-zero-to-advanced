// Listing 18.16: the diamond: two interfaces override the same default
interface ILendable
{
    string Name { get; }
    string Summary() => Name;
}

interface IReservable : ILendable
{
    string ILendable.Summary() => $"{Name} (can be reserved)";
}

interface IRenewable : ILendable
{
    string ILendable.Summary() => $"{Name} (can be renewed)";
}

class Book(string title) : IReservable, IRenewable      // which Summary?
{
    public string Name => title;
}

interface IFlexible : IReservable, IRenewable           // the same question for an interface
{
}

interface IReabstracted : ILendable
{
    abstract string ILendable.Summary();                // removes the default again
}

class Dvd(string title) : IReabstracted
{
    public string Name => title;
}
