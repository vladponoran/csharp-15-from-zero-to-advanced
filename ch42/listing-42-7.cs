// Listing 42.7: JSON without a class of our own
#:property PublishAot=false
using System.Text.Json;
using System.Text.Json.Nodes;

string json = """
    {
      "library": "North",
      "open": true,
      "shelves": [
        { "name": "A3", "books": ["Dune", "Emma"] },
        { "name": "B1", "books": [] }
      ]
    }
    """;

// JsonNode: a tree that can be changed
JsonNode root = JsonNode.Parse(json)!;
Console.WriteLine($"{(string)root["library"]!}: {root["shelves"]!.AsArray().Count} shelves, the first book is {root["shelves"]![0]!["books"]![0]}");
Console.WriteLine($"something that is not there: {root["address"]?["street"]?.ToString() ?? "null"}");
root["open"] = false;
root["shelves"]![1]!["books"]!.AsArray().Add("Kim");
root.AsObject().Remove("library");
root["address"] = new JsonObject { ["city"] = "Cluj", ["number"] = 5 };
Console.WriteLine(root.ToJsonString());

// JsonDocument: a tree that can only be read, and uses less memory
using (JsonDocument document = JsonDocument.Parse(json))
{
    foreach (JsonElement shelf in document.RootElement.GetProperty("shelves").EnumerateArray())
    {
        Console.WriteLine($"  {shelf.GetProperty("name").GetString()}: {shelf.GetProperty("books").GetArrayLength()} books, {shelf.GetProperty("books").ValueKind}");
    }
}

// Three ways of being wrong
Try(() => (int)root["address"]!["city"]!);
Try(() => root["shelves"]!["name"]);
Try(() => root["address"]!["street"]!.ToString());

static void Try(Func<object?> action)
{
    try
    {
        Console.WriteLine(action());
    }
    catch (Exception e)
    {
        Console.WriteLine($"{e.GetType().Name}: {e.Message}");
    }
}
