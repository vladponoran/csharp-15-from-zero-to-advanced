#!/usr/bin/env dotnet
// Listing 47.10: writing properties
using System.Reflection;

var book = new Book { Title = "Dune", Year = 1965 };
Set(book, "Year", 1966);
Set(book, "Title", "Dune Messiah");                            // init: only the compiler knows this rule
Set(book, "Copies", 3);                                        // the setter is private
Set(book, "Code", "D-1");                                      // there is no setter
Set(book, "Year", "1967");
Set(book, "Year", (byte)67);
Set(book, "Year", 1967L);
Set(book, "Year", null);
Console.WriteLine(book);

// A struct in a variable of the type object is a copy in a box
var place = new Place { Row = 1 };
PropertyInfo row = typeof(Place).GetProperty("Row")!;
row.SetValue(place, 7);
Console.WriteLine($"set on the variable: {place.Row}");
object box = place;
row.SetValue(box, 7);
place = (Place)box;
Console.WriteLine($"set in a box and taken out again: {place.Row}");

static void Set(Book book, string name, object? value)
{
    string text = $"{name} = {(value is null ? "null" : $"{value} ({value.GetType().Name})")}";
    try
    {
        typeof(Book).GetProperty(name)!.SetValue(book, value);
        Console.WriteLine($"{text}: done");
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"{text}: {e.Message}");
    }
}

class Book
{
    public required string Title { get; init; }
    public int Year { get; set; }
    public int Copies { get; private set; }
    public string Code => $"{Title[0]}-{Year}";
    public override string ToString() => $"{Title}, {Year}, {Copies} copies, {Code}";
}

struct Place { public int Row { get; set; } }
