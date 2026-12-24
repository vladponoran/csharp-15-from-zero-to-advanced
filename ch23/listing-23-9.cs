// Listing 23.9: which extension method a call finds
using Library.Shared;                            // imported for the whole file

Console.WriteLine($"top level:           {"dune".Format()}, {"dune".Stamp()}");
Library.Desk.Counter.Show();

namespace Library
{
    static class LibraryText
    {
        public static string Stamp(this string text) => $"[Library] {text}";
    }
}

namespace Library.Shared
{
    static class SharedText
    {
        public static string Format(this string text) => $"shared: {text.ToUpperInvariant()}";
        public static string Stamp(this string text) => $"[Shared] {text}";
    }
}

namespace Library.Desk
{
    static class DeskText
    {
        public static string Format(this string text) => $"desk: {text}";
    }

    static class Counter
    {
        public static void Show() =>
            Console.WriteLine($"inside Library.Desk: {"dune".Format()}, {"dune".Stamp()}");
    }
}
