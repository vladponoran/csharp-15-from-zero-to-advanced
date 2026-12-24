// Listing 9.8: params arrays
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine($"Sum() = {Sum()}");
Console.WriteLine($"Sum(5) = {Sum(5)}");
Console.WriteLine($"Sum(1, 2, 3, 4) = {Sum(1, 2, 3, 4)}");

int[] prepared = [10, 20, 30];
Console.WriteLine($"Sum(prepared) = {Sum(prepared)}");        // the array itself is passed
Console.WriteLine($"Sum(null) = {Sum(null)}");                // values is null, not empty

Log("startup");
Log("loaded", "users.txt", 42, true);

Log(message: "named, no details");                    // the params array is empty
Log("named array", details: ["users.txt", 42]);       // an array passed by name
Report("Totals");
Report("Totals", 5, "north", "south");                // the optional width, then the params values
Report("Totals", lines: "only line");                 // skipping width: params must be named

Describe(null);                       // a null array
Describe((object?)null);              // an array with one null element
Describe(null, null);                 // an array with two null elements
Describe("x", 1, 2.5);

static int Sum(params int[]? values)
{
    if (values is null)
    {
        Console.Write("(values is null) ");
        return 0;
    }
    int total = 0;
    foreach (int v in values)
    {
        total += v;
    }
    return total;
}

static void Log(string message, params object[] details)
{
    Console.Write($"[{message}]");
    foreach (object d in details)
    {
        Console.Write($" {d}");
    }
    Console.WriteLine($" ({details.Length} details)");
}

static void Report(string title, int width = 3, params string[] lines)
{
    Console.WriteLine($"{title} (width {width}): {lines.Length} line(s) {string.Join(", ", lines)}");
}

static void Describe(params object?[]? items)
{
    if (items is null)
    {
        Console.WriteLine("items is null");
        return;
    }
    Console.Write($"{items.Length} item(s):");
    foreach (object? item in items)
    {
        Console.Write(item is null ? " null" : $" {item} ({item.GetType().Name})");
    }
    Console.WriteLine();
}
