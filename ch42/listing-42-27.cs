// Listing 42.27: the first call, with reflection and with a context
#:property PublishAot=false
#:property Optimize=true
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var book = new Book("Dune", 1965, ["Frank Herbert"]);
if (args is [var way])                                             // the program that has been started by the one below
{
    var watch = Stopwatch.StartNew();
    string json = way == "context" ? JsonSerializer.Serialize(book, BookContext.Default.Book) : JsonSerializer.Serialize(book);
    double first = watch.Elapsed.TotalMilliseconds;
    for (int i = 0; i < 200_000; i++)                              // long enough for the JIT compiler to finish its work
    {
        json = way == "context" ? JsonSerializer.Serialize(book, BookContext.Default.Book) : JsonSerializer.Serialize(book);
    }
    watch.Restart();
    for (int i = 0; i < 200_000; i++)
    {
        json = way == "context" ? JsonSerializer.Serialize(book, BookContext.Default.Book) : JsonSerializer.Serialize(book);
    }
    Console.WriteLine($"{first};{watch.Elapsed.TotalNanoseconds / 200_000}");
    return;
}

foreach (string name in new[] { "reflection", "context" })
{
    double first = double.MaxValue, later = double.MaxValue;       // the best of five fresh processes
    for (int round = 0; round < 5; round++)
    {
        using Process process = Process.Start(new ProcessStartInfo(Environment.ProcessPath!, name) { RedirectStandardOutput = true })!;
        string[] parts = process.StandardOutput.ReadToEnd().Split(';');
        first = Math.Min(first, double.Parse(parts[0]));
        later = Math.Min(later, double.Parse(parts[1]));
    }
    Console.WriteLine($"{name,-11} first call {first,5:0.0} ms, later {later,4:0} ns");
}

record Book(string Title, int Year, string[] Authors);

[JsonSerializable(typeof(Book))]
partial class BookContext : JsonSerializerContext;
