// Listing 20.3: what the generated ToString prints, and how to change it
using System.Text;

Console.WriteLine(new Member { Name = "Ana", Born = 1990 });
Console.WriteLine(new Member { Name = null, Born = 2001 });
Console.WriteLine(new Reader("R-7", ["Dune", "Emma"], new Member { Name = "Ion", Born = 1985 }));
Console.WriteLine(new Ticket("T-1", 3));
Console.WriteLine(new Card("C-9", "Ana"));
Console.WriteLine(new Empty());
Console.WriteLine($"members created: {Member.Created}");

Node node = new Node { Value = 1 };
node.Next = node;                                // a cycle: the node refers to itself
try
{
    Console.WriteLine(node);
}
catch (InsufficientExecutionStackException e)
{
    Console.WriteLine($"ToString of a cycle: {e.GetType().Name}");
}

record Member
{
    public static int Created;                   // static: not printed
    private int visits;                          // private: not printed

    public Member() => Created++;
    public string? Name { get; init; }
    public int Born { get; init; }
    public int Age => 2026 - Born;               // computed public property: printed
    public int Visit() => ++visits;              // methods are never printed
}

record Reader(string Id, string[] Loans, Member Owner);

record Ticket(string Id, int Copies)
{
    protected virtual bool PrintMembers(StringBuilder builder)
    {
        builder.Append($"{Id} x{Copies}");
        return true;
    }
}

record Card(string Id, string Holder)
{
    public override string ToString() => $"card {Id} of {Holder}";
}

record Empty;

record Node
{
    public int Value { get; init; }
    public Node? Next { get; set; }
}
