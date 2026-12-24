// Listing 27.7: a read-only collection protects the collection, not its elements
using System.Collections.ObjectModel;

List<Copy> copies = [new Copy("Dune", 3), new Copy("Emma", 5)];
ReadOnlyCollection<Copy> view = copies.AsReadOnly();

view[0].Shelf = 99;                      // allowed: the element is an ordinary mutable object
Console.WriteLine($"through the view: {view[0]}");
Console.WriteLine($"in the list:      {copies[0]}");

List<Spot> spots = [new Spot("Dune", 3)];
ReadOnlyCollection<Spot> spotView = spots.AsReadOnly();
Spot spot = spotView[0];                 // a struct element is copied out
spot.Shelf = 99;                         // changes the copy only
Console.WriteLine($"struct element:   {spotView[0]}");

class Copy(string title, int shelf)
{
    public string Title { get; } = title;
    public int Shelf { get; set; } = shelf;
    public override string ToString() => $"{Title} on shelf {Shelf}";
}

record struct Spot(string Title, int Shelf);
