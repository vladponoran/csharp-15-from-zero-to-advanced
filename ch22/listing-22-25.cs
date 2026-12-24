// Listing 22.25: a union written by hand
using System.Globalization;
using System.Runtime.CompilerServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Shape[] shapes = [new Circle(1.5), new Rectangle(2, 3), Shape.UnitSquare];
foreach (Shape shape in shapes)
{
    double area = shape switch                      // exhaustive, as for a declared union
    {
        Circle c => Math.PI * c.Radius * c.Radius,
        Rectangle r => r.Width * r.Height,
    };
    Console.WriteLine($"{shape.Value,-38} area {area:F2}");
}

Shape nothing = default;
Console.WriteLine($"default: Value is null: {nothing.Value is null}, is null: {nothing is null}");

[Union]                                             // this attribute makes Shape a union
public readonly struct Shape : IUnion               // IUnion is optional, but useful
{
    private readonly object? value;                 // a field: allowed in a hand-written union

    public Shape(Circle value) => this.value = value;     // one public constructor per case type
    public Shape(Rectangle value) => this.value = value;

    public object? Value => value;                  // the contents, or null

    public static Shape UnitSquare { get; } = new Rectangle(1, 1);
}

public record class Circle(double Radius);
public record class Rectangle(double Width, double Height);
