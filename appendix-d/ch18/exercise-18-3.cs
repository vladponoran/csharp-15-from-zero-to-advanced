// Exercise 18.3: one sensor, two scales, implemented explicitly
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Thermometer thermometer = new Thermometer("balcony");
thermometer.Record(21.5);
thermometer.Record(-3.0);
thermometer.Record(4.0);

ICelsius celsius = thermometer;
IFahrenheit fahrenheit = thermometer;
Console.WriteLine($"{thermometer.Location}: {celsius.Temperature:F1} °C = {fahrenheit.Temperature:F1} °F");
Console.WriteLine($"lowest: {celsius.Lowest:F1} °C = {fahrenheit.Lowest:F1} °F");
Console.WriteLine(thermometer.Report());

((IResettable)thermometer).Reset();
Console.WriteLine($"after Reset: {celsius.Temperature:F1} °C, lowest {celsius.Lowest:F1} °C");

interface ICelsius
{
    double Temperature { get; }
    double Lowest { get; }
}

interface IFahrenheit
{
    double Temperature { get; }
    double Lowest { get; }
}

interface IResettable
{
    void Reset();
}

class Thermometer(string location) : ICelsius, IFahrenheit, IResettable
{
    private double current;
    private double lowest = double.NaN;                  // NaN: no readings yet

    public string Location { get; } = location;

    public void Record(double celsius)
    {
        current = celsius;
        lowest = double.IsNaN(lowest) ? celsius : Math.Min(lowest, celsius);
    }

    double ICelsius.Temperature => current;
    double ICelsius.Lowest => lowest;
    double IFahrenheit.Temperature => ToFahrenheit(current);
    double IFahrenheit.Lowest => ToFahrenheit(lowest);

    void IResettable.Reset()
    {
        current = 0;
        lowest = double.NaN;
    }

    public string Report()
    {
        ICelsius c = this;
        return $"report: now {c.Temperature:F1} °C, {((IFahrenheit)this).Temperature:F1} °F";
    }

    private static double ToFahrenheit(double celsius) => celsius * 9 / 5 + 32;
}
