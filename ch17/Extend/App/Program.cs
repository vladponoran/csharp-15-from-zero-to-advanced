using Geometry;

Shape[] shapes = [.. Catalog.Samples(), new Hexagon()];
foreach (Shape shape in shapes)
{
    Console.WriteLine(Describe(shape));
}

// Exhaustive in this assembly too: Hexagon is a Polygon, so the Polygon arm covers it
static string Describe(Shape shape) => shape switch
{
    Circle c => c.Name,
    Polygon p => p.Name,
};

class Hexagon : Polygon                       // allowed: Polygon is an ordinary class
{
    public Hexagon() : base(6) { }

    // protected internal in Geometry; from this assembly it is overridden as protected
    protected override string Detail() => "6 equal sides";
}

class Star : Shape                            // CS9382: Shape is closed in another assembly
{
    public override string Name => "star";
}

class Pentagon : Polygon
{
    public Pentagon() : base(5) { }

    protected internal override string Detail() => "5 sides";   // CS0507: must be protected here
}

class RoundedCircle : Circle { }              // CS0509: Circle is sealed
