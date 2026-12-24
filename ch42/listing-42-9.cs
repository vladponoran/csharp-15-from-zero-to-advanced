// Listing 42.9: one options object for the whole program
#:property PublishAot=false
#:property Optimize=true
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

var book = new Book("Dune", 1965);
var shared = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
Console.WriteLine($"read-only before the first use: {shared.IsReadOnly}");
JsonSerializer.Serialize(book, shared);
Console.WriteLine($"read-only after the first use:  {shared.IsReadOnly}");
try
{
    shared.WriteIndented = true;
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
var similar = new JsonSerializerOptions(shared) { WriteIndented = true };                    // a copy can be changed
Console.WriteLine($"the copy: {JsonSerializer.Serialize(book, similar).ReplaceLineEndings(" ")}");

Measure("shared options            ", 20_000, () => JsonSerializer.Serialize(book, shared));
Measure("new options, equal        ", 20_000, () => JsonSerializer.Serialize(book, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
Measure("new options, new converter", 200, () => JsonSerializer.Serialize(book, new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } }));

// The best of five rounds
static void Measure(string title, int count, Func<string> action)
{
    double best = double.MaxValue;
    long bytes = 0;
    for (int round = 0; round < 5; round++)
    {
        long before = GC.GetAllocatedBytesForCurrentThread();
        var watch = Stopwatch.StartNew();
        for (int i = 0; i < count; i++)
        {
            action();
        }
        best = Math.Min(best, watch.Elapsed.TotalMicroseconds / count);
        bytes = (GC.GetAllocatedBytesForCurrentThread() - before) / count;
    }
    Console.WriteLine($"{title} {best,6:0.0} microseconds, {bytes,6} bytes per call");
}

record Book(string Title, int Year);
