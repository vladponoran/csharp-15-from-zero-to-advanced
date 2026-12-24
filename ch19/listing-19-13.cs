// Listing 19.13: readonly members in a mutable struct
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Thermostat t = new Thermostat(20);
t.Raise(2.5);
Console.WriteLine(t.Describe());
Console.WriteLine($"after Describe: {t.Changes} changes");
Console.WriteLine(t.Audit());
Console.WriteLine($"after Audit:    {t.Changes} changes");

struct Thermostat(double target)
{
    public double Target { get; private set; } = target;   // the getter is readonly automatically
    public int Changes { get; private set; }

    public void Raise(double degrees)
    {
        Target += degrees;
        Changes++;
    }

    public void Touch() => Changes++;                        // not readonly

    public readonly string Describe() => $"target {Target} degrees";

    public readonly string Audit()
    {
        Touch();                                             // warning CS8656: runs on a copy
        return $"audited, {Changes} changes";
    }
}
