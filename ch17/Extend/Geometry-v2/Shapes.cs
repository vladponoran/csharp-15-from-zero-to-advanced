namespace Geometry;

// Version 2 of the library: a new direct derived class of Shape
public closed class Shape
{
    public abstract string Name { get; }
}

public sealed class Circle : Shape
{
    public override string Name => "circle";
}

public class Polygon : Shape                  // not sealed: other assemblies may derive from it
{
    public Polygon(int corners) => Corners = corners;

    public int Corners { get; }

    public override string Name => $"polygon with {Detail()}";

    // Overridable in derived classes; visible to the whole Geometry assembly
    protected internal virtual string Detail() => $"{Corners} corners";
}

public sealed class Ellipse(double width, double height) : Shape
{
    public override string Name => $"ellipse {width} x {height}";
}

public static class Catalog
{
    public static Shape[] Samples() => [new Circle(), new Polygon(5), new Ellipse(3, 2)];
}
