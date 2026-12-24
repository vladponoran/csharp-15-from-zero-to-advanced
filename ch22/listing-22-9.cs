// Listing 22.9: equality of union values
Pet a = new Cat("Tom");
Pet b = new Cat("Tom");                 // a different Cat object with the same contents
Pet c = new Dog("Tom", "Beagle");
Pet empty1 = default, empty2 = default;

Console.WriteLine($"a.Equals(b): {a.Equals(b)}");
Console.WriteLine($"a.Equals(c): {a.Equals(c)}");
Console.WriteLine($"empty1.Equals(empty2): {empty1.Equals(empty2)}");
Console.WriteLine($"same hash code for a and b: {a.GetHashCode() == b.GetHashCode()}");

Tag x = new Name("Tom"), y = new Name("Tom");
Console.WriteLine($"x == y: {x == y}, x != y: {x != y}");

union Pet(Cat, Dog);

// A union can declare operators, like any struct
union Tag(Name, int) : IEquatable<Tag>
{
    public bool Equals(Tag other) => Equals(Value, other.Value);
    public override bool Equals(object? obj) => obj is Tag t && Equals(t);
    public override int GetHashCode() => Value?.GetHashCode() ?? 0;
    public static bool operator ==(Tag left, Tag right) => left.Equals(right);
    public static bool operator !=(Tag left, Tag right) => !left.Equals(right);
}

record class Cat(string Name);
record class Dog(string Name, string Breed);
record class Name(string Text);
