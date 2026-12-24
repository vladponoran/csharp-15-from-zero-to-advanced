// Listing 42.25: the compiler writes the code, and nothing has to be discovered at run time
using System.Text.Json;
using System.Text.Json.Serialization;

var dune = new Book("Dune", 1965, Binding.Hard);
string json = JsonSerializer.Serialize(dune, LibraryContext.Default.Book);
Console.WriteLine(json);
Console.WriteLine(JsonSerializer.Deserialize(json, LibraryContext.Default.Book));

List<Book> books = [dune, new("Emma", 1815, Binding.Soft)];
Console.WriteLine(JsonSerializer.Serialize(books, LibraryContext.Default.ListBook));

// The other way of using a context: as the source of information for ordinary options
var options = new JsonSerializerOptions { TypeInfoResolver = LibraryContext.Default, WriteIndented = true };
Console.WriteLine(JsonSerializer.Serialize(dune, options.GetTypeInfo<Book>()));              // GetTypeInfo<T>: new in .NET 11

try
{
    options.GetTypeInfo<HashSet<Book>>();
}
catch (NotSupportedException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

enum Binding { Soft, Hard }
record Book(string Title, int Year, Binding Binding);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(Book))]
[JsonSerializable(typeof(List<Book>))]
partial class LibraryContext : JsonSerializerContext;
