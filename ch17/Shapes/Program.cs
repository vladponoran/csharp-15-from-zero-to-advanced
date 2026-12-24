using System.Globalization;
using Shapes;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string[] lines =
[
    "circle 1.5",
    "rectangle 4 2",
    "square 3",
    "triangle 3 4 5",
    "triangle 1 2 5",
    "circle -2",
    "square 2,5",
    "rectangle 1",
    "hexagon 4",
];

// 1. Parse every line; keep the valid shapes, report the others
Shape[] shapes = new Shape[lines.Length];
int count = 0;
foreach (string line in lines)
{
    try
    {
        shapes[count] = ShapeParser.Parse(line);
        count++;
    }
    catch (ShapeException e)
    {
        string cause = e.InnerException is null ? "" : $" ({e.InnerException.GetType().Name})";
        Console.WriteLine($"Skipped \"{line}\": {e.Message}{cause}");
    }
}
Array.Resize(ref shapes, count);

// 2. A table produced by the template method Describe
Console.WriteLine();
double totalArea = 0;
Shape largest = shapes[0];
foreach (Shape shape in shapes)
{
    Console.WriteLine(shape.Describe());
    totalArea += shape.Area();
    if (shape.Area() > largest.Area())
    {
        largest = shape;
    }
}
Console.WriteLine($"{count} shapes, total area {totalArea:F2}, largest: {largest}");

// 3. Scaled copies keep their exact class
Console.WriteLine();
foreach (Shape shape in shapes)
{
    Shape doubled = Drawing.Scaled(shape, 2);
    Console.WriteLine($"{shape,-18} x2 -> {doubled,-18} ({doubled.GetType().Name})");
}

// 4. An SVG drawing: the shapes side by side, 20 pixels for each unit of length
Console.WriteLine();
double x = 10;
double height = 0;
foreach (Shape shape in shapes)
{
    x += Drawing.Width(Drawing.Scaled(shape, 20)) + 10;
    height = Math.Max(height, Drawing.Height(Drawing.Scaled(shape, 20)));
}
Console.WriteLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{x:0}\" height=\"{height + 20:0}\">");
x = 10;
foreach (Shape shape in shapes)
{
    Shape big = Drawing.Scaled(shape, 20);
    Console.WriteLine($"  {Drawing.SvgElement(big, x, 10)}");
    x += Drawing.Width(big) + 10;
}
Console.WriteLine("</svg>");
