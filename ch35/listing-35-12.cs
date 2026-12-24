// Listing 35.12: one new case, and every switch that must change (build only)
#pragma warning disable CS8321                         // the functions are compiled, not called

static string Name(Shape shape) => shape switch        // CS8509: Ellipse
{
    Circle => "circle",
    Triangle => "triangle",
    Square => "square",
};
static string Kind(Shape shape) => shape switch        // still complete: Hexagon is a Polygon
{
    Circle => "round",
    Polygon => "straight",
    Ellipse => "oval",
};
static string Meet((Shape, Shape) pair) => pair switch // CS8509: the first missing combination
{
    (Circle, Circle) => "two circles",
    (Circle, Polygon) or (Polygon, Circle) => "a circle and a polygon",
    (Polygon, Polygon) => "two polygons",
};
static string Describe(Item item) => item switch       // CS8509: the new case inside the union
{
    Circle => "circle",
    Polygon => "polygon",
    string => "text",
    null => "empty",
};
static string Corners(Shape shape) => shape switch     // silent: the discard takes Ellipse and Hexagon
{
    Circle => "0",
    Triangle => "3",
    Square => "4",
    _ => "unknown",
};

closed record Shape;
sealed record Circle(double Radius) : Shape;
sealed record Ellipse(double A, double B) : Shape;     // new direct case
closed record Polygon(int Corners) : Shape;
sealed record Triangle(double Side) : Polygon(3);
sealed record Square(double Side) : Polygon(4);
sealed record Hexagon(double Side) : Polygon(6);       // new case one level down
union Item(Shape, string);
