// Listing 42.10: attributes decide about a single class or property
#:property PublishAot=false
using System.Text.Json;
using System.Text.Json.Serialization;

var book = new Book("978-0441013593", "Dune") { Shelf = "A3", Copies = 3, Note = null };
string json = JsonSerializer.Serialize(book);
Console.WriteLine(json);

Book copy = JsonSerializer.Deserialize<Book>("""
    {"isbn":"978-0141439587","Title":"Emma","shelf":"B1","SearchKey":"x","Copies":2,"publisher":"Penguin","rating":{"stars":5}}
    """)!;
Console.WriteLine($"{copy.Isbn}, {copy.Title}, shelf {copy.Shelf}, copies {copy.Copies}, key {copy.SearchKey}");
Console.WriteLine($"unknown properties: {string.Join(", ", copy.Other!.Select(p => $"{p.Key} = {p.Value}"))}");
Console.WriteLine(JsonSerializer.Serialize(copy));

class Book(string isbn, string title)
{
    [JsonPropertyName("isbn")]                                     // exactly this name, whatever the policy says
    public string Isbn { get; } = isbn;

    [JsonPropertyOrder(-1)]                                        // before the others, whose order is 0
    public string Title { get; } = title;

    [JsonNamingPolicy(JsonKnownNamingPolicy.CamelCase)]            // new in .NET 11
    public string? Shelf { get; set; }

    [JsonIgnore]                                                   // neither written nor read
    public string SearchKey => Title.ToUpperInvariant();

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Note { get; set; }

    [JsonInclude]                                                  // a field, although fields are not included
    public int Copies;

    [JsonExtensionData]                                            // takes everything that has no place of its own
    public Dictionary<string, JsonElement>? Other { get; set; }
}
