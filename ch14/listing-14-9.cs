// Listing 14.9: init accessors: set during creation, read-only afterwards
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Location home = new Location { City = "Iasi", Latitude = 47.16, Longitude = 27.59 };
Location office = new Location("Cluj") { Latitude = 46.77, Longitude = 23.60 };
Console.WriteLine(home.Describe());
Console.WriteLine(office.Describe());

Location moved = home.WithCity("Brasov");          // "changing" an immutable object: a new one
Console.WriteLine($"{home.Describe()} | {moved.Describe()}");

try
{
    Location wrong = new Location { City = "Nowhere", Latitude = 120 };
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"refused by the init accessor: {e.ParamName} = {e.ActualValue}");
}

class Location
{
    private readonly double latitude;

    public Location()
    {
    }

    public Location(string city)
    {
        City = city;                                // init accessors can be used in constructors
    }

    public string City { get; init; } = "(unknown)";

    public double Latitude
    {
        get => latitude;
        init                                        // an init accessor with a body
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(Math.Abs(value), 90.0);
            latitude = value;                       // init may assign readonly fields
        }
    }

    public double Longitude { get; init; }

    public Location WithCity(string city) =>
        new Location { City = city, Latitude = Latitude, Longitude = Longitude };

    public string Describe() => $"{City} ({Latitude:F2}, {Longitude:F2})";
}
