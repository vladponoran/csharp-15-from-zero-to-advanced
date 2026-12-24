// Listing 21.2: three ways to break the contract of Equals
Reading r = new Reading(20.0);
Console.WriteLine("1. symmetry");
Console.WriteLine($"  r.Equals(20.0):       {r.Equals(20.0)}");
Console.WriteLine($"  20.0.Equals(r):       {20.0.Equals(r)}");

Console.WriteLine("2. transitivity");
Close a = new Close(1.0), b = new Close(1.4), c = new Close(1.8);
Console.WriteLine($"  a = b: {a.Equals(b)}, b = c: {b.Equals(c)}, a = c: {a.Equals(c)}");

Console.WriteLine("3. equality that changes");
Shelf shelf = new Shelf("A1");
Shelf same = new Shelf("A1");
Console.WriteLine($"  before: {shelf.Equals(same)}, hash codes equal: {shelf.GetHashCode() == same.GetHashCode()}");
shelf.Code = "B2";
Console.WriteLine($"  after a change: {shelf.Equals(same)}, hash codes equal: {shelf.GetHashCode() == same.GetHashCode()}");

Console.WriteLine("and the rules that hold");
Console.WriteLine($"  reflexive: {r.Equals(r)}, r.Equals(null): {r.Equals(null)}");

class Reading(double celsius)
{
    public double Celsius { get; } = celsius;

    // wrong: accepts a double too, but double knows nothing about Reading
    public override bool Equals(object? obj) => obj switch
    {
        Reading other => Celsius == other.Celsius,
        double value => Celsius == value,
        _ => false,
    };
    public override int GetHashCode() => Celsius.GetHashCode();
}

class Close(double value)
{
    public double Value { get; } = value;

    // wrong: "close enough" is not an equivalence relation
    public override bool Equals(object? obj) =>
        obj is Close other && Math.Abs(Value - other.Value) <= 0.5;
    public override int GetHashCode() => 0;
}

class Shelf(string code)
{
    public string Code { get; set; } = code;   // mutable, and part of equality

    public override bool Equals(object? obj) => obj is Shelf other && Code == other.Code;
    public override int GetHashCode() => Code.GetHashCode();
}
