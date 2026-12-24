namespace Shapes;

public sealed class Triangle : Shape
{
    public Triangle(double a, double b, double c)
    {
        A = RequirePositive(a, "first side");
        B = RequirePositive(b, "second side");
        C = RequirePositive(c, "third side");

        // The triangle inequality: each side must be shorter than the other two together
        if (A >= B + C || B >= A + C || C >= A + B)
        {
            throw new ShapeException($"The sides {A}, {B} and {C} do not form a triangle.");
        }
    }

    public double A { get; }
    public double B { get; }
    public double C { get; }

    public override string Name => "triangle";
    public override double Perimeter() => A + B + C;

    // Heron's formula
    public override double Area()
    {
        double s = Perimeter() / 2;
        return Math.Sqrt(s * (s - A) * (s - B) * (s - C));
    }

    protected override string Dimensions() => $"{A}, {B}, {C}";
}
