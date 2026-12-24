// Listing 35.10: closed records: coverage through levels, positions and type arguments
Status[] history =
[
    new Ordered(new DateOnly(2027, 3, 1)),
    new ByRoad("CJ-12-ABC"),
    new ByAir("RO 301", Express: true),
    new Delivered(new DateOnly(2027, 3, 4), SignedBy: "Ana"),
    new Delivered(new DateOnly(2027, 3, 5), SignedBy: null),
    new Returned("address unknown"),
];
foreach (Status status in history)
{
    Console.WriteLine($"{Coarse(status),-10} {Detailed(status),-34} {Icon(status)}");
}

Option<int> found = new Some<int>(42), none = new None<int>();
Console.WriteLine($"{Show(found)}, {Show(none)}, {Show<string>(new Some<string>("Dune"))}");

// One arm for the whole closed branch InTransit
static string Coarse(Status status) => status switch
{
    Ordered => "ordered",
    InTransit => "on the way",
    Delivered => "delivered",
    Returned => "returned",
};

// Arms for the parts of InTransit, and positional patterns that cover Delivered in two arms
static string Detailed(Status status) => status switch
{
    Ordered(var date) => $"ordered on {date:yyyy-MM-dd}",
    ByRoad(var plate) => $"in truck {plate}",
    ByAir(var flight, true) => $"express, flight {flight}",
    ByAir(var flight, false) => $"flight {flight}",
    Delivered(var date, null) => $"left at the door, {date:MM-dd}",
    Delivered(var date, var who) => $"signed by {who}, {date:MM-dd}",
    Returned { Reason: var reason } => $"returned: {reason}",
};

// A property of the base class does not count as coverage; the type arms after it do
static string Icon(Status status) => status switch
{
    { IsFinal: true } => "[x]",
    Ordered => "[ ]",
    InTransit => "[>]",
    Delivered or Returned => "[?]",                     // never reached, but needed for the compiler
};

// A closed generic record: exhaustive for every type argument
static string Show<T>(Option<T> option) => option switch
{
    Some<T>(var value) => $"some {value}",
    None<T> => "none",
};

closed record Status
{
    public bool IsFinal => this is Delivered or Returned;
}
record Ordered(DateOnly Date) : Status;
closed record InTransit : Status;                       // closed again: its own cases are fixed
record ByRoad(string Plate) : InTransit;
record ByAir(string Flight, bool Express) : InTransit;
record Delivered(DateOnly Date, string? SignedBy) : Status;
record Returned(string Reason) : Status;

closed record Option<T>;
sealed record Some<T>(T Value) : Option<T>;
sealed record None<T> : Option<T>;
