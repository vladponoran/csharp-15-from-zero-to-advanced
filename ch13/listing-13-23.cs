// Listing 13.23: errors in the declarations of a class
Console.WriteLine("never runs");

public class Catalog
{
    private int count;
    private string count = "";                      // CS0102: two members with one name

    public void Add(int id) { }
    public void Add(int code) { }                   // CS0111: same parameter types

    public void Catalog() { }                       // CS0542: a member named like its class

    public Entry Find(int id) => new Entry();       // CS0050: return type less accessible
    public void Store(Entry entry) { }              // CS0051: parameter type less accessible
}

internal class Entry
{
}

private class Hidden                                // CS1527: top level cannot be private
{
}

partial class Report { }
class Report { }                                    // CS0260: missing partial
