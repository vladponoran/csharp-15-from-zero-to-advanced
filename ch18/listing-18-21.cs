// Listing 18.21: static abstract and static virtual members, used through a type parameter
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Show<Centimeter>(250);
Show<Inch>(12);
Show<Mile>(0.5);
Console.WriteLine(Total<Inch>([12, 24, 36]));

// A generic method: T stands for a type that the caller chooses, and must implement IUnit.
static void Show<T>(double value) where T : IUnit
{
    Console.WriteLine($"{value} {T.Symbol} = {T.ToMeters(value):0.####} m ({T.Name})");
}

static string Total<T>(double[] values) where T : IUnit
{
    double meters = 0;
    foreach (double value in values)
    {
        meters += T.ToMeters(value);
    }
    return $"{T.Name}: {values.Length} values, {meters:0.####} m in total";
}

interface IUnit
{
    static abstract string Symbol { get; }                  // every class must provide it
    static abstract double ToMeters(double value);
    static virtual string Name => "no name given";          // a default that a class may replace
}

class Centimeter : IUnit
{
    public static string Symbol => "cm";
    public static double ToMeters(double value) => value / 100;
    public static string Name => "centimeter";
}

class Inch : IUnit
{
    public static string Symbol => "in";
    public static double ToMeters(double value) => value * 0.0254;
    static string IUnit.Name => "inch";                     // an explicit static implementation
}

class Mile : IUnit
{
    public static string Symbol => "mi";
    public static double ToMeters(double value) => value * 1609.344;
}
