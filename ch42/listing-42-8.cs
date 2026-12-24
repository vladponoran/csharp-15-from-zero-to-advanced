// Listing 42.8: the most important options
#:property PublishAot=false
using System.Text.Json;
using System.Text.Json.Serialization;

var book = new Book("Dune", 1965, Subtitle: null, PagesRead: 0);
Write("default", new JsonSerializerOptions());
Write("CamelCase", new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
Write("SnakeCaseLower", new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower });
Write("WhenWritingNull", new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });
Write("WhenWritingDefault", new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault });
Write("Web", JsonSerializerOptions.Web);
Console.WriteLine(JsonSerializer.Serialize(new[] { 1 }, new JsonSerializerOptions { WriteIndented = true, IndentCharacter = '\t', IndentSize = 1, NewLine = "\n" })
    .Replace("\t", "<tab>").Replace("\n", "<lf>"));

string json = """
    {
      // written by hand
      "title": "Dune",
      "YEAR": "1965",
    }
    """;
Read("default", new JsonSerializerOptions());
Read("tolerant", new()
{
    ReadCommentHandling = JsonCommentHandling.Skip,
    AllowTrailingCommas = true,
    PropertyNameCaseInsensitive = true,
    NumberHandling = JsonNumberHandling.AllowReadingFromString,
});

void Write(string name, JsonSerializerOptions options) => Console.WriteLine($"{name,-19}{JsonSerializer.Serialize(book, options)}");

void Read(string name, JsonSerializerOptions options)
{
    try
    {
        Console.WriteLine($"{name}: {JsonSerializer.Deserialize<Book>(json, options)}");
    }
    catch (JsonException e)
    {
        Console.WriteLine($"{name}: {e.Message}");
    }
}

record Book(string Title, int Year, string? Subtitle, int PagesRead);
