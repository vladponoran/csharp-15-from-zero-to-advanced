// Listing 17.25: Switches over a closed hierarchy that are not exhaustive
Shape[] shapes = [new Circle(1), new Square(2), new Triangle(3)];
foreach (Shape shape in shapes)
{
    try
    {
        Console.WriteLine($"{shape.GetType().Name,-9} {Kind(shape),-6} {Corners(shape)}");
    }
    catch (InvalidOperationException e)          // SwitchExpressionException derives from it
    {
        Console.WriteLine($"{shape.GetType().Name,-9} {e.GetType().Name}: {e.Message}");
    }
}
try
{
    Console.WriteLine($"{Label(shapes[0])} {Label(null)}");
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"null      {e.GetType().Name}: {e.Message}");
}

static string Kind(Shape shape) => shape switch          // warning CS8509: Triangle is missing
{
    Circle => "round",
    Square => "square",
};

static int Corners(Shape shape) => shape switch          // warning CS8846: a when clause may fail
{
    Circle => 0,
    Square => 4,
    Triangle t when t.Side > 0 => 3,
};

static string Label(Shape? shape) => shape switch        // warning CS8655: null is not handled
{
    Circle => "circle",
    Square => "square",
    Triangle => "triangle",
};

closed class Shape { }
class Circle(double radius) : Shape { public double Radius { get; } = radius; }
class Square(double side) : Shape { public double Side { get; } = side; }
class Triangle(double side) : Shape { public double Side { get; } = side; }
