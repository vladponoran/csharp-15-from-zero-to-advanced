namespace Measure;

public class Length : IMeasurement
{
    public Length(string label, double centimeters)
    {
        Label = label;
        Centimeters = centimeters;
    }

    public string Label { get; }
    public double Centimeters { get; }
}
