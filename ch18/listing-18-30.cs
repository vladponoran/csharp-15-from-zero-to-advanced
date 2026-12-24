// Listing 18.30: type patterns with interfaces: the first matching arm wins
object[] things = [new Book("Dune"), new Dvd("Arrival"), new Room("Room 2"), "a string"];

foreach (object thing in things)
{
    Console.WriteLine($"{thing,-10} {Service(thing),-28} {ServiceRoomsFirst(thing)}");
}

foreach (ILendable lendable in new ILendable[] { new Book("Emma"), new Dvd("Up") })
{
    Console.WriteLine($"{lendable,-10} {LoanDays(lendable)} days");
}

static string Service(object thing) => thing switch
{
    IReservable => "reserve it, or borrow it",  // before ILendable: IReservable extends it
    ILendable => "borrow it",
    IBookable => "book it",
    _ => "nothing to offer",
};

static string ServiceRoomsFirst(object thing) => thing switch
{
    IBookable => "book it",                     // a Dvd is IBookable too, so it stops here
    ILendable => "borrow it",
    _ => "nothing to offer",
};

static int LoanDays(ILendable lendable) => lendable switch    // not exhaustive: anyone may implement ILendable
{
    Book => 21,
    IReservable => 7,
};

interface ILendable { }
interface IReservable : ILendable { }
interface IBookable { }

class Book(string title) : ILendable
{
    public override string ToString() => title;
}

class Dvd(string title) : IReservable, IBookable
{
    public override string ToString() => title;
}

class Room(string name) : IBookable
{
    public override string ToString() => name;
}
