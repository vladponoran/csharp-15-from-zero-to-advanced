// Exercise 20.3: shapes as a closed hierarchy of positional records
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Shape[] shapes = [new Circle(1), new Rectangle(3, 4), new Triangle(3, 4, 5), new Circle(2.5)];
foreach (Shape shape in shapes)
{
    Console.WriteLine($"{shape,-45} area {Area(shape),7:0.00}  perimeter {Perimeter(shape),6:0.00}");
}

Console.WriteLine($"Rectangle(3, 4) == Rectangle(3, 4): {new Rectangle(3, 4) == new Rectangle(3, 4)}");
Shape some = shapes[1];
Shape copy = some with { };
Console.WriteLine($"copy through Shape: {copy.GetType().Name}, equal: {copy == some}");

string[] attempts = ["Circle(-1)", "Triangle(1, 2, 10)", "with C = 8"];
foreach (string attempt in attempts)
{
    try
    {
        Shape made = attempt switch
        {
            "Circle(-1)" => new Circle(-1),
            "Triangle(1, 2, 10)" => new Triangle(1, 2, 10),
            _ => new Triangle(3, 4, 5) with { C = 8 },
        };
        Console.WriteLine(made);
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"{attempt}: {e.Message}");
    }
}

static double Area(Shape shape) => shape switch
{
    Circle c => Math.PI * c.Radius * c.Radius,
    Rectangle r => r.Width * r.Height,
    Triangle t => t.Area(),
};

static double Perimeter(Shape shape) => shape switch
{
    Circle c => 2 * Math.PI * c.Radius,
    Rectangle r => 2 * (r.Width + r.Height),
    Triangle t => t.A + t.B + t.C,
};

closed record Shape
{
    protected static double Positive(double value, string name)
    {
        return value > 0 ? value : throw new ArgumentOutOfRangeException(name, $"{name} must be positive, not {value}.");
    }
}

sealed record Circle(double Radius) : Shape
{
    public double Radius { get; init => field = Positive(value, nameof(Radius)); } = Positive(Radius, nameof(Radius));
}

sealed record Rectangle(double Width, double Height) : Shape
{
    public double Width { get; init => field = Positive(value, nameof(Width)); } = Positive(Width, nameof(Width));
    public double Height { get; init => field = Positive(value, nameof(Height)); } = Positive(Height, nameof(Height));
}

sealed record Triangle(double A, double B, double C) : Shape
{
    public double A { get; init => field = Positive(value, nameof(A)); } = Positive(A, nameof(A));
    public double B { get; init => field = Positive(value, nameof(B)); } = Positive(B, nameof(B));
    public double C { get; init => field = Checked(A, B, value); } = Checked(A, B, C);   // A, B: properties / parameters

    public double Area()
    {
        double s = (A + B + C) / 2;
        return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
    }

    private static double Checked(double a, double b, double c)
    {
        Positive(c, nameof(C));
        if (a + b <= c || a + c <= b || b + c <= a)
        {
            throw new ArgumentException($"{a}, {b} and {c} do not form a triangle.");
        }
        return c;
    }
}
