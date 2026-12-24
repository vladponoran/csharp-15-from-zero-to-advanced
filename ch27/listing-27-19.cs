// Listing 27.19: Collection<T> routes every change through four virtual methods
using System.Collections.ObjectModel;

var titles = new TitleList();
titles.Add("  Dune ");                                  // Add -> InsertItem
titles.Insert(0, "Emma");                               // Insert -> InsertItem
titles[1] = "Dune Messiah";                             // the indexer -> SetItem
titles.Remove("Emma");                                  // Remove -> RemoveItem
try
{
    titles.Add("   ");
}
catch (ArgumentException e)
{
    Console.WriteLine($"refused: {e.Message}");
}
IList<string> seen = titles;                            // through the interface: the same checks
seen.Add("Walden");
Console.WriteLine($"titles:  {string.Join(", ", titles)}");
titles.Clear();                                         // Clear -> ClearItems
Console.WriteLine($"count:   {titles.Count}");

List<string> inner = ["Persuasion"];
var wrapper = new Collection<string>(inner);           // wraps the list: no copy
inner.Add("Emma");
Console.WriteLine($"wrapper: {string.Join(", ", wrapper)}");

class TitleList : Collection<string>
{
    protected override void InsertItem(int index, string item)
    {
        string clean = Clean(item);
        Console.WriteLine($"  insert '{clean}' at {index}");
        base.InsertItem(index, clean);
    }

    protected override void SetItem(int index, string item)
    {
        string clean = Clean(item);
        Console.WriteLine($"  set [{index}] from '{this[index]}' to '{clean}'");
        base.SetItem(index, clean);
    }

    protected override void RemoveItem(int index)
    {
        Console.WriteLine($"  remove '{this[index]}' at {index}");
        base.RemoveItem(index);
    }

    protected override void ClearItems()
    {
        Console.WriteLine($"  clear {Count} items");
        base.ClearItems();
    }

    private static string Clean(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        return title.Trim();
    }
}
