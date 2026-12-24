// Listing 12.2: the exception object and its properties
try
{
    int value = ParseAge("forty");
    Console.WriteLine(value);
}
catch (FormatException e)
{
    Console.WriteLine($"Type:        {e.GetType().FullName}");
    Console.WriteLine($"Message:     {e.Message}");
    Console.WriteLine($"Source:      {e.Source}");
    Console.WriteLine($"TargetSite:  {e.TargetSite?.Name}");
    Console.WriteLine($"HResult:     0x{e.HResult:X8}");
    Console.WriteLine($"Inner:       {e.InnerException?.Message ?? "(none)"}");
    Console.WriteLine("StackTrace:");
    Console.WriteLine(e.StackTrace);
}

Exception created = new InvalidOperationException("Created, but never thrown");
Console.WriteLine($"Not thrown: StackTrace is null: {created.StackTrace is null}");
Console.WriteLine($"ToString(): {created}");

static int ParseAge(string text)
{
    return int.Parse(text);                         // throws FormatException for "forty"
}
