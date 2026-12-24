// Listing 15.13: with and without a static constructor: when do the static initializers run?
Console.WriteLine("program starts");
Precise p = new Precise();
Console.WriteLine("Precise object created");
Relaxed r = new Relaxed();
Console.WriteLine("Relaxed object created");
Console.WriteLine($"Precise.Code = {Precise.Code}");
Console.WriteLine($"Relaxed.Code = {Relaxed.Code}");
Console.WriteLine("program ends");

class Precise
{
    public static readonly int Code = Trace.Say("  Precise: static initializer", 1);

    static Precise() { }                            // removes beforefieldinit: the timing is exact
}

class Relaxed                                        // no static constructor: beforefieldinit
{
    public static readonly int Code = Trace.Say("  Relaxed: static initializer", 2);
}

static class Trace
{
    public static int Say(string message, int value)
    {
        Console.WriteLine(message);
        return value;
    }
}
