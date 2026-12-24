// Listing 37.11: what survives an await, and what does not
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Desk.OnThisThread = "main's note";
Desk.InThisOperation.Value = "request 17";
string local = "a local variable";
int before = Environment.CurrentManagedThreadId;

await Task.Delay(50);

Console.WriteLine($"same thread:       {Environment.CurrentManagedThreadId == before}");
Console.WriteLine($"local variable:    {local}");
Console.WriteLine($"[ThreadStatic]:    {Desk.OnThisThread ?? "(null)"}");
Console.WriteLine($"AsyncLocal:        {Desk.InThisOperation.Value}");
Console.WriteLine($"culture:           {Name(CultureInfo.CurrentCulture)}");

await ChangeAsync();
Console.WriteLine($"after ChangeAsync: {Desk.InThisOperation.Value}, {Name(CultureInfo.CurrentCulture)}");

static async Task ChangeAsync()
{
    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
    Desk.InThisOperation.Value = "request 18";
    await Task.Delay(10);
    Console.WriteLine($"in ChangeAsync:    {Desk.InThisOperation.Value}, {Name(CultureInfo.CurrentCulture)}");
}

static string Name(CultureInfo culture) => culture.Name == "" ? "invariant" : culture.Name;

static class Desk
{
    [ThreadStatic]
    public static string? OnThisThread;                        // one variable per thread
    public static readonly AsyncLocal<string?> InThisOperation = new();     // one value per flow of execution
}
