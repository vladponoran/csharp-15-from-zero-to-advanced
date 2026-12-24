// Listing 20.6: rules that records enforce (this file does not compile)
class Person
{
    public string Name { get; init; } = "";
}

record Author : Person;                          // a record cannot derive from a class

record Book
{
    public string Title { get; init; } = "";
}

class Novel : Book;                              // a class cannot derive from a record

record Magazine
{
    public string Title { get; init; } = "";

    public override bool Equals(object? obj) => false;      // generated already

    public static bool operator ==(Magazine? a, Magazine? b) => true;   // generated already
}

record Map
{
    public string Region { get; init; } = "";

    public bool Equals(Map? other) => other is not null;    // not virtual, Map not sealed
}

sealed record Atlas
{
    public string Region { get; init; } = "";

    public bool Equals(Atlas? other) => other is not null && Region == other.Region;
}                                                // Equals without GetHashCode
