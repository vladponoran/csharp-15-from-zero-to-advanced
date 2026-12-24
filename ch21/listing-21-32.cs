// Listing 21.32: indexer declarations that the compiler refuses
Console.WriteLine("never runs");

class Shelf
{
    public static string this[int i] => "";        // static
    public string this[] => "";                     // no parameters
    public string this[ref int i] => "";            // ref parameter
    public void this[int row, int column] { }       // void, and no accessors
}

class Catalog
{
    public int Item;                                // the name the indexer uses
    public string this[string isbn] => isbn;
}
