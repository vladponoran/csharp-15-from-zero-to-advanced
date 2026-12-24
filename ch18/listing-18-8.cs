// Listing 18.8: members inherited from object can implement an interface
IDescribed[] items = [new Plain(), new Named("Dune")];
foreach (IDescribed item in items)
{
    Console.WriteLine($"{item.ToString(),-6} equals itself: {item.Equals(item)}, equals a copy: {item.Equals(new Named("Dune"))}");
}

interface IDescribed
{
    string ToString();                          // object.ToString() returns string?
    bool Equals(object? other);
    int GetHashCode();
}

class Plain : IDescribed { }                    // all three members come from object

class Named(string name) : IDescribed
{
    public override string ToString() => name;  // an override returning string: no warning for Named
}
