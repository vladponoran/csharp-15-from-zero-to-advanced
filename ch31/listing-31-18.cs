// Listing 31.18: anonymous types: what the compiler generates, and how their values compare
using System.Reflection;

Book dune = new("Dune", "Herbert", 1965, 412);

// The property names are written, or inferred from a variable or a member access
var a = new { Title = "Dune", Year = 1965 };
string title = "Dune";
var b = new { title, dune.Year };                     // properties: title, Year
var c = new { dune.Title, Century = dune.Year / 100 + 1 };
Console.WriteLine($"a: {a}");
Console.WriteLine($"b: {b}");
Console.WriteLine($"c: {c}");

// Equal values: Equals and GetHashCode compare the properties; == compares references
var a2 = new { Title = "Dune", Year = 1965 };
Console.WriteLine($"a.Equals(a2): {a.Equals(a2)}, same hash code: {a.GetHashCode() == a2.GetHashCode()}, a == a2: {a == a2}");

// Same names, types and order in one assembly: one type. Another order: another type.
var reordered = new { Year = 1965, Title = "Dune" };
Console.WriteLine($"a and a2 share a type: {a.GetType() == a2.GetType()}; a and reordered: {a.GetType() == reordered.GetType()}");

// with creates a modified copy (C# 10)
var reprint = a with { Year = 2005 };
Console.WriteLine($"reprint: {reprint}, original: {a}");

// What the compiler generated
Type type = a.GetType();
Console.WriteLine($"name: {type.Name}, generic: {type.IsGenericType}, sealed: {type.IsSealed}, public: {type.IsPublic}, class: {type.IsClass}");
foreach (PropertyInfo property in type.GetProperties())
{
    Console.WriteLine($"  {property.Name}: {property.PropertyType.Name}, can write: {property.CanWrite}");
}

record Book(string Title, string Author, int Year, int Pages);
