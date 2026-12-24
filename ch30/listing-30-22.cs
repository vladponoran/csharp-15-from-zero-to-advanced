// Listing 30.22: a record is only as immutable as the types of its members
using System.Collections.Immutable;

var ana = new Reader("Ana", ["Dune", "Emma"]);
var copy = ana with { Name = "Ana's twin" };             // with copies the reference to the list
copy.Favorites.Add("Walden");
Console.WriteLine($"Ana's favorites: {string.Join(", ", ana.Favorites)}");
Console.WriteLine($"same list object: {ReferenceEquals(ana.Favorites, copy.Favorites)}");

var shelf = new Shelf(["Dune", "Emma"]);
shelf.Titles[0] = "Changed";                              // readonly protects the field, not the array
Console.WriteLine($"shelf: {string.Join(", ", shelf.Titles)}");

var ion = new SafeReader("Ion", ["Dune", "Emma"]);
var ion2 = ion with { Favorites = ion.Favorites.Add("Walden") };   // a new array; the old one stays
Console.WriteLine($"Ion: {string.Join(", ", ion.Favorites)} | changed copy: {string.Join(", ", ion2.Favorites)}");

var list = ImmutableList.Create("a", "b", "c");
var longer = list.Add("d");
var same = list.Remove("x");                              // nothing to remove: the same object comes back
Console.WriteLine($"list {list.Count}, longer {longer.Count}, Remove(\"x\") returned the same object: {ReferenceEquals(list, same)}");

record Reader(string Name, List<string> Favorites);       // shallow: the list can change

sealed class Shelf(string[] titles)
{
    public readonly string[] Titles = titles;
}

record SafeReader(string Name, ImmutableArray<string> Favorites);   // deep, as long as the elements are immutable
