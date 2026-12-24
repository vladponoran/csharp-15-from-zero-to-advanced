// Listing 23.4: an extension method called on null
string? missing = null;

// No object is needed to call a static method, so the call itself succeeds
Console.WriteLine($"missing.IsBlank(): {missing.IsBlank()}");

try
{
    Console.WriteLine(missing!.Trim());          // an instance method needs an object
}
catch (NullReferenceException)
{
    Console.WriteLine("missing.Trim(): NullReferenceException");
}

try
{
    Console.WriteLine(missing!.Shout());         // the extension method checks its receiver
}
catch (ArgumentNullException e)
{
    Console.WriteLine($"missing.Shout(): {e.GetType().Name}: {e.Message}");
}

static class TextExtensions
{
    // Designed for null: the receiver type is string?, and null is a valid answer
    public static bool IsBlank(this string? text) => text is null || text.Trim().Length == 0;

    // Not designed for null: the receiver type is string, and null is rejected at once
    public static string Shout(this string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return text.ToUpperInvariant() + "!";
    }
}
