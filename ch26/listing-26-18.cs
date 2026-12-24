// Listing 26.18: structs as keys, with and without their own hash code
using System.Diagnostics;

var a = new PlainPoint(1.0, 2.0);
var b = new PlainPoint(1.0, 3.0);
Console.WriteLine($"plain struct:  {a.GetHashCode() == b.GetHashCode()} (same hash code, different points)");
Console.WriteLine($"record struct: {new RecordPoint(1.0, 2.0).GetHashCode() == new RecordPoint(1.0, 3.0).GetHashCode()}");

const int N = 5_000;
var stopwatch = Stopwatch.StartNew();
var plainSet = new HashSet<PlainPoint>();
for (int i = 0; i < N; i++)
{
    plainSet.Add(new PlainPoint(1.0, i));               // a vertical line: X is always 1.0
}
Console.WriteLine($"plain struct:  {N} points in {stopwatch.Elapsed.TotalMilliseconds,7:F1} ms");

stopwatch.Restart();
var recordSet = new HashSet<RecordPoint>();
for (int i = 0; i < N; i++)
{
    recordSet.Add(new RecordPoint(1.0, i));
}
Console.WriteLine($"record struct: {N} points in {stopwatch.Elapsed.TotalMilliseconds,7:F1} ms");

readonly struct PlainPoint(double x, double y)       // ValueType.Equals and GetHashCode
{
    public double X { get; } = x;
    public double Y { get; } = y;
}

readonly record struct RecordPoint(double X, double Y);
