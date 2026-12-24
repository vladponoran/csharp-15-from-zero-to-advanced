// Listing 19.9: operations that a struct value does not allow
Point a = new Point(1, 2);
Point b = new Point(1, 2);
Console.WriteLine(a == b);                    // no == unless the struct declares it

Point none = null;                            // a struct variable cannot be null
Console.WriteLine(a == null);

Ticket ticket = new Ticket();                 // a required member is not set
Console.WriteLine(ticket.Holder);

Point partial;
partial.X = 1;
Console.WriteLine(partial.Y);                 // Y was never assigned

Shape shape = new Shape();
shape.Origin.X = 5;                           // Origin is a property: a copy
MakePoint().Y = 3;                            // a returned value is a copy
Point? maybe = a;
maybe.Value.X = 7;                            // Value returns a copy too

Point[] points = [a, b];
foreach (Point p in points)
{
    p.X = 0;                                  // the iteration variable is read-only
}

shape.Corner.X = 1;                           // a readonly field outside the constructor

static Point MakePoint() => new Point(0, 0);

struct Point(int x, int y)
{
    public int X = x;
    public int Y = y;
}

struct Ticket
{
    public required string Holder { get; init; }
}

class Shape
{
    public Point Origin { get; set; }
    public readonly Point Corner;
}
