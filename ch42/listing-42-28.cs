// Listing 42.28: what the compiler says about JSON
using System.Text.Json;
using System.Text.Json.Serialization;

var book = new Book("Dune", 1965);
string json = JsonSerializer.Serialize(book);                      // reflection, in an app without reflection
Book copy = JsonSerializer.Deserialize("{}", BookContext.Default.Book);                      // may be null
json = JsonSerializer.Serialize(book, BookContext.Default.Magazine);                         // not in the list
string text = JsonDocument.Parse("{}").RootElement;                // an element is not a text
const JsonSerializerOptions Options = new() { WriteIndented = true };                        // an object is not a constant

record Book(string Title, int Year);
record Magazine(string Title);
record Cat(string Name, int Lives);
record Dog(string Name, string Breed);
union Pet(Cat, Dog);

class Wide
{
    [JsonConverter(typeof(string))]                                // not a converter
    public int Width { get; set; }
}

[JsonSerializable(typeof(Book))]
partial class BookContext : JsonSerializerContext;

[JsonSerializable(typeof(Pet))]                                    // two cases that are both objects
[JsonSerializable(typeof(Wide))]
partial class OtherContext : JsonSerializerContext;
