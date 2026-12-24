// Listing 14.26: what the compiler refuses with target-typed new()
var p = new();                                      // CS8754: no type to infer from
int[] numbers = new();                              // CS8752: arrays need new int[n] or [...]
Printer printer = new();
printer.Print(new());                               // CS0121: both overloads accept new()
Console.WriteLine($"{p} {numbers}");

class Point
{
    public int X { get; set; }
}

class Label
{
    public string Text { get; set; } = "";
}

class Printer
{
    public void Print(Point point) => Console.WriteLine($"point {point.X}");
    public void Print(Label label) => Console.WriteLine($"label {label.Text}");
}
