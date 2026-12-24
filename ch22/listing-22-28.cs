// Listing 22.28: a union that is a class
using System.Runtime.CompilerServices;

Lookup found = new Lookup(new Book("Dune"));
Lookup failed = new Lookup(new KeyNotFoundException("no book 42"));
Lookup? missing = null;                              // a null reference to a Lookup
Lookup empty = new Lookup((Book?)null);              // a Lookup whose Value is null

Console.WriteLine(Describe(found));
Console.WriteLine(Describe(failed));
Console.WriteLine(Describe(missing));
Console.WriteLine(Describe(empty));
Console.WriteLine($"same object after assignment: {ReferenceEquals(found, Copy(found))}");

static string Describe(Lookup? lookup) => lookup switch
{
    Book book => $"found {book.Title}",
    Exception error => $"error: {error.Message}",
    null => "null: either no Lookup or no Value",
};

static Lookup Copy(Lookup lookup) => lookup;         // a reference, not a copy

[Union]
public sealed class Lookup : IUnion
{
    public Lookup(Book? value) => Value = value;
    public Lookup(Exception? value) => Value = value;
    public object? Value { get; }
}

public record class Book(string Title);
