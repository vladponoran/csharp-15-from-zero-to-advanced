// Listing 27.1: collection expression arguments for classes with constructors
string[] older = ["Emma", "Walden"];

List<string> sized = [with(capacity: 10), "Dune"];              // List<T>(int capacity)
List<string> seeded = [with(older), "Dune"];                    // List<T>(IEnumerable<T> collection)
List<string> plain = [with(), "Dune"];                          // List<T>(): the same as no with(...)
Console.WriteLine($"sized:   Count {sized.Count}, Capacity {sized.Capacity}");
Console.WriteLine($"seeded:  {string.Join(", ", seeded)} (Capacity {seeded.Capacity})");
Console.WriteLine($"plain:   Count {plain.Count}, Capacity {plain.Capacity}");

HashSet<string> tags = [with(StringComparer.OrdinalIgnoreCase), "SF", "sf", "Classic"];
Console.WriteLine($"tags:    {tags.Count} elements: {string.Join(", ", tags)}");

Dictionary<string, int> stock = [with(capacity: 100, comparer: StringComparer.OrdinalIgnoreCase)];
stock["Dune"] = 3;
stock["DUNE"] += 1;                                             // the same key, ignoring case
Console.WriteLine($"stock:   {stock.Count} key, Dune = {stock["dune"]}, Capacity {stock.Capacity}");

SortedSet<string> sorted = [with(StringComparer.Ordinal), "emma", "Walden", "Dune", "dune"];
Console.WriteLine($"sorted:  {string.Join(", ", sorted)}");

SortedDictionary<string, int> years = [with(StringComparer.OrdinalIgnoreCase)];
years["walden"] = 1854;
years["Emma"] = 1815;
foreach (var (title, year) in years)
{
    Console.Write($"{title} {year}; ");
}
Console.WriteLine();
