// Listing 14.1: from GetXxx and SetXxx methods to a property
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

OldThermometer old = new OldThermometer();
old.SetCelsius(21.5);
Console.WriteLine($"methods:  {old.GetCelsius()} °C");

Thermometer t = new Thermometer();
t.Celsius = 21.5;                                   // runs the set accessor with value = 21.5
Console.WriteLine($"property: {t.Celsius} °C");     // runs the get accessor
t.Celsius += 2;                                     // get, then set
Console.WriteLine($"after +=: {t.Celsius} °C");
t.Celsius++;                                        // get, then set again
try
{
    t.Celsius = -300;
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"refused: parameter '{e.ParamName}', still {t.Celsius} °C");
}

class OldThermometer
{
    private double celsius;

    public double GetCelsius() => celsius;

    public void SetCelsius(double value)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, -273.15);
        celsius = value;
    }
}

class Thermometer
{
    private double celsius;                         // the backing field

    public double Celsius                           // the property
    {
        get
        {
            Console.WriteLine($"  get -> {celsius}");
            return celsius;
        }
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, -273.15);
            Console.WriteLine($"  set <- {value}");
            celsius = value;
        }
    }
}
