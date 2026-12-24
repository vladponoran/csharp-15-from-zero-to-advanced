// Listing 13.10: what the compiler refuses or warns about in constructors
Point p = new Point();                              // CS1729: no constructor without parameters
Point q = new Point(1, 2, 3);                       // CS1729: no constructor with three parameters
Token t = new Token(7);                             // CS0122: the constructor is private
Console.WriteLine($"{p} {q} {t}");

class Point
{
    private readonly int x;
    private readonly int y;
    private readonly int sum = x + y;               // CS0236: an initializer cannot use other fields
    private string name;                            // CS8618 when a constructor leaves it null

    public Point(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public Point(int x) : this(x, "origin") { }     // CS0768 through the constructor below

    public Point(int x, string name) : this(x)
    {
        this.name = name;
    }
}

class Token
{
    private readonly int value;

    private Token(int value)
    {
        this.value = value;
    }

    public int GetValue() => value;
}
