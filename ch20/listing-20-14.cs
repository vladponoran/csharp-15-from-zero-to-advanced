// Listing 20.14: Deconstruct methods in classes and structs, and the forms of deconstruction
Range2D box = new Range2D(new Spot(1, 2), new Spot(5, 8));

var (from, to) = box;                             // Deconstruct with two out parameters
Console.WriteLine($"from {from.X},{from.Y} to {to.X},{to.Y}");

var (left, top, width, height) = box;             // the overload with four
Console.WriteLine($"left {left}, top {top}, width {width}, height {height}");

((int x1, int y1), (int x2, int y2)) = box;       // nested: the parts are deconstructed too
Console.WriteLine($"corners ({x1},{y1}) and ({x2},{y2})");

int a, b;
(a, b) = new Spot(10, 20);                        // into existing variables
Console.WriteLine($"a = {a}, b = {b}");

(int c, b) = new Spot(30, 40);                    // one new variable, one existing
Console.WriteLine($"c = {c}, b = {b}");

Spot[] path = [new Spot(0, 0), new Spot(3, 4), new Spot(6, 8)];
foreach (var (x, y) in path)
{
    Console.Write($"({x},{y}) ");
}
Console.WriteLine();

readonly struct Spot(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;

    public void Deconstruct(out int x, out int y)
    {
        x = X;
        y = Y;
    }
}

class Range2D(Spot from, Spot to)
{
    public void Deconstruct(out Spot start, out Spot end)
    {
        start = from;
        end = to;
    }

    public void Deconstruct(out int left, out int top, out int width, out int height)
    {
        left = from.X;
        top = from.Y;
        width = to.X - from.X;
        height = to.Y - from.Y;
    }
}
