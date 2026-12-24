// Exercise 15.3: predict the output
Console.WriteLine("1");
Console.WriteLine(Gadget.Max);
Console.WriteLine("2");
Gadget g = new Gadget();
Console.WriteLine("3");
Gadget h = new Gadget();
Console.WriteLine($"4: {Gadget.Count}, {Gadget.Label}");

class Gadget
{
    public const int Max = 5;
    public static readonly string Label = Say("label", "gadget");
    public static int Count;

    static Gadget()
    {
        Say("static constructor", "");
        Label = Label.ToUpperInvariant();
    }

    public Gadget()
    {
        Count++;
        Say($"instance constructor {Count}", "");
    }

    private static string Say(string message, string value)
    {
        Console.WriteLine($"  {message}");
        return value;
    }
}
