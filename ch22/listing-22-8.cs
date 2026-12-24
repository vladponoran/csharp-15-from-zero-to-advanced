// Listing 22.8: a union with members of its own
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Length shelf = new Meters(1.2);
Length door = new Length(6, 8);                  // 6 feet 8 inches
Length small = new Length(45);                   // 45 centimeters, an internal constructor
Length total = shelf.Add(door).Add(small);

Console.WriteLine($"{shelf} + {door} + {small} = {total}");
Console.WriteLine($"door in meters: {door.TotalMeters:F4}");
Console.WriteLine($"longer of shelf and door: {Length.Max(shelf, door)}");
Console.WriteLine($"parsed: {Length.Parse("2.5 ft")} and {Length.Parse("0.8 m")}");
Console.WriteLine($"lengths built from feet and inches: {Length.FromFeetAndInches}");

union Length(Meters, Feet)
{
    public const double MetersPerFoot = 0.3048;      // constants are allowed
    private static int fromFeetAndInches;            // and so are static fields

    public static int FromFeetAndInches => fromFeetAndInches;

    // A constructor with two parameters must delegate to a generated one
    public Length(int feet, int inches) : this(new Feet(feet + inches / 12.0))
    {
        fromFeetAndInches++;
    }

    // A constructor with one parameter is allowed only if it is not public
    internal Length(int centimeters) : this(new Meters(centimeters / 100.0))
    {
    }

    public double TotalMeters => this switch
    {
        Meters m => m.Value,
        Feet f => f.Value * MetersPerFoot,
        null => 0,
    };

    public Length Add(Length other) => new Meters(TotalMeters + other.TotalMeters);

    public static Length Max(Length a, Length b) => a.TotalMeters >= b.TotalMeters ? a : b;

    public static Length Parse(string text)
    {
        string[] parts = text.Split(' ');
        double amount = double.Parse(parts[0]);
        return parts[1] == "ft" ? new Feet(amount) : new Meters(amount);
    }

    public override string ToString() => this switch
    {
        Meters m => $"{m.Value:0.###} m",
        Feet f => $"{f.Value:0.###} ft",
        null => "(no length)",
    };
}

record class Meters(double Value);
record class Feet(double Value);
