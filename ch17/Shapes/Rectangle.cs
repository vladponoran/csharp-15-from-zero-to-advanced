namespace Shapes;

// Immutable, so a Square can be a Rectangle without breaking any promise (section 17.1)
public class Rectangle : Shape
{
    public Rectangle(double width, double height)
    {
        Width = RequirePositive(width, "width");
        Height = RequirePositive(height, "height");
    }

    public double Width { get; }
    public double Height { get; }

    public override string Name => "rectangle";
    public override double Area() => Width * Height;
    public override double Perimeter() => 2 * (Width + Height);

    protected override string Dimensions() => $"{Width} x {Height}";
}

public sealed class Square : Rectangle
{
    public Square(double side) : base(side, side) { }

    public double Side => Width;

    // Area and Perimeter are inherited from Rectangle and stay correct
    public override string Name => "square";

    protected override string Dimensions() => $"side {Side}";
}
