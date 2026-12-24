// Listing 14.27: validated and computed properties
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Rectangle r = new Rectangle { Width = 4, Height = 3 };
Print(r);
r.Width = 3;                                        // Area, Perimeter and IsSquare follow
Print(r);
r.Area = 36;                                        // a computed property with a set accessor
Print(r);

try
{
    r.Height = 0;
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"refused: {e.ParamName} = {e.ActualValue}; height is still {r.Height}");
}

static void Print(Rectangle r) =>
    Console.WriteLine($"{r.Width} x {r.Height}: area {r.Area}, perimeter {r.Perimeter}, " +
        $"diagonal {r.Diagonal:F2}, square: {r.IsSquare}");

class Rectangle
{
    public double Width
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    } = 1;

    public double Height
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            field = value;
        }
    } = 1;

    public double Perimeter => 2 * (Width + Height);  // computed: no storage of its own

    public double Diagonal => Math.Sqrt(Width * Width + Height * Height);

    public bool IsSquare => Width == Height;

    public double Area
    {
        get => Width * Height;
        set                                         // keeps the proportions, scales both sides
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
            double factor = Math.Sqrt(value / Area);
            Width *= factor;
            Height *= factor;
        }
    }
}
