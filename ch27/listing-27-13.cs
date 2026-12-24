// Listing 27.13: frozen collections are built once and then only read
using System.Collections.Frozen;

var source = new Dictionary<string, string>
{
    ["SF"] = "Science fiction",
    ["CL"] = "Classics",
    ["PO"] = "Poetry",
};
FrozenDictionary<string, string> shelves = source.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
source["HI"] = "History";                                     // the frozen copy does not see this

Console.WriteLine($"sf:          {shelves["sf"]}");
Console.WriteLine($"HI found:    {shelves.TryGetValue("HI", out string? history)} ({history ?? "null"})");
Console.WriteLine($"count:       {shelves.Count}, comparer: {shelves.Comparer.GetType().Name}");
Console.WriteLine($"type:        {shelves.GetType().Name}");
Console.WriteLine($"keys:        {string.Join(", ", shelves.Keys)} ({shelves.Keys.GetType().Name})");

IDictionary<string, string> asDictionary = shelves;
try
{
    asDictionary.Add("HI", "History");
}
catch (NotSupportedException e)
{
    Console.WriteLine($"Add:         {e.GetType().Name}: {e.Message}");
}

FrozenSet<int> leapYears = FrozenSet.Create(1964, 1968, 1972, 1976);
FrozenSet<string> codes = ["SF", "CL", "sf"];                      // a collection expression
FrozenSet<string> codesIgnoringCase = [with(StringComparer.OrdinalIgnoreCase), "SF", "CL", "sf"];
Console.WriteLine($"leap 1968:   {leapYears.Contains(1968)}, 1970: {leapYears.Contains(1970)} ({leapYears.GetType().Name})");
Console.WriteLine($"codes:       {codes.Count}, ignoring case: {codesIgnoringCase.Count}");

FrozenDictionary<string, string> nothing = FrozenDictionary<string, string>.Empty;
Console.WriteLine($"Empty:       {nothing.Count} ({nothing.GetType().Name})");
