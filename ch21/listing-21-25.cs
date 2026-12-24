// Listing 21.25: implicit and explicit conversions of your own
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Percent discount = (Percent)15.0;          // explicit: the value is checked
double asNumber = discount;                // implicit: always safe
Console.WriteLine($"discount = {discount}, as a double: {asNumber}");
Console.WriteLine($"price after discount: {40.0 * (1 - discount / 100.0):0.00}");
Console.WriteLine($"Math.Max(discount, 20): {Math.Max(discount, 20)}");

try
{
    Percent wrong = (Percent)140.0;
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"(Percent)140.0: {e.Message}");
}

Celsius room = new Celsius(21.5);
Fahrenheit f = (Fahrenheit)room;
Celsius back = (Celsius)f;
Console.WriteLine($"{room} = {f} = {back}");

readonly struct Percent
{
    private Percent(double value) => Value = value;

    public double Value { get; }

    public static explicit operator Percent(double value)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, 0.0);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 100.0);
        return new Percent(value);
    }

    public static implicit operator double(Percent p) => p.Value;

    public override string ToString() => $"{Value}%";
}

readonly struct Celsius(double degrees)
{
    public double Degrees { get; } = degrees;
    public static explicit operator Celsius(Fahrenheit f) => new Celsius((f.Degrees - 32) * 5 / 9);
    public override string ToString() => $"{Degrees:0.0} °C";
}

readonly struct Fahrenheit(double degrees)
{
    public double Degrees { get; } = degrees;
    public static explicit operator Fahrenheit(Celsius c) => new Fahrenheit(c.Degrees * 9 / 5 + 32);
    public override string ToString() => $"{Degrees:0.0} °F";
}
