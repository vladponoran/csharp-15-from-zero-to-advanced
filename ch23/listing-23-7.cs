// Listing 23.7: the conversions that a receiver accepts
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int pages = 320;
Console.WriteLine(pages.IsAbove(300));              // int -> IComparable: boxing
Console.WriteLine(3.5.IsAbove(4.0));                // double -> IComparable: boxing
Console.WriteLine("Emma".IsAbove("Dune"));          // string -> IComparable: reference conversion

int[] numbers = [1, 2, 3];
string[,] grid = new string[2, 3];
Console.WriteLine(numbers.Shape());                 // int[] -> Array: reference conversion
Console.WriteLine(grid.Shape());                    // string[,] -> Array: reference conversion

Console.WriteLine(pages.Describe());                // int -> object: boxing
Console.WriteLine(new DateOnly(2027, 1, 6).Describe());
Console.WriteLine(((long)pages).Half());            // a cast makes the numeric conversion visible

Meters height = 2.5;                                // user-defined conversion, outside the receiver
Console.WriteLine(height.Show());

record Meters(double Value)
{
    public static implicit operator Meters(double value) => new(value);
}

static class ReceiverExtensions
{
    public static bool IsAbove(this IComparable value, object other) => value.CompareTo(other) > 0;
    public static string Shape(this Array values) => $"rank {values.Rank}, {values.Length} elements";
    public static string Describe(this object value) => $"{value.GetType().Name}: {value}";
    public static long Half(this long number) => number / 2;
    public static string Show(this Meters meters) => $"{meters.Value} m";
}
