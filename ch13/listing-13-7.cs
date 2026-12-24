// Listing 13.7: constructors: overloading, chaining with this(...), and the order of initialization
Rectangle a = new Rectangle(3, 4);
Console.WriteLine($"a: {a.Describe()}");
Console.WriteLine();
Rectangle b = new Rectangle(5);
Console.WriteLine($"b: {b.Describe()}");
Console.WriteLine();
Rectangle c = new Rectangle();
Console.WriteLine($"c: {c.Describe()}");

class Rectangle
{
    private readonly int width;
    private readonly int height;
    private readonly string label = Trace("field initializer of label");

    public Rectangle(int width, int height)
    {
        Trace($"Rectangle(int, int) body: {width} x {height}");
        this.width = width;                         // readonly fields can be assigned in a constructor
        this.height = height;
    }

    public Rectangle(int side) : this(side, side)   // a square: delegates to the constructor above
    {
        Trace($"Rectangle(int) body: side {side}");
        label = "square";                           // still inside a constructor: allowed
    }

    public Rectangle() : this(1)                    // the smallest square
    {
        Trace("Rectangle() body");
    }

    public string Describe() => $"{label} {width} x {height}, area {width * height}";

    private static string Trace(string text)        // static: it uses no fields of the object
    {
        Console.WriteLine($"  {text}");
        return "rectangle";
    }
}
