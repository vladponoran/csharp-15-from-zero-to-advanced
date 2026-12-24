// Listing 28.4: how foreach finds its enumerator, and how it converts the elements
using System.Collections;

// 1. A public instance GetEnumerator wins; anything else sends foreach to the interfaces.
foreach (string s in new Shelf()) Console.Write($"{s} ");
Console.WriteLine();
foreach (string s in new Hidden()) Console.Write($"{s} ");
Console.WriteLine();
foreach (string s in (IEnumerable<string>)new Shelf()) Console.Write($"{s} ");
Console.WriteLine();

// 2. A non-generic collection: var gives object, an explicit type gives a cast.
ArrayList legacy = ["Dune", "Emma"];
foreach (var item in legacy)
{
    Console.Write($"{item.GetType().Name} ");      // item is an object
}
foreach (string title in legacy)
{
    Console.Write($"{title.Length} ");             // each object is cast to string
}
Console.WriteLine();

// 3. An explicit type is an explicit conversion, which can fail or lose data.
object[] mixed = ["Dune", 1965];
try
{
    foreach (string title in mixed)
    {
        Console.Write($"{title} ");
    }
}
catch (InvalidCastException e)
{
    Console.WriteLine($"| {e.Message}");
}
int[] counts = [1, 300];
foreach (byte b in counts)                         // an explicit int -> byte conversion, unchecked
{
    Console.Write($"{b} ");
}
try
{
    checked
    {
        foreach (byte b in counts) Console.Write($"{b} ");
    }
}
catch (OverflowException e)
{
    Console.WriteLine($"| checked: {e.Message}");
}

class Shelf : IEnumerable<string>
{
    private readonly List<string> titles = ["Dune", "Emma"];

    public List<string>.Enumerator GetEnumerator()                 // the pattern: a struct, no boxing
    {
        Console.Write("[public] ");
        return titles.GetEnumerator();
    }

    IEnumerator<string> IEnumerable<string>.GetEnumerator()        // the interface: boxes the struct
    {
        Console.Write("[interface] ");
        return titles.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<string>)this).GetEnumerator();
}

class Hidden : IEnumerable<string>
{
    private readonly string[] titles = ["Walden"];
    private IEnumerator<string> GetEnumerator() => throw new InvalidOperationException("not used");

    IEnumerator<string> IEnumerable<string>.GetEnumerator()
    {
        Console.Write("[interface] ");
        return ((IEnumerable<string>)titles).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => titles.GetEnumerator();
}
