namespace Shapes;

// Operations written outside the hierarchy, as exhaustive switch expressions over the closed Shape
public static class Drawing
{
    // A new shape of the same kind, with every length multiplied by factor
    public static Shape Scaled(Shape shape, double factor) => shape switch
    {
        Circle c => new Circle(c.Radius * factor),
        Square s => new Square(s.Side * factor),           // must come before Rectangle
        Rectangle r => new Rectangle(r.Width * factor, r.Height * factor),
        Triangle t => new Triangle(t.A * factor, t.B * factor, t.C * factor),
    };

    // The size of the box that a shape occupies in a drawing
    public static double Width(Shape shape) => shape switch
    {
        Circle c => 2 * c.Radius,
        Rectangle r => r.Width,                            // squares included
        Triangle t => t.C,
    };

    public static double Height(Shape shape) => shape switch
    {
        Circle c => 2 * c.Radius,
        Rectangle r => r.Height,
        Triangle t => TriangleHeight(t),
    };

    // One SVG element for a shape whose box starts at (x, y)
    public static string SvgElement(Shape shape, double x, double y) => shape switch
    {
        Circle c => $"<circle cx=\"{x + c.Radius:0.#}\" cy=\"{y + c.Radius:0.#}\" r=\"{c.Radius:0.#}\"/>",
        Rectangle r => $"<rect x=\"{x:0.#}\" y=\"{y:0.#}\" width=\"{r.Width:0.#}\" height=\"{r.Height:0.#}\"/>",
        Triangle t => $"<polygon points=\"{x:0.#},{y + TriangleHeight(t):0.#} {x + t.C:0.#},{y + TriangleHeight(t):0.#} "
                      + $"{x + TopOffset(t):0.#},{y:0.#}\"/>",
    };

    // Side C lies at the bottom; the top corner is found from the three sides
    private static double TopOffset(Triangle t) => (t.B * t.B + t.C * t.C - t.A * t.A) / (2 * t.C);

    private static double TriangleHeight(Triangle t) => Math.Sqrt(t.B * t.B - TopOffset(t) * TopOffset(t));
}
