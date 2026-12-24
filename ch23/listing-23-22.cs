// Listing 23.22: instance members hide extension members with the same name
Shelf shelf = new Shelf();

Console.WriteLine($"shelf.Count:                  {shelf.Count}");      // the instance property
Console.WriteLine($"ShelfExtensions.get_Count:    {ShelfExtensions.get_Count(shelf)}");
Console.WriteLine($"shelf.Describe():             {shelf.Describe()}");  // the instance method
Console.WriteLine($"shelf.Describe(\"short\"):      {shelf.Describe("short")}"); // only the extension fits
Console.WriteLine($"shelf.Capacity:               {shelf.Capacity}");   // no instance member: extension

class Shelf
{
    public int Count => 3;
    public string Describe() => "instance Describe()";
}

static class ShelfExtensions
{
    extension(Shelf shelf)
    {
        public int Count => 99;                                  // hidden by Shelf.Count
        public string Describe() => "extension Describe()";      // hidden by Shelf.Describe()
        public string Describe(string style) => $"extension Describe({style})";
        public int Capacity => 10;
    }
}
