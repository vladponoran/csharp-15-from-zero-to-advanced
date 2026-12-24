// Listing 15.14: an exception in a static constructor makes the class unusable
for (int attempt = 1; attempt <= 2; attempt++)
{
    try
    {
        Console.WriteLine($"attempt {attempt}: rate = {Exchange.Rate}");
    }
    catch (TypeInitializationException e)
    {
        Console.WriteLine($"attempt {attempt}: {e.GetType().Name}");
        Console.WriteLine($"  message: {e.Message}");
        Console.WriteLine($"  inner:   {e.InnerException?.GetType().Name}: {e.InnerException?.Message}");
        Console.WriteLine($"  type name: {e.TypeName}");
    }
}

try
{
    Exchange.Convert(10);                           // any other member fails the same way
}
catch (TypeInitializationException)
{
    Console.WriteLine("Convert: TypeInitializationException as well");
}

static class Exchange
{
    public static decimal Rate { get; }

    static Exchange()
    {
        Console.WriteLine("  static constructor of Exchange runs");
        string text = "4,97x";                      // imagine a value read from a damaged file
        Rate = decimal.Parse(text);                 // throws FormatException
    }

    public static decimal Convert(decimal amount) => amount * Rate;
}
