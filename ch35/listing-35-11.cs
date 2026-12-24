// Listing 35.11: unions and closed hierarchies together
Item[] items = [new Circle(1), new Square(2), new Triangle(3), "label", 7, default];
Console.WriteLine(string.Join("; ", items.Select(Describe)));

// A tuple of two closed types: the compiler checks every combination
(Shape, Shape)[] pairs = [(new Circle(1), new Circle(2)), (new Square(1), new Circle(1)), (new Triangle(1), new Square(1))];
Console.WriteLine(string.Join("; ", pairs.Select(Meet)));

// A generic union whose first case is a closed hierarchy
Result<Shape>[] results = [new Square(4), new Problem("no such shape"), default];
Console.WriteLine(string.Join("; ", results.Select(Report)));

// A closed hierarchy inside a union: the case Shape is covered by Circle and Polygon
static string Describe(Item item) => item switch
{
    Circle(var r) => $"circle {r}",
    Polygon p => $"polygon, {p.Corners} corners",
    string text => $"text '{text}'",
    int number => $"number {number}",
    null => "empty",
};

static string Meet((Shape, Shape) pair) => pair switch
{
    (Circle, Circle) => "two circles",
    (Circle, Polygon) or (Polygon, Circle) => "a circle and a polygon",
    (Polygon a, Polygon b) when a.Corners == b.Corners => "two alike polygons",
    (Polygon, Polygon) => "two polygons",
};

static string Report(Result<Shape> result) => result switch
{
    Circle => "a circle",
    Polygon { Corners: var corners } => $"a polygon with {corners} corners",
    Problem(var message) => $"problem: {message}",
    null => "no result",
};

closed record Shape;
sealed record Circle(double Radius) : Shape;
closed record Polygon(int Corners) : Shape;
sealed record Triangle(double Side) : Polygon(3);
sealed record Square(double Side) : Polygon(4);
record Problem(string Message);
union Item(Shape, string, int);
union Result<T>(T, Problem) where T : notnull;
