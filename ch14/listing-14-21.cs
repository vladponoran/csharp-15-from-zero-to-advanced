// Listing 14.21: what the compiler refuses or warns about in primary constructors
Point p = new Point(1, 2);
Console.WriteLine(p.Describe());

class Point(int x, int y)
{
    public Point() { }                              // CS8862: must chain with : this(...)

    public string Describe() => $"({x}, {y})";

    public void MoveTo(int x)
    {
        this.x = x;                                 // CS1061: a parameter is not a member
    }
}

class Label(string text, int size)                  // CS9113: size is never read
{
    public string Text => text;
}
