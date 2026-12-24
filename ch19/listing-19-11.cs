// Listing 19.11: fields and properties that readonly does not allow
Temperature t = default;
Console.WriteLine(t.Celsius);

readonly struct Temperature
{
    public double Celsius;                        // every field must be readonly
    public string Unit { get; set; }              // auto-properties: get or init only
}

struct Sensor
{
    public double Last;
    public readonly int Errors { get; set; }      // a readonly auto-property cannot have set
}
