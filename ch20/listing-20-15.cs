// Listing 20.15: deconstruction and positional records that do not compile
Point p = new Point(1, 2);
var (x, y, z) = p;                                // Point has no Deconstruct with three values
(string sx, int sy) = p;                          // int does not convert to string
var (x, y) = p;                                   // x and y are already declared above
Console.WriteLine($"{x} {y} {z} {sx} {sy}");

Note note = new Note("hello");
var (text, length) = note;                        // a class without Deconstruct

record Point(int X, int Y);

record Point3(int X, int Y, int Z) : Point;       // the base constructor needs arguments

record Label(string Text)
{
    public Label() { }                            // must call this(...)
}

record Tag(string Name)
{
    public string Name { get; init; }             // the parameter is never used
}

class Note(string text)
{
    public string Text => text;
}
