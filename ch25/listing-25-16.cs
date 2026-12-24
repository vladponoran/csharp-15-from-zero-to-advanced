// Listing 25.16: a self-referencing constraint (the curiously recurring pattern)
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Meters[] shelves = [new(1.2), new(0.8), new(2.5)];
Feet[] boards = [new(3), new(4.5)];

Console.WriteLine(Lengths.Total(shelves));
Console.WriteLine(Lengths.Total(boards));
Console.WriteLine(Lengths.One(new Meters(4.5)));       // the default body, reached through T
// Console.WriteLine(Meters.Describe(new Meters(4.5))); // error CS0117: Meters does not inherit Describe
// Console.WriteLine(new Meters(1) + new Feet(3));       // error CS0019: Meters and Feet do not mix

static class Lengths
{
    public static string Total<T>(T[] items) where T : ILength<T>
    {
        T total = T.Zero;                               // a static abstract property, reached through T
        foreach (T item in items)
        {
            total = total + item;                       // a static abstract operator
        }
        return $"{items.Length} x {typeof(T).Name}: {T.Describe(total)}";
    }

    public static string One<T>(T item) where T : ILength<T> => T.Describe(item);
}

interface ILength<TSelf> where TSelf : ILength<TSelf>
{
    double Value { get; }
    static abstract string Symbol { get; }
    static abstract TSelf Zero { get; }
    static abstract TSelf operator +(TSelf left, TSelf right);

    static virtual string Describe(TSelf length) => $"{length.Value} {TSelf.Symbol}";   // TSelf.Symbol is allowed
}

readonly record struct Meters(double Value) : ILength<Meters>
{
    public static string Symbol => "m";
    public static Meters Zero => new(0);
    public static Meters operator +(Meters left, Meters right) => new(left.Value + right.Value);
}

readonly record struct Feet(double Value) : ILength<Feet>
{
    public static string Symbol => "ft";
    public static Feet Zero => new(0);
    public static Feet operator +(Feet left, Feet right) => new(left.Value + right.Value);
    static string ILength<Feet>.Describe(Feet length) => $"{length.Value} ft ({length.Value * 0.3048:0.###} m)";
}
