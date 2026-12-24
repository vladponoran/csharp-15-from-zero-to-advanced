// Listing 47.26: when the object of an attribute is created
using System.Reflection;

Console.WriteLine("the program begins");
var book = new Book();
Console.WriteLine("there is a book");
Console.WriteLine($"IsDefined: {typeof(Book).IsDefined(typeof(StampAttribute))}");

StampAttribute first = typeof(Book).GetCustomAttribute<StampAttribute>()!;
StampAttribute second = typeof(Book).GetCustomAttribute<StampAttribute>()!;
Console.WriteLine($"the same object: {ReferenceEquals(first, second)}, equal: {first.Equals(second)}");

// The description, without creating the attribute
CustomAttributeData data = typeof(Book).GetCustomAttributesData().Single(a => a.AttributeType == typeof(StampAttribute));
Console.WriteLine($"in the metadata: {data}");
Console.WriteLine($"  constructor: {data.Constructor}, arguments: {string.Join(", ", data.ConstructorArguments)}, named: {string.Join(", ", data.NamedArguments)}");

[Stamp("City library", Year = 2027)]
class Book;

class StampAttribute : Attribute
{
    public StampAttribute(string owner)
    {
        Owner = owner;
        Console.WriteLine($"  (a stamp is created for {owner})");
    }

    public string Owner { get; }
    public int Year { get; set; }
}
