namespace Geometry;

// Version 1 of the library's closed hierarchy: Circle, Polygon and Polygon's derived classes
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

public static class Catalog
{
    public static Shape[] Samples() => [new Circle(), new Polygon(5)];
}
