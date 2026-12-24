// Exercise 19.1: temperatures as values
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Temperature[] readings =
[
    Temperature.FromCelsius(21.5),
    Temperature.FromFahrenheit(50),
    Temperature.FromCelsius(-3),
    Temperature.FromCelsius(30.25),
];

Temperature lowest = readings[0];
Temperature highest = readings[0];
double sum = 0;
foreach (Temperature t in readings)
{
    Console.WriteLine($"{t,-10} = {t.Fahrenheit,6:0.0} °F   below freezing: {t.IsBelowFreezing}");
    if (t.Kelvin < lowest.Kelvin)
    {
        lowest = t;
    }
    if (t.Kelvin > highest.Kelvin)
    {
        highest = t;
    }
    sum += t.Kelvin;
}
Temperature average = Temperature.FromKelvin(sum / readings.Length);
Console.WriteLine($"lowest {lowest}, highest {highest}, average {average}");

Temperature warmer = lowest.Add(5);
Console.WriteLine($"lowest + 5 degrees: {warmer} (lowest is still {lowest})");

Temperature nothing = default;
Console.WriteLine($"default: {nothing}");

try
{
    Temperature impossible = Temperature.FromCelsius(-300);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine(e.Message);
}

readonly struct Temperature
{
    public double Kelvin { get; }

    private Temperature(double kelvin)
    {
        if (kelvin < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(kelvin), $"{kelvin:0.##} K is below absolute zero.");
        }
        Kelvin = kelvin;
    }

    public static Temperature FromKelvin(double kelvin) => new Temperature(kelvin);

    public static Temperature FromCelsius(double celsius) => new Temperature(celsius + 273.15);

    public static Temperature FromFahrenheit(double fahrenheit) => FromCelsius((fahrenheit - 32) * 5 / 9);

    public double Celsius => Kelvin - 273.15;

    public double Fahrenheit => Celsius * 9 / 5 + 32;

    public bool IsBelowFreezing => Celsius < 0;

    public Temperature Add(double degrees) => new Temperature(Kelvin + degrees);

    public override string ToString() => $"{Celsius:0.0} °C";
}
