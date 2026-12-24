// Listing 12.5: finally blocks and an exception that nobody catches
try
{
    Work("first call");
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"caught: {e.Message}");
}

Work("second call");                                // this time nobody catches the exception
Console.WriteLine("never printed");

static void Work(string label)
{
    try
    {
        Console.WriteLine($"{label}: throwing");
        throw new InvalidOperationException($"failure in the {label}");
    }
    finally
    {
        Console.WriteLine($"{label}: finally");
    }
}
