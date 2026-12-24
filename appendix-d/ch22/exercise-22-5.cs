// Exercise 22.5: temperatures in three scales, compared by their value
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Temperature[] readings =
[
    new Fahrenheit(98.6), new Celsius(21), new Kelvin(273.15), new Celsius(-40), new Fahrenheit(-40),
];
foreach (Temperature t in readings)
{
    Console.WriteLine($"{t,-10} = {t.ToCelsius(),8:F2} °C");
}

Array.Sort(readings);
Console.Write("sorted:");
foreach (Temperature t in readings) Console.Write($" {t}");
Console.WriteLine();

Temperature a = new Celsius(-40), b = new Fahrenheit(-40);
Console.WriteLine($"-40 C and -40 F: Equals {a.Equals(b)}, SameAs {a.SameAs(b)}");
Console.WriteLine($"a < b: {a < b}, a >= b: {a >= b}");
Console.WriteLine($"body > room: {new Fahrenheit(98.6) > (Temperature)new Celsius(21)}");

readonly record struct Celsius(double Degrees);
readonly record struct Fahrenheit(double Degrees);
readonly record struct Kelvin(double Degrees);

union Temperature(Celsius, Fahrenheit, Kelvin) : IComparable<Temperature>
{
    public double ToCelsius() => this switch
    {
        Celsius c => c.Degrees,
        Fahrenheit f => (f.Degrees - 32) * 5 / 9,
        Kelvin k => k.Degrees - 273.15,
        null => double.NaN,
    };

    // Equals, inherited from ValueType, compares the Value: Celsius(-40) is not Fahrenheit(-40)
    public bool SameAs(Temperature other) => Math.Abs(ToCelsius() - other.ToCelsius()) < 1e-9;

    public int CompareTo(Temperature other) => ToCelsius().CompareTo(other.ToCelsius());

    public static bool operator <(Temperature a, Temperature b) => a.CompareTo(b) < 0;
    public static bool operator >(Temperature a, Temperature b) => a.CompareTo(b) > 0;
    public static bool operator <=(Temperature a, Temperature b) => a.CompareTo(b) <= 0;
    public static bool operator >=(Temperature a, Temperature b) => a.CompareTo(b) >= 0;

    public override string ToString() => this switch
    {
        Celsius c => $"{c.Degrees} C",
        Fahrenheit f => $"{f.Degrees} F",
        Kelvin k => $"{k.Degrees} K",
        null => "(none)",
    };
}
