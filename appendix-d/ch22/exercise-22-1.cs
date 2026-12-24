// Exercise 22.1: shapes as a union with members of its own
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Shape[] shapes = [new Circle(1), new Rectangle(2, 3.5), new Triangle(3, 4, 5), new Circle(0.5)];
double totalArea = 0;
Shape largest = shapes[0];
foreach (Shape shape in shapes)
{
    Console.WriteLine($"{shape,-18} area {shape.Area,7:F3}  perimeter {shape.Perimeter,7:F3}");
    totalArea += shape.Area;
    if (shape.Area > largest.Area) largest = shape;
}
Console.WriteLine($"total area: {totalArea:F3}");
Console.WriteLine($"largest: {largest}");

try
{
    Shape bad = new Triangle(1, 2, 10);
}
catch (ArgumentException e)
{
    Console.WriteLine($"rejected: {e.Message}");
}

union Shape(Circle, Rectangle, Triangle)
{
    public double Area => this switch
    {
        Circle c => Math.PI * c.Radius * c.Radius,
        Rectangle r => r.Width * r.Height,
        Triangle t => t.Area,
        null => 0,
    };

    public double Perimeter => this switch
    {
        Circle c => 2 * Math.PI * c.Radius,
        Rectangle r => 2 * (r.Width + r.Height),
        Triangle t => t.A + t.B + t.C,
        null => 0,
    };

    public override string ToString() => this switch
    {
        Circle c => $"circle r={c.Radius}",
        Rectangle r => $"rectangle {r.Width}x{r.Height}",
        Triangle t => $"triangle {t.A}-{t.B}-{t.C}",
        null => "(no shape)",
    };
}

record class Circle(double Radius);
record class Rectangle(double Width, double Height);
record class Triangle
{
    public Triangle(double a, double b, double c)
    {
        if (a + b <= c || a + c <= b || b + c <= a)
            throw new ArgumentException($"sides {a}, {b}, {c} do not form a triangle");
        (A, B, C) = (a, b, c);
    }

    public double A { get; }
    public double B { get; }
    public double C { get; }

    // Heron's formula
    public double Area
    {
        get
        {
            double s = (A + B + C) / 2;
            return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
        }
    }
}
