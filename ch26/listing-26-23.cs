// Listing 26.23: SortedDictionary and SortedList
var byYear = new SortedDictionary<int, string>();
byYear[1965] = "Dune";
byYear[1815] = "Emma";
byYear[1922] = "Ulysses";
byYear[1854] = "Walden";
Console.WriteLine($"SortedDictionary:   {string.Join(", ", byYear)}");

var newestFirst = new SortedDictionary<int, string>(byYear, new Descending());
Console.WriteLine($"with a comparer:    {string.Join(", ", newestFirst)}");

var titles = new SortedDictionary<string, int>(StringComparer.OrdinalIgnoreCase)
{
    ["emma"] = 1815, ["Dune"] = 1965, ["walden"] = 1854, ["Beloved"] = 1987,
};
Console.WriteLine($"ignoring case:      {string.Join(", ", titles.Keys)}");

var list = new SortedList<int, string>(byYear);       // two sorted arrays: keys and values
list.Add(1987, "Beloved");
Console.WriteLine($"SortedList:         {string.Join(", ", list)}");
Console.WriteLine($"by position:        Keys[0] {list.Keys[0]}, Values[^1] {list.Values[^1]}, GetKeyAtIndex(2) {list.GetKeyAtIndex(2)}");
Console.WriteLine($"IndexOfKey(1922):   {list.IndexOfKey(1922)}, IndexOfKey(1900): {list.IndexOfKey(1900)}");
list.RemoveAt(0);
Console.WriteLine($"after RemoveAt(0):  {string.Join(", ", list.Keys)}");

try
{
    byYear.Add(1965, "Dune Messiah");
}
catch (ArgumentException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

sealed class Descending : IComparer<int>
{
    public int Compare(int x, int y) => y.CompareTo(x);
}
