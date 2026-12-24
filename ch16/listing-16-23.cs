// Listing 16.23: what every object inherits from object
using Library.Catalog;

Book first = new Book("Dune");
Book second = new Book("Dune");
Book alias = first;
Plain plain = new Plain();

Console.WriteLine($"ToString(): {first.ToString()} | {plain} | {new Shelf.Slot()}");
Console.WriteLine($"GetType(): {first.GetType()}, Name: {first.GetType().Name}, base: {first.GetType().BaseType}");
Console.WriteLine($"Equals: first/second {first.Equals(second)}, first/alias {first.Equals(alias)}");
Console.WriteLine($"==: first/second {first == second}, first/alias {first == alias}");
Console.WriteLine($"GetHashCode: first/alias equal {first.GetHashCode() == alias.GetHashCode()}, first/second equal {first.GetHashCode() == second.GetHashCode()}");
Console.WriteLine($"object.ReferenceEquals(first, alias): {object.ReferenceEquals(first, alias)}");

object anything = first;                            // every class converts implicitly to object
Console.WriteLine($"through object: {anything.GetType().Name}, typeof(object).BaseType is null: {typeof(object).BaseType is null}");
Console.WriteLine($"object.Equals(first, null): {object.Equals(first, null)}, object.Equals(null, null): {object.Equals(null, null)}");

class Plain { }                                     // in the global namespace

namespace Library.Catalog
{
    class Book
    {
        public Book(string title) => Title = title;
        public string Title { get; }
    }

    class Shelf
    {
        public class Slot { }                       // a nested class
    }
}
