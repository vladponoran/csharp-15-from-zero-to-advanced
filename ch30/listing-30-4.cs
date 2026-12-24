// Listing 30.4: the standard event pattern, with EventHandler<TEventArgs> and a class of event data
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var kitchen = new Sensor("kitchen");
var cellar = new Sensor("cellar");
kitchen.TemperatureChanged += Report;              // one handler for two publishers
cellar.TemperatureChanged += Report;
kitchen.TemperatureChanged += (sender, e) =>
{
    if (e.Current > 30)
    {
        Console.WriteLine($"  alarm: {((Sensor)sender!).Name} is too hot");
    }
};

kitchen.Measure(21.5);
cellar.Measure(12.0);
kitchen.Measure(21.5);                             // no change: no event
kitchen.Measure(31.0);

static void Report(object? sender, TemperatureChangedEventArgs e)
{
    var sensor = (Sensor)sender!;                  // the publisher that raised the event
    Console.WriteLine($"{sensor.Name}: {e.Previous?.ToString("0.0") ?? "none"} -> {e.Current:0.0}");
}

public sealed class TemperatureChangedEventArgs(double? previous, double current) : EventArgs
{
    public double? Previous { get; } = previous;
    public double Current { get; } = current;
}

public class Sensor(string name)
{
    private double? last;

    public string Name { get; } = name;

    public event EventHandler<TemperatureChangedEventArgs>? TemperatureChanged;

    public void Measure(double value)
    {
        if (value == last)
        {
            return;
        }
        var e = new TemperatureChangedEventArgs(last, value);
        last = value;
        OnTemperatureChanged(e);
    }

    // The one place that raises the event; derived classes may override it.
    protected virtual void OnTemperatureChanged(TemperatureChangedEventArgs e) =>
        TemperatureChanged?.Invoke(this, e);
}
