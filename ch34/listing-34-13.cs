// Listing 34.13: positional patterns with Deconstruct: records, classes, extensions and ITuple
using System.Globalization;
using System.Runtime.CompilerServices;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// A positional record has a Deconstruct, so its values can be matched by position
Point[] points = [new(0, 0), new(0, 5), new(3, 0), new(2, 2), new(4, -1)];
foreach (Point p in points)
{
    string where = p switch
    {
        (0, 0) => "the origin",
        (0, var y) => $"on the Y axis, at {y}",
        (var x, 0) => $"on the X axis, at {x}",
        var (x, y) when x == y => "on the diagonal",
        (> 0, < 0) => "in the fourth quadrant",
        _ => "elsewhere",
    };
    Console.WriteLine($"{p,-20} {where}");
}

// With a type in front, the input can be of any compatible type; names must match Deconstruct's parameters
object shape = new Circle(new Point(1, 1), 2.5);
string text = shape switch
{
    Circle(Center: (0, 0), Radius: var r) => $"a circle of radius {r} at the origin",
    Circle((var cx, var cy), > 2) => $"a large circle at ({cx}, {cy})",
    Circle => "a small circle",
    _ => "not a circle",
};
Console.WriteLine(text);

// A class with a Deconstruct of its own, a type of .NET that has one, and a type that receives one as an extension
var span = new DateSpan(new DateOnly(2027, 1, 4), new DateOnly(2027, 1, 25));
Console.WriteLine(span is (var start, var end) && end > start ? $"{(end.DayNumber - start.DayNumber)} days" : "empty");
Console.WriteLine(new DateOnly(2027, 2, 28) is (2027, 2, var day) ? $"day {day} of February 2027" : "another month");
Console.WriteLine(new Version(11, 0, 1) is (>= 10, _) ? "version 10 or later" : "an older version");

// Deconstruct runs at most once per test, however many arms use positions
var probe = new Probe();
string result = probe switch { (1, _) => "a", (2, 1) => "b", (_, 2) => "c", _ => "d" };
Console.WriteLine($"{result}: Deconstruct called {probe.Calls} time(s)");

// An input of type object with no type in the pattern: the compiler uses ITuple, if the value implements it
object pair = (404, "Not Found");
object triple = Tuple.Create("Dune", 1965, 412);
Console.WriteLine($"{pair is (404, string message) && message.Length > 0}, {triple is (_, < 1970, _)}, {new Point(1, 2) is ITuple}");

record Point(int X, int Y);
record Circle(Point Center, double Radius);

sealed class DateSpan(DateOnly start, DateOnly end)
{
    public void Deconstruct(out DateOnly start, out DateOnly end) => (start, end) = (this.start, this.end);
    private readonly DateOnly start = start, end = end;
}

sealed class Probe
{
    public int Calls { get; private set; }
    public void Deconstruct(out int a, out int b)
    {
        Calls++;
        (a, b) = (2, 2);
    }
}

static class VersionExtensions
{
    public static void Deconstruct(this Version version, out int major, out int minor) =>
        (major, minor) = (version.Major, version.Minor);
}
