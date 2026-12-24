// Listing 42.20: the declared type decides, and a discriminator brings the real one back
#:property PublishAot=false
using System.Text.Json;
using System.Text.Json.Serialization;

Plain dune = new PlainBook("Dune", "Herbert");
Console.WriteLine($"as Plain:     {JsonSerializer.Serialize(dune)}");
Console.WriteLine($"as object:    {JsonSerializer.Serialize<object>(dune)}");
Console.WriteLine($"in an array:  {JsonSerializer.Serialize(new[] { dune, new Plain("Map") })}");

Item[] items = [new Book("Dune", "Herbert"), new Magazine("Nature", 7), new Item("Map")];
string json = JsonSerializer.Serialize(items);
Console.WriteLine($"with types:   {json}");
Console.WriteLine($"read again:   {string.Join(", ", JsonSerializer.Deserialize<Item[]>(json)!.Select(i => i.GetType().Name))}");
Console.WriteLine($"as Book:      {JsonSerializer.Serialize((Book)items[0])}");          // no discriminator: nobody asked for an Item
try
{
    JsonSerializer.Serialize<Item>(new Poster("Moon", 90));
}
catch (NotSupportedException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

record Plain(string Title);
record PlainBook(string Title, string Author) : Plain(Title);

[JsonDerivedType(typeof(Book), "book")]
[JsonDerivedType(typeof(Magazine), "magazine")]
record Item(string Title);
record Book(string Title, string Author) : Item(Title);
record Magazine(string Title, int Issue) : Item(Title);
record Poster(string Title, int Width) : Item(Title);              // forgotten in the list
