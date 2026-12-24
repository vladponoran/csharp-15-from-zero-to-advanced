// Exercise 14.1: one temperature, three scales
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Temperature t = new Temperature();
Console.WriteLine($"{"Celsius",8} {"Fahrenheit",11} {"Kelvin",8}");
double[] values = [-40, 0, 21.5, 100];
foreach (double c in values)
{
    t.Celsius = c;
    Print(t);
}

t.Fahrenheit = 451;
Print(t);
t.Kelvin = 0;
Print(t);

try
{
    t.Kelvin = -1;
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"refused: {e.ActualValue} K is below absolute zero");
}

static void Print(Temperature t) =>
    Console.WriteLine($"{t.Celsius,8:F2} {t.Fahrenheit,11:F2} {t.Kelvin,8:F2}");

class Temperature
{
    public double Celsius
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, -273.15);
            field = value;
        }
    }

    public double Fahrenheit
    {
        get => Celsius * 9 / 5 + 32;
        set => Celsius = (value - 32) * 5 / 9;
    }

    public double Kelvin
    {
        get => Celsius + 273.15;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            Celsius = value - 273.15;
        }
    }
}
