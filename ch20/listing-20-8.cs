// Listing 20.8: which code runs during a with expression
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Shelf a = new Shelf("A1", 10);
Shelf b = a with { Capacity = 25 };
Console.WriteLine($"{a.Code}/{a.Capacity} -> {b.Code}/{b.Capacity}, copies made: {Shelf.Copies}");

try
{
    Shelf c = a with { Capacity = -5 };          // the init accessor validates
    Console.WriteLine(c.Capacity);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"rejected: {e.ParamName}, copies made: {Shelf.Copies}");
}

Reading r = new Reading("  hall  ", 21.5);
Console.WriteLine($"[{r.Room}] {r.Celsius}");
Reading bad = r with { Room = "  attic  ", Celsius = -500 };
Console.WriteLine($"[{bad.Room}] {bad.Celsius}   (no trimming, no check)");

record Shelf
{
    public static int Copies;

    public Shelf(string code, int capacity)
    {
        Code = code;
        Capacity = capacity;
    }

    protected Shelf(Shelf other)                 // the copy constructor
    {
        Code = other.Code;
        Capacity = other.Capacity;
        Copies++;
    }

    public string Code { get; init; }

    public int Capacity
    {
        get;
        init => field = value >= 0 ? value : throw new ArgumentOutOfRangeException(nameof(Capacity));
    }
}

record Reading
{
    public Reading(string room, double celsius)
    {
        Room = room.Trim();
        Celsius = celsius >= -273.15 ? celsius : throw new ArgumentOutOfRangeException(nameof(celsius));
    }

    public string Room { get; init; }
    public double Celsius { get; init; }
}
