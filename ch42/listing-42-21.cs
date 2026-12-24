// Listing 42.21: a closed hierarchy knows its derived types
#:property PublishAot=false
using System.Text.Json;
using System.Text.Json.Serialization;

DeskEvent[] events = [new Lent("Dune", "Ana"), new Returned("Dune", 3), new Joined("Mia", Trial: true)];
Console.WriteLine($"default:  {JsonSerializer.Serialize(events)}");

var options = new JsonSerializerOptions { InferClosedTypePolymorphism = true };              // new in .NET 11
string json = JsonSerializer.Serialize(events, options);
Console.WriteLine($"inferred: {json}");
foreach (DeskEvent e in JsonSerializer.Deserialize<DeskEvent[]>(json, options)!)
{
    Console.WriteLine($"  {Describe(e)}");
}
Console.WriteLine($"one type: {JsonSerializer.Serialize<Shape>(new Circle(2))}");

string[] texts =
[
    """{"$type":"Returned","Title":"Emma","DaysLate":0}""",
    """{"$type":"Stolen","Title":"Emma"}""",
    """{"Title":"Emma","Reader":"Ion"}""",
    """{"Title":"Emma","Reader":"Ion","$type":"Lent"}""",
];
foreach (string text in texts)
{
    try
    {
        Console.WriteLine($"{text}\n  {JsonSerializer.Deserialize<DeskEvent>(text, options)}");
    }
    catch (Exception e)
    {
        Console.WriteLine($"{text}\n  {e.GetType().Name}: {e.Message}");
    }
}
var anywhere = new JsonSerializerOptions(options) { AllowOutOfOrderMetadataProperties = true };
Console.WriteLine($"allowed anywhere: {JsonSerializer.Deserialize<DeskEvent>(texts[3], anywhere)}");

static string Describe(DeskEvent e) => e switch                    // no discard: the hierarchy is closed
{
    Lent(var title, var reader) => $"{title} went to {reader}",
    Returned(var title, var days) => $"{title} came back, {days} days late",
    Joined(var name, _) => $"{name} is a new member",
};

closed record DeskEvent;
sealed record Lent(string Title, string Reader) : DeskEvent;
sealed record Returned(string Title, int DaysLate) : DeskEvent;
closed record MemberEvent : DeskEvent;                             // a level in between
sealed record Joined(string Name, bool Trial) : MemberEvent;

[JsonPolymorphic(InferClosedTypePolymorphism = true)]              // the same, for a single hierarchy
closed record Shape;
sealed record Circle(double Radius) : Shape;
