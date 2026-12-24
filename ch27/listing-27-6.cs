// Listing 27.6: read-only wrappers are views of a collection that someone else can change
using System.Collections.ObjectModel;

List<string> titles = ["Dune", "Emma"];
ReadOnlyCollection<string> view = titles.AsReadOnly();     // a wrapper around the same list
Console.WriteLine($"view:        {string.Join(", ", view)} ({view.GetType().Name})");

titles.Add("Walden");                                       // the owner changes the list...
Console.WriteLine($"after Add:   {string.Join(", ", view)}"); // ...and the view shows it
IReadOnlyList<string> exposed = view;                       // what a class would return
Console.WriteLine($"is a List:   {exposed is List<string>}, IsReadOnly: {((ICollection<string>)view).IsReadOnly}");

IList<string> asList = view;                                // ReadOnlyCollection<T> implements IList<T>
try
{
    asList.Add("(forged)");                                 // ...but every change throws
}
catch (NotSupportedException e)
{
    Console.WriteLine($"Add:         {e.GetType().Name}: {e.Message}");
}
try
{
    asList[0] = "(forged)";
}
catch (NotSupportedException e)
{
    Console.WriteLine($"indexer:     {e.GetType().Name}: {e.Message}");
}

var stock = new Dictionary<string, int> { ["Dune"] = 3 };
ReadOnlyDictionary<string, int> stockView = stock.AsReadOnly();
stock["Emma"] = 2;
Console.WriteLine($"dictionary:  {stockView.Count} keys, Emma = {stockView["Emma"]}");

HashSet<string> tags = ["sf", "classic"];
var tagView = new ReadOnlySet<string>(tags);                // .NET 9
tags.Remove("sf");
Console.WriteLine($"set:         {string.Join(", ", tagView)}, contains sf: {tagView.Contains("sf")}");

ReadOnlyCollection<string> none = ReadOnlyCollection<string>.Empty;
Console.WriteLine($"Empty:       {none.Count} elements, the same object each time: {ReferenceEquals(none, ReadOnlyCollection<string>.Empty)}");
