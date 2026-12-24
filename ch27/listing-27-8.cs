// Listing 27.8: immutable collections return a new collection from every change
using System.Collections.Immutable;

ImmutableList<string> first = ["Dune", "Emma"];              // a collection expression
ImmutableList<string> second = first.Add("Walden");           // a new list; first is unchanged
ImmutableList<string> third = second.SetItem(0, "Dune Messiah").Remove("Emma");
Console.WriteLine($"first:  {string.Join(", ", first)}");
Console.WriteLine($"second: {string.Join(", ", second)}");
Console.WriteLine($"third:  {string.Join(", ", third)}");

first.Add("Ulysses");                                         // the result is thrown away
Console.WriteLine($"first after a lost Add: {first.Count} elements");

ImmutableList<string> none = ImmutableList<string>.Empty;
Console.WriteLine($"Empty.Add: {none.Add("Beloved").Count}, Empty is still {none.Count}, the same object: {ReferenceEquals(none, ImmutableList<string>.Empty)}");
Console.WriteLine($"Remove of a missing item returns the same object: {ReferenceEquals(third, third.Remove("Emma"))}");

ImmutableDictionary<string, int> stock = ImmutableDictionary.Create<string, int>(StringComparer.OrdinalIgnoreCase);
stock = stock.Add("Dune", 3).Add("Emma", 2);                  // reassign the variable to keep the change
ImmutableDictionary<string, int> updated = stock.SetItem("DUNE", 4);
Console.WriteLine($"stock:   Dune {stock["dune"]}; updated: Dune {updated["dune"]}, {updated.Count} keys");
Console.WriteLine($"Add of an equal pair: {ReferenceEquals(stock, stock.Add("dune", 3))}");  // same key, same value
try
{
    stock.Add("dune", 1);
}
catch (ArgumentException e)
{
    Console.WriteLine($"Add:     {e.GetType().Name}: {e.Message}");
}

ImmutableHashSet<string> tags = ImmutableHashSet.Create("sf", "classic");
ImmutableHashSet<string> more = tags.Union(["poetry", "sf"]);
Console.WriteLine($"tags:    {tags.Count}, more: {more.Count}");

ImmutableStack<string> events = ImmutableStack<string>.Empty.Push("lent Dune").Push("returned Dune");
ImmutableStack<string> older = events.Pop(out string latest);
Console.WriteLine($"stack:   latest '{latest}', then '{older.Peek()}', events still has the latest on top: '{events.Peek()}'");

string[] source = ["Persuasion", "Emma"];
ImmutableArray<string> fixedCopy = source.ToImmutableArray(); // copies the array
source[0] = "(changed)";
Console.WriteLine($"array:   {string.Join(", ", fixedCopy)}");
