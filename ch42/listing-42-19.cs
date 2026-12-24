// Listing 42.19: old files and a new class
#:property PublishAot=false
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

string first = """{"Title":"Good Omens","Author":"Terry Pratchett, Neil Gaiman","Price":9.99}""";
string second = """{"Version":2,"Title":"Good Omens","Authors":["Terry Pratchett","Neil Gaiman"],"Pages":288}""";
string third = """{"Version":3,"Title":"Good Omens","Authors":["Terry Pratchett","Neil Gaiman"],"Language":"en","Rating":4.5}""";

foreach (string json in new[] { first, second, third })
{
    try
    {
        Console.WriteLine(JsonSerializer.Serialize(Load(json)));
    }
    catch (NotSupportedException e)
    {
        Console.WriteLine($"{e.GetType().Name}: {e.Message}");
    }
}

// The oldest form is changed into the next one as a tree, before the class of today sees it
static Book Load(string json)
{
    JsonObject tree = JsonNode.Parse(json)!.AsObject();
    int version = (int?)tree["Version"] ?? 1;                      // the first files had no version
    if (version == 1)
    {
        string authors = (string)tree["Author"]!;
        tree.Remove("Author");
        tree["Authors"] = new JsonArray([.. authors.Split(", ").Select(a => (JsonNode)a)]);
        version = 2;
    }
    if (version > 2)
    {
        throw new NotSupportedException($"the file has version {version}, this program knows only 2");
    }
    return tree.Deserialize<Book>()!;
}

record Book(string Title, string[] Authors)
{
    [JsonPropertyOrder(-1)]
    public int Version => 2;                                       // written, and ignored when reading
    public int? Pages { get; init; }                               // added later: null in the old files
    public string Language { get; init; } = "unknown";             // added later, with a value for the old files
}
