// Listing 14.10: get-only, init and readonly freeze the reference, not the object behind it
Team team = new Team("Rovers") { Coach = new Person { Name = "Ana" } };
Console.WriteLine(team.Describe());

team.Coach.Name = "Bogdan";                         // Coach is init-only; Coach.Name is not
team.Players[0] = "Zoe";                            // Players is get-only; its elements are not
team.Captain.Name = "Carmen";                       // a readonly field; its object is not
Console.WriteLine(team.Describe());

FrozenTeam frozen = new FrozenTeam("Rangers", "Dan", ["Eva", "Filip"]);
Console.WriteLine(frozen.Describe());
string[] players = frozen.GetPlayers();
players[0] = "Zoe";                                 // changes a copy only
Console.WriteLine(frozen.Describe());

class Person
{
    public string Name { get; set; } = "";
}

class Team
{
    public readonly Person Captain = new Person { Name = "Ion" };

    public Team(string name)
    {
        Name = name;
    }

    public string Name { get; }
    public Person Coach { get; init; } = new Person();
    public string[] Players { get; } = ["Ion", "Maria"];

    public string Describe() =>
        $"{Name}: coach {Coach.Name}, captain {Captain.Name}, players {string.Join(", ", Players)}";
}

class FrozenTeam
{
    private readonly string[] players;

    public FrozenTeam(string name, string coach, string[] players)
    {
        Name = name;
        Coach = coach;
        this.players = [.. players];                // a private copy of the caller's array
    }

    public string Name { get; }
    public string Coach { get; }                    // a string: immutable itself

    public string[] GetPlayers() => [.. players];

    public string Describe() => $"{Name}: coach {Coach}, players {string.Join(", ", players)}";
}
