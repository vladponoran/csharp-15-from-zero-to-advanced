namespace Shapes;

public sealed class Circle : Shape
{
    public Circle(double radius) => Radius = RequirePositive(radius, "radius");

    public double Radius { get; }

    public override string Name => "circle";
    public override double Area() => Math.PI * Radius * Radius;
    public override double Perimeter() => 2 * Math.PI * Radius;

    protected override string Dimensions() => $"r = {Radius}";
}
