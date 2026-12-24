// Listing 23.10: using static and extension members
using static Tools.TextExtensions;

Console.WriteLine("dune".Shout());                  // the extension method, found through using static
Console.WriteLine(Tools.TextExtensions.Shout("emma"));  // the static form needs the class name
Console.WriteLine(Banner("Catalog"));               // an ordinary static method: a simple name is enough
Console.WriteLine(string.Rule(7));                  // a static extension member, called on the type
Console.WriteLine(Rule(7));                         // its implementation method, by simple name

namespace Tools
{
    static class TextExtensions
    {
        public static string Shout(this string text) => text.ToUpperInvariant() + "!";
        public static string Banner(string title) => $"== {title} ==";

        extension(string)
        {
            public static string Rule(int width) => new string('-', width);
        }
    }
}
