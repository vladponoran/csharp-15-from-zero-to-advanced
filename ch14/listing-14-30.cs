// Listing 14.30: properties that surprise: a getter with a side effect, and an array copy
TicketMachine machine = new TicketMachine();
Console.WriteLine($"next: {machine.NextTicket}");
Console.WriteLine($"next: {machine.NextTicket}");   // reading the "same" value gives another one
Console.WriteLine($"issued so far: {machine.Issued}");
Console.WriteLine($"with a method: {machine.IssueTicket()}, then {machine.IssueTicket()}");

Team team = new Team();
team.Members[0] = "Zoe";                            // changes a copy, which is then discarded
Console.WriteLine($"first member: {team.Members[0]}");
Console.WriteLine($"same array twice: {object.ReferenceEquals(team.Members, team.Members)}");
team.Rename(0, "Zoe");                              // a method makes the intent and the effect clear
Console.WriteLine($"after Rename: {team.Members[0]}, count {team.Count}");

class TicketMachine
{
    private int next = 100;

    public int NextTicket => next++;                // a getter that changes the object: avoid

    public int Issued => next - 100;

    public int IssueTicket() => next++;             // the same operation, honestly named
}

class Team
{
    private readonly string[] members = ["Ana", "Bogdan", "Carmen"];

    public string[] Members => [.. members];        // a defensive copy on every read

    public int Count => members.Length;

    public void Rename(int index, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        members[index] = name;
    }
}
