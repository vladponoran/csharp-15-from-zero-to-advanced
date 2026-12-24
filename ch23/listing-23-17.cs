// Listing 23.17: what an extension block compiles to
using System.Reflection;

string title = "the dispossessed";

// The members, called as extension members
Console.WriteLine($"{title.WordCount} words, shouted: {title.Shout()}");

// The same code, called through the static methods that the compiler generated
Console.WriteLine($"{TextExtensions.get_WordCount(title)} words, shouted: {TextExtensions.Shout(title)}");

Console.WriteLine("public static methods of TextExtensions:");
foreach (MethodInfo method in typeof(TextExtensions).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
{
    Console.WriteLine($"  {method}");
}
Console.WriteLine($"nested types: {typeof(TextExtensions).GetNestedTypes().Length}");

static class TextExtensions
{
    // A classic extension method...
    public static string Shout(this string text) => text.ToUpperInvariant() + "!";

    // ...and members of an extension block, in the same class
    extension(string text)
    {
        public int WordCount => text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        public string Whisper() => text.ToLowerInvariant() + "...";
    }

    extension(string)
    {
        public static string Separator => " | ";
    }
}
