// Listing 50.38: small interfaces for those who use them
var members = new MemberFile();
members.Add("Ana", "ana@example.com");
members.Add("Ion", "ion@example.com");

Console.WriteLine(new Invitation(members).Write("reading night"));
Console.WriteLine(new Invitation(new TwoNames()).Write("test evening"));      // a double with one member

// What an invitation needs to know, and not one method more
public interface IMemberNames
{
    IEnumerable<string> Names { get; }
}

public interface IMemberAddresses
{
    string? AddressOf(string name);
}

public interface IMemberChanges
{
    void Add(string name, string address);
    bool Remove(string name);
}

// One class may play several roles
public sealed class MemberFile : IMemberNames, IMemberAddresses, IMemberChanges
{
    private readonly SortedDictionary<string, string> addresses = [];

    public IEnumerable<string> Names => addresses.Keys;
    public string? AddressOf(string name) => addresses.GetValueOrDefault(name);
    public void Add(string name, string address) => addresses.Add(name, address);
    public bool Remove(string name) => addresses.Remove(name);
}

public sealed class Invitation(IMemberNames members)
{
    public string Write(string occasion) => $"{string.Join(" and ", members.Names)}: you are invited to our {occasion}";
}

public sealed class TwoNames : IMemberNames
{
    public IEnumerable<string> Names => ["A", "B"];
}
