namespace Measure;

public interface IMeasurement
{
    // Instance members without bodies: allowed on every runtime, since C# 1.
    string Label { get; }
    double Centimeters { get; }

    // Non-virtual static members: on runtimes without default interface methods, allowed since C# 15.
    const double CentimetersPerInch = 2.54;

    static int Conversions { get; private set; }

    static double ToMeters(double centimeters)
    {
        Conversions++;
        return centimeters / 100;
    }

    static double FromInches(double inches) => inches * CentimetersPerInch;

    static string Format(IMeasurement measurement) =>
        $"{measurement.Label}: {ToMeters(measurement.Centimeters):0.###} m";
}
