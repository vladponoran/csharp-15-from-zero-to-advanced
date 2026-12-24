// Listing 50.13: objects that receive what they need, and one place that builds them
bool practice = args is not ["real"];

// The composition root: only these lines know which classes the program is made of
IMessenger messenger = practice ? new Notebook() : new Mail("desk@example.com");
var rooms = new RoomList("Blue room", "Garden room");
var booking = new Booking(rooms, messenger, maxDaysAhead: 14);

// The work. Nothing here asks how the objects were made
Console.WriteLine(booking.Reserve("Garden room", "Ana", daysAhead: 3));
Console.WriteLine(booking.Reserve("Garden room", "Ion", daysAhead: 3));
Console.WriteLine(booking.Reserve("Blue room", "Ion", daysAhead: 20));

public interface IMessenger
{
    void Send(string receiver, string text);
}

public sealed class Mail(string sender) : IMessenger
{
    public void Send(string receiver, string text) => Console.WriteLine($"  [mail from {sender} to {receiver}: {text}]");
}

public sealed class Notebook : IMessenger
{
    public void Send(string receiver, string text) => Console.WriteLine($"  [practice, nothing was sent to {receiver}]");
}

public sealed class RoomList(params string[] names)
{
    private readonly HashSet<(string Room, int Day)> taken = [];

    public bool Take(string room, int day) => names.Contains(room) && taken.Add((room, day));
}

// Three things from outside: a collaborator, an interface, and a plain value
public sealed class Booking(RoomList rooms, IMessenger messenger, int maxDaysAhead)
{
    public string Reserve(string room, string reader, int daysAhead)
    {
        if (daysAhead > maxDaysAhead)
        {
            return $"{room}: at most {maxDaysAhead} days ahead";
        }
        if (!rooms.Take(room, daysAhead))
        {
            return $"{room}: not free";
        }
        messenger.Send(reader, $"{room} is yours in {daysAhead} days");
        return $"{room}: reserved for {reader}";
    }
}
