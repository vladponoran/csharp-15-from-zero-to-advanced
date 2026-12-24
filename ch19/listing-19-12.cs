// Listing 19.12: what readonly forbids inside the members
Temperature t = new Temperature(20);
t.Warm(5);
Console.WriteLine(t.Celsius);

readonly struct Temperature(double celsius)
{
    public readonly double Celsius = celsius;
    public string Unit { get; init; } = "C";

    public void Warm(double degrees)
    {
        Celsius += degrees;                       // a readonly field after construction
        Unit = "K";                               // an init accessor after construction
    }
}

readonly struct Gauge(double level)
{
    public double Level => level;
    public void Reset() => level = 0;             // a captured parameter of a readonly struct
}

struct Sensor
{
    public double Last;
    public int Readings;

    public readonly double Read()
    {
        Readings++;                               // a readonly member cannot change fields
        return Last;
    }

    public readonly double Value
    {
        get => Last;
        set => Last = value;                      // readonly applies to both accessors
    }
}
