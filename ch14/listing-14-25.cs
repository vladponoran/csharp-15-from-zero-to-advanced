// Listing 14.25: target-typed new(): the type comes from the context
Point origin = new(0, 0);                           // the variable's type
Point[] corners = [new(0, 0), new(4, 0), new(4, 3)];  // the element type of the array
Shape triangle = new() { Name = "triangle", Corners = corners };  // with an object initializer

Console.WriteLine(triangle.Describe());
triangle.MoveBy(new(1, 1));                         // the parameter's type
Console.WriteLine(triangle.Describe());
Console.WriteLine($"farthest from {origin.Describe()}: {triangle.Farthest(origin).Describe()}");

class Point(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;

    public Point Plus(Point other) => new(X + other.X, Y + other.Y);    // the return type

    public int DistanceSquared(Point other) => (X - other.X) * (X - other.X) + (Y - other.Y) * (Y - other.Y);

    public string Describe() => $"({X}, {Y})";
}

class Shape
{
    public string Name { get; init; } = "";
    public Point[] Corners { get; set; } = [];

    public void MoveBy(Point delta)
    {
        for (int i = 0; i < Corners.Length; i++)
        {
            Corners[i] = Corners[i].Plus(delta);
        }
    }

    public Point Farthest(Point from)
    {
        Point best = Corners[0];
        foreach (Point p in Corners)
        {
            if (p.DistanceSquared(from) > best.DistanceSquared(from))
            {
                best = p;
            }
        }
        return best;
    }

    public string Describe()
    {
        string text = Name + ":";
        foreach (Point p in Corners)
        {
            text += " " + p.Describe();
        }
        return text;
    }
}
