// Listing 23.21: extension properties on a struct
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Point point = new Point { X = 1, Y = 2 };

point.YByValue = 50;                             // compiles, and changes a copy
Console.WriteLine($"after YByValue = 50: {point}");

point.YByRef = 50;                               // changes the variable
Console.WriteLine($"after YByRef = 50:   {point}");

point.MoveBy(10, 10);
Console.WriteLine($"after MoveBy(10, 10): {point}");
Console.WriteLine($"distance from origin: {point.Length:F2}");

struct Point
{
    public int X;
    public int Y;
    public override string ToString() => $"({X}, {Y})";
}

static class PointExtensions
{
    // By value: the receiver is a copy, so the setter changes nothing visible
    extension(Point p)
    {
        public int YByValue
        {
            get => p.Y;
            set => p.Y = value;
        }
    }

    // By ref: the receiver is the caller's variable
    extension(ref Point p)
    {
        public int YByRef
        {
            get => p.Y;
            set => p.Y = value;
        }

        public void MoveBy(int dx, int dy)
        {
            p.X += dx;
            p.Y += dy;
        }
    }

    // By in: by reference, but read-only, so no copy and no change
    extension(in Point p)
    {
        public double Length => Math.Sqrt(p.X * p.X + p.Y * p.Y);
    }
}
