#!/usr/bin/env dotnet
#:property PublishAot=false
// Listing 47.9: any object as a text
using System.Collections;
using System.Globalization;
using System.Reflection;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var shelf = new Shelf("Science fiction", [new Book("Dune", 1965, new Author("Frank Herbert")), new Book("Solaris", 1961, null)]);
Console.WriteLine(Describe(shelf));
Console.WriteLine(Describe(new { Title = "Emma", Price = 9.5m, Added = new DateOnly(2027, 3, 26) }));
Console.WriteLine(Describe((object[])["text", 42, 'c', Genre.Novel]));
Console.WriteLine(Describe(null));

static string Describe(object? value) => value switch
{
    null => "null",
    string text => $"\"{text}\"",
    IFormattable simple => simple.ToString(null, CultureInfo.InvariantCulture),               // numbers, dates, enums, char
    IEnumerable list => $"[{string.Join(", ", list.Cast<object?>().Select(Describe))}]",
    _ when value.GetType().IsPrimitive => value.ToString()!,                                  // bool
    _ => $"{value.GetType().Name.Split('`')[0]} {{ {string.Join(", ", Readable(value.GetType()).Select(p => $"{p.Name}: {Describe(p.GetValue(value))}"))} }}",
};

// An indexer is a property with parameters, and it cannot be read without arguments
static IEnumerable<PropertyInfo> Readable(Type type) =>
    type.GetProperties().Where(property => property.GetMethod is { IsPublic: true, IsStatic: false } && property.GetIndexParameters().Length == 0);

enum Genre { Novel }

class Author(string name) { public string Name => name; }

class Book(string title, int year, Author? author)
{
    public string Title => title;
    public int Year => year;
    public Author? Author => author;
    public char this[int index] => title[index];
}

class Shelf(string name, Book[] books)
{
    public static int Count => 1;
    public string Name => name;
    public Book[] Books => books;
}
