// Listing 42.1: an object becomes a text, and the text an object
#:property PublishAot=false
using System.Text.Json;

var dune = new Book("Dune", 1965, ["Frank Herbert"]);
string json = JsonSerializer.Serialize(dune);
Console.WriteLine(json);

Book copy = JsonSerializer.Deserialize<Book>(json)!;               // can return null, hence the !
Console.WriteLine($"{copy.Title}, {copy.Year}, {copy.Authors[0]}");
Console.WriteLine($"the same object: {ReferenceEquals(dune, copy)}, the same title: {dune.Title == copy.Title}");

Book[] books = [dune, new("Good Omens", 1990, ["Terry Pratchett", "Neil Gaiman"])];
var indented = new JsonSerializerOptions { WriteIndented = true };
Console.WriteLine(JsonSerializer.Serialize(books, indented));

List<Book> list = JsonSerializer.Deserialize<List<Book>>(JsonSerializer.Serialize(books))!;
Console.WriteLine($"an array was written, a list was read: {list.Count} books");

record Book(string Title, int Year, string[] Authors);
