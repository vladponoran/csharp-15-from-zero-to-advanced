using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Measure;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

IMeasurement[] measurements =
[
    new Length("desk", 160),
    new Length("door", IMeasurement.FromInches(80)),
    new Length("pencil", 17.5),
];

foreach (IMeasurement measurement in measurements)
{
    Console.WriteLine(IMeasurement.Format(measurement));
}
Console.WriteLine($"conversions: {IMeasurement.Conversions}");

bool supported = RuntimeFeature.IsSupported(RuntimeFeature.DefaultImplementationsOfInterfaces);
Console.WriteLine($"running on {RuntimeInformation.FrameworkDescription}, default interface methods supported: {supported}");
