// Exercise 14.4: predict the output
Widget w = new Widget("first") { Size = 3, Label = "  big  " };
Console.WriteLine($"1: {w.Label}|{w.Size}|{w.Name}");

Widget v = new Widget("second");
Console.WriteLine($"2: {v.Label}|{v.Size}");

v.Size += 4;
Console.WriteLine($"3: {v.Size}");

class Widget
{
    public Widget(string name)
    {
        Console.WriteLine($"ctor {name}");
        Name = name;
    }

    public string Name { get; }

    public int Size
    {
        get
        {
            Console.WriteLine("get Size");
            return field;
        }
        set
        {
            Console.WriteLine($"set Size {value}");
            field = value * 2;
        }
    } = 1;

    public string Label
    {
        get;
        set => field = value.Trim().ToUpperInvariant();
    } = "  plain  ";
}
