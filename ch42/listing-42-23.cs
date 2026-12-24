// Listing 42.23: unions whose cases are all objects
#:property PublishAot=false
using System.Text.Json;
using System.Text.Json.Serialization;

Contact ana = new Email("Ana", "ana@example.com");
Console.WriteLine($"written: {JsonSerializer.Serialize(ana)}");
Try("""{"Name":"Ana","Address":"ana@example.com"}""", JsonSerializerOptions.Default);

// A classifier that looks at the names of the properties (new in .NET 11)
var structural = new JsonSerializerOptions { TypeClassifiers = { new JsonUnionTypeStructuralClassifier() } };
Try("""{"Name":"Ana","Address":"ana@example.com"}""", structural);
Try("""{"Name":"Ion","Number":"0722 000 000","Mobile":true}""", structural);
Try("""{"Number":"0722 000 000"}""", structural);
Try("""{"Name":"Ion"}""", structural);
Try("""{"Name":"Ion","Number":"0722 000 000","Address":"ion@example.com"}""", structural);
Try("""{"Name":"Ion","number":"0722 000 000"}""", structural);

// The names decide, so a new property can change the meaning of an old text
try
{
    JsonSerializer.Deserialize<Twins>("""{"Id":1}""", structural);
}
catch (NotSupportedException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

static void Try(string json, JsonSerializerOptions options)
{
    try
    {
        Console.WriteLine($"{json}\n  {JsonSerializer.Deserialize<Contact>(json, options).Value}");
    }
    catch (JsonException e)
    {
        Console.WriteLine($"{json}\n  {e.Message}");
    }
}

record Email(string Name, string Address);
record Phone(string Name, string Number, bool Mobile = false);
union Contact(Email, Phone);

record Created(int Id);
record Deleted(int Id);
union Twins(Created, Deleted);
