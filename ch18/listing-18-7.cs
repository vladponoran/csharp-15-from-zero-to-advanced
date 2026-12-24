// Listing 18.7: interface mapping: which method implements an interface member
Console.WriteLine("1. A member inherited from the base class:");
IDescribable a = new Book("Dune");
Console.WriteLine($"   {a.Describe()}");

Console.WriteLine("2. A non-virtual implementation, hidden with new:");
SpecialDvd special = new SpecialDvd("Arrival");
IDescribable b = special;
Console.WriteLine($"   through SpecialDvd:   {special.Describe()}");
Console.WriteLine($"   through IDescribable: {b.Describe()}");

Console.WriteLine("3. The interface listed again (re-implementation):");
IDescribable c = new ReissuedDvd("Arrival");
Console.WriteLine($"   through IDescribable: {c.Describe()}");

Console.WriteLine("4. A virtual implementation, overridden:");
IDescribable d = new Audiobook("Emma");
Console.WriteLine($"   through IDescribable: {d.Describe()}");

interface IDescribable
{
    string Describe();
}

class Item(string title)
{
    public string Title { get; } = title;
    public string Describe() => $"item \"{Title}\"";   // public, but written without the interface in mind
}

class Book(string title) : Item(title), IDescribable { }   // Item.Describe implements the interface

class Dvd(string title) : IDescribable
{
    public string Title { get; } = title;
    public string Describe() => $"DVD \"{Title}\"";      // not virtual
}

class SpecialDvd(string title) : Dvd(title)
{
    public new string Describe() => $"special DVD \"{Title}\"";
}

class ReissuedDvd(string title) : SpecialDvd(title), IDescribable { }   // maps the interface again

class Recording(string title) : IDescribable
{
    public string Title { get; } = title;
    public virtual string Describe() => $"recording \"{Title}\"";
}

class Audiobook(string title) : Recording(title)
{
    public override string Describe() => $"audiobook \"{Title}\"";
}
