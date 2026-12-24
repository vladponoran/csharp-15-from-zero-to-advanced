// Listing 42.17: objects that refer to each other
#:property PublishAot=false
using System.Text.Json;
using System.Text.Json.Serialization;

var herbert = new Author { Name = "Herbert" };
herbert.Books.Add(new Book { Title = "Dune", Author = herbert });
herbert.Books.Add(new Book { Title = "Dune Messiah", Author = herbert });

try
{
    JsonSerializer.Serialize(herbert);
}
catch (JsonException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message[..98]}...");
}
Console.WriteLine($"IgnoreCycles: {JsonSerializer.Serialize(herbert, new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.IgnoreCycles })}");

var preserve = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.Preserve };
string json = JsonSerializer.Serialize(herbert, preserve);
Console.WriteLine($"Preserve:     {json}");
Author copy = JsonSerializer.Deserialize<Author>(json, preserve)!;
Console.WriteLine($"the circle is closed again: {ReferenceEquals(copy, copy.Books[1].Author)}");

// Without a circle: one object that is used twice becomes two
Book[] shelf = [herbert.Books[0], herbert.Books[0]];
shelf[0].Author = null;
Book[] read = JsonSerializer.Deserialize<Book[]>(JsonSerializer.Serialize(shelf))!;
Console.WriteLine($"the same book twice, before: {ReferenceEquals(shelf[0], shelf[1])}, after: {ReferenceEquals(read[0], read[1])}");

class Author
{
    public string Name { get; set; } = "";
    public List<Book> Books { get; set; } = [];
}

class Book
{
    public string Title { get; set; } = "";
    public Author? Author { get; set; }
}
