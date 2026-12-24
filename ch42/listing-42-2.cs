// Listing 42.2: the same call in a file-based app with its default settings
#:property NoWarn=IL2026;IL3050
using System.Text.Json;

Console.WriteLine($"reflection allowed: {JsonSerializer.IsReflectionEnabledByDefault}");
try
{
    Console.WriteLine(JsonSerializer.Serialize(new Book("Dune", 1965)));
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

record Book(string Title, int Year);
