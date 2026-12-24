// Listing 23.8: calls that find no extension method, or two (build only)
using Library.Pricing;
using Library.Formatting;

int pages = 320;
Console.WriteLine(pages.Half());                 // CS1929: the receiver needs an int -> long conversion
Console.WriteLine("Dune".Quote());               // CS0121: two equally good extension methods
Console.WriteLine("Dune".Hidden());              // CS1061: its namespace is not imported
new Counter().AddInPlace();                      // CS1510: a ref receiver must be a variable
Console.WriteLine(2.5.Show());                   // CS1929: no user-defined conversion for the receiver
Meters height = 2.5;                             // the same conversion is fine for a variable

struct Counter { public int Value; }
static class CounterExtensions
{
    public static void AddInPlace(ref this Counter counter) => counter.Value++;
}

record Meters(double Value)
{
    public static implicit operator Meters(double value) => new(value);
}
static class MeterExtensions
{
    public static string Show(this Meters meters) => $"{meters.Value} m";
}

namespace Library.Pricing
{
    static class NumberExtensions
    {
        public static long Half(this long value) => value / 2;
        public static string Quote(this string text) => $"'{text}'";
    }
}
namespace Library.Formatting
{
    static class TextExtensions
    {
        public static string Quote(this string text) => $"\"{text}\"";
    }
}
namespace Library.Internal
{
    static class HiddenExtensions
    {
        public static string Hidden(this string text) => text;
    }
}
