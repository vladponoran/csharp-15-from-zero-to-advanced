// Listing 17.22: A closed hierarchy and an exhaustive switch expression without a default arm
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Shape[] shapes = [new Circle(1), new Rectangle(2, 3), new Triangle(3, 4, 5)];
foreach (Shape shape in shapes)
{
    Console.WriteLine($"{Name(shape),-28} area {Area(shape),6:F2}");
}

Console.WriteLine($"Shape: abstract {typeof(Shape).IsAbstract}, sealed {typeof(Shape).IsSealed}");
Console.WriteLine($"Circle: abstract {typeof(Circle).IsAbstract}, sealed {typeof(Circle).IsSealed}");

// No default arm (_ =>) is needed: the compiler knows every class derived from Shape
static double Area(Shape shape) => shape switch
{
    Circle c => Math.PI * c.Radius * c.Radius,
    Rectangle r => r.Width * r.Height,
    Triangle t => Heron(t.A, t.B, t.C),
};

static string Name(Shape shape) => shape switch
{
    Circle c => $"circle r={c.Radius}",
    Rectangle r => $"rectangle {r.Width} x {r.Height}",
    Triangle t => $"triangle {t.A}, {t.B}, {t.C}",
};

static double Heron(double a, double b, double c)
{
    double s = (a + b + c) / 2;
    return Math.Sqrt(s * (s - a) * (s - b) * (s - c));     // Heron's formula
}

closed class Shape { }

class Circle(double radius) : Shape
{
    public double Radius { get; } = radius;
}

class Rectangle(double width, double height) : Shape
{
    public double Width { get; } = width;
    public double Height { get; } = height;
}

class Triangle(double a, double b, double c) : Shape
{
    public double A { get; } = a;
    public double B { get; } = b;
    public double C { get; } = c;
}
