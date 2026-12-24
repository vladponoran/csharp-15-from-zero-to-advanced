// Listing 51.18: the sprinter and the marathon runner
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;

long begin = Stopwatch.GetTimestamp();
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Shape[] shapes = [.. Enumerable.Range(0, 1_000).Select(i => (Shape)(i % 50 == 0 ? new Circle(i) : new Square(i)))];
double checksum = 0;
int rounds = 0;
Console.WriteLine($"compiler at run time: {(RuntimeFeature.IsDynamicCodeCompiled ? "yes" : "no")}");
foreach (int until in (int[])[1, 10, 100, 1_000, 2_000, 3_000])                 // milliseconds since the beginning
{
    int before = rounds;
    long start = Stopwatch.GetTimestamp();
    do
    {
        checksum += shapes.Where(shape => shape.Size > 10).Sum(shape => shape.Area());
        rounds++;
    }
    while (Stopwatch.GetElapsedTime(begin).TotalMilliseconds < until);
    Console.WriteLine($"until {until,5} ms: {Stopwatch.GetElapsedTime(start).TotalMicroseconds / (rounds - before),7:0.0} us per round");
}
return checksum > 0 ? 0 : 1;

abstract class Shape(double size)
{
    public double Size { get; } = size;
    public abstract double Area();
}
class Circle(double size) : Shape(size) { public override double Area() => Size * Size * Math.PI; }
class Square(double size) : Shape(size) { public override double Area() => Size * Size; }
