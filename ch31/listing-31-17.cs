// Listing 31.17: operators that run the query at once: ToList, ToArray, ToHashSet, ToDictionary, Count
string[] titles = ["Dune", "Emma", "Hyperion", "Emma", "Kim"];
IEnumerable<string> query = titles.Where(t => t.Length <= 4);

List<string> list = query.ToList();                 // a new list, which the caller may change
string[] array = query.ToArray();                   // a new array of exactly the right size
HashSet<string> set = query.ToHashSet();            // duplicates disappear
int count = query.Count();                          // a single number: the query runs to count
Console.WriteLine($"list: {string.Join(",", list)} | array: {array.Length} items | set: {string.Join(",", set)} | count: {count}");

// ToDictionary needs a key for every item; the keys must be unique
Dictionary<string, int> lengths = set.ToDictionary(t => t, t => t.Length);
Console.WriteLine($"dictionary: {string.Join(", ", lengths)}");
try
{
    Dictionary<string, int> broken = titles.ToDictionary(t => t, t => t.Length);
}
catch (ArgumentException e)
{
    Console.WriteLine($"ToDictionary with a repeated key: {e.Message}");
}

// Count() with a condition counts the items that satisfy it
Console.WriteLine($"titles with an 'm': {titles.Count(t => t.Contains('m'))}");

// A query over a list cannot run while the list changes...
List<string> shelf = ["Dune", "Emma", "Kim"];
try
{
    foreach (string t in shelf.Where(t => t.Length == 4))
    {
        shelf.Remove(t);
    }
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"removing during the query: {e.Message}");
}
// ...but a materialized copy can: ToList reads everything before the first Remove
shelf = ["Dune", "Emma", "Kim"];
foreach (string t in shelf.Where(t => t.Length == 4).ToList())
{
    shelf.Remove(t);
}
Console.WriteLine($"after removing from a copy: {string.Join(",", shelf)}");
