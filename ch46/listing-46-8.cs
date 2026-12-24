// Listing 46.8: using, and what the compiler makes of it
using (var room = new Room("reading room"))
{
    Console.WriteLine($"in the {room.Name}");
}

// The same, written by hand
{
    var room = new Room("cellar");
    try
    {
        Console.WriteLine($"in the {room.Name}");
    }
    finally
    {
        room?.Dispose();
    }
}

try
{
    using Room hall = new("hall"), office = new("office");     // closed in the opposite order
    using Room? none = null;                                   // allowed: there is nothing to close
    Console.WriteLine($"in the {office.Name}, and then something goes wrong");
    throw new InvalidOperationException("the light went out");
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"caught: {e.Message}");                 // everything is closed already
}

Console.WriteLine($"found: {Find("attic")}");

static string Find(string name)
{
    using var room = new Room(name);
    return room.Name.ToUpperInvariant();                       // first the value, then Dispose, then the return
}

sealed class Room(string name) : IDisposable
{
    public string Name => name;

    public void Dispose() => Console.WriteLine($"  {name} closed");
}
