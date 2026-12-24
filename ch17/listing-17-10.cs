// Listing 17.10: Liskov substitution: a mutable Square breaks code written for rectangles
Console.WriteLine("Mutable hierarchy:");
Stretch(new MutableRectangle(2, 3));
Stretch(new MutableSquare(2));

Console.WriteLine("Immutable hierarchy:");
Rectangle[] shapes = [new Rectangle(2, 3), new Square(2)];
foreach (Rectangle shape in shapes)
{
    Rectangle wider = shape.WithWidth(10);
    Console.WriteLine($"  {shape.Describe()} -> WithWidth(10) -> {wider.Describe()}");
}

// Written for rectangles: after setting the width, the height must be unchanged
static void Stretch(MutableRectangle rectangle)
{
    int heightBefore = rectangle.Height;
    rectangle.Width = 10;
    string verdict = rectangle.Height == heightBefore ? "as expected" : "HEIGHT CHANGED";
    Console.WriteLine($"  {rectangle.GetType().Name}: {rectangle.Width} x {rectangle.Height}, area {rectangle.Width * rectangle.Height} ({verdict})");
}

class MutableRectangle
{
    public MutableRectangle(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public virtual int Width { get; set; }
    public virtual int Height { get; set; }
}

class MutableSquare : MutableRectangle
{
    public MutableSquare(int side) : base(side, side) { }

    // A square must keep its sides equal, so each setter changes both
    public override int Width
    {
        set { base.Width = value; base.Height = value; }
    }

    public override int Height
    {
        set { base.Width = value; base.Height = value; }
    }
}

class Rectangle
{
    public Rectangle(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public int Width { get; }
    public int Height { get; }

    // Returns a new object; nothing is modified, so no promise can be broken
    public Rectangle WithWidth(int width) => new Rectangle(width, Height);

    public virtual string Describe() => $"rectangle {Width} x {Height}";
}

class Square : Rectangle
{
    public Square(int side) : base(side, side) { }

    public override string Describe() => $"square {Width}";
}
