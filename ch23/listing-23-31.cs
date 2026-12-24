// Listing 23.31: extension indexers that the compiler refuses (build only)
Console.WriteLine(new Shelf());

class Shelf { }

static class Refused
{
    extension(Shelf)
    {
        public string this[long position] => "";            // CS9303: no receiver name
    }
    extension(Shelf shelf)
    {
        public static string this[short position] => "";    // CS0106: indexers cannot be static
        public string this[byte position] { get => ""; init { } }   // CS9304: no init accessor
        public virtual string this[char key] => "";         // CS0106: no virtual
    }
}
