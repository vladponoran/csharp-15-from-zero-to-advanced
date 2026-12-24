// Listing 42.11: how strict should the reader be?
#:property PublishAot=false
using System.Text.Json;
using System.Text.Json.Serialization;

(string What, string Json)[] texts =
[
    ("complete", """{"Title":"Dune","Year":1965,"Shelf":"A3"}"""),
    ("Title is missing", """{"Year":1965,"Shelf":"A3"}"""),
    ("Shelf is missing", """{"Title":"Dune","Year":1965}"""),
    ("Title is null", """{"Title":null,"Year":1965,"Shelf":"A3"}"""),
    ("unknown", """{"Title":"Dune","Year":1965,"Shelf":"A3","Color":"red"}"""),
    ("twice", """{"Title":"Dune","Title":"Emma","Year":1965,"Shelf":"A3"}"""),
    ("other letters", """{"title":"Dune","Year":1965,"Shelf":"A3"}"""),
];
JsonSerializerOptions nullable = new() { RespectNullableAnnotations = true };
JsonSerializerOptions constructor = new() { RespectRequiredConstructorParameters = true };
JsonSerializerOptions unmapped = new() { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
JsonSerializerOptions duplicates = new() { AllowDuplicateProperties = false };

Console.WriteLine($"{"",-18}default  nullable  constructor  unmapped  duplicates  Strict  Web");
foreach (var (what, json) in texts)
{
    Console.WriteLine($"{what,-18}{Try(json, JsonSerializerOptions.Default),-9}{Try(json, nullable),-10}{Try(json, constructor),-13}"
        + $"{Try(json, unmapped),-10}{Try(json, duplicates),-12}{Try(json, JsonSerializerOptions.Strict),-8}{Try(json, JsonSerializerOptions.Web)}");
}
foreach (var (what, json) in texts[1..])
{
    try
    {
        JsonSerializer.Deserialize<Book>(json, JsonSerializerOptions.Strict);
    }
    catch (JsonException e)
    {
        Console.WriteLine($"{what}: {e.Message}");
    }
}

static string Try(string json, JsonSerializerOptions options)
{
    try
    {
        JsonSerializer.Deserialize<Book>(json, options);
        return "ok";
    }
    catch (JsonException)
    {
        return "-";
    }
}

record Book(string Title, int Year)
{
    public required string Shelf { get; init; }
}
