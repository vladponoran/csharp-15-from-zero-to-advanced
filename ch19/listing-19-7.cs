// Listing 19.7: Equals, GetHashCode and ToString inherited from ValueType
Coordinate a = new Coordinate(1.5, 2.0);
Coordinate b = new Coordinate(1.5, 2.0);
Coordinate c = new Coordinate(1.5, 3.0);
Console.WriteLine($"a.Equals(b): {a.Equals(b)}   a.Equals(c): {a.Equals(c)}");
Console.WriteLine($"zero and negative zero: {new Coordinate(0.0, 0).Equals(new Coordinate(-0.0, 0))}");
Console.WriteLine($"NaN and NaN:            {new Coordinate(double.NaN, 0).Equals(new Coordinate(double.NaN, 0))}");
Console.WriteLine($"hash a == hash c: {a.GetHashCode() == c.GetHashCode()}   (Y differs, doubles)");
Console.WriteLine($"a.ToString(): {a}");

string ana = "Ana";
string built = new string(['A', 'n', 'a']);   // equal text, another object
Member m1 = new Member(ana, 1);
Member m2 = new Member(built, 1);
Member m3 = new Member("Ana", 2);
Member m4 = new Member("Dan", 1);
Console.WriteLine($"same text, other string: {m1.Equals(m2)}");
Console.WriteLine($"hash m1 == hash m3: {m1.GetHashCode() == m3.GetHashCode()}   (Id differs)");
Console.WriteLine($"hash m1 == hash m4: {m1.GetHashCode() == m4.GetHashCode()}   (Name differs)");

Grid g1 = new Grid(1, 2);
Grid g2 = new Grid(1, 3);
Console.WriteLine($"hash g1 == hash g2: {g1.GetHashCode() == g2.GetHashCode()}   (only ints)");
Console.WriteLine($"m1.ToString(): {m1}");

struct Coordinate(double x, double y)
{
    public double X = x;
    public double Y = y;
}

struct Member(string name, int id)
{
    public string Name = name;
    public int Id = id;

    public override string ToString() => $"#{Id} {Name}";
}

struct Grid(int row, int column)
{
    public int Row = row;
    public int Column = column;
}
