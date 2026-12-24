// Listing 41.8: ReadAllLines reads everything first, ReadLines one line at a time
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string folder = Directory.CreateDirectory("files-41-8").FullName;
string path = Path.Combine(folder, "log.txt");
File.WriteAllLines(path, Enumerable.Range(1, 500_000).Select(n => $"{n};{(n % 1_000 == 0 ? "ERROR" : "ok")};reader {n % 977} at desk {n % 7}"));
Console.WriteLine($"the file has {new FileInfo(path).Length / 1_000_000.0:0.0} million bytes");

// Everything at once: all the lines are in memory together
long before = GC.GetTotalMemory(forceFullCollection: true);
string[] all = File.ReadAllLines(path);
Console.WriteLine($"ReadAllLines: {all.Count(IsError)} errors, {Used(before):0.0} MB in use at the end");
GC.KeepAlive(all);
all = [];

// One after another: a line can be forgotten as soon as it has been looked at
before = GC.GetTotalMemory(forceFullCollection: true);
int errors = 0, number = 0;
double middle = 0;
foreach (string line in File.ReadLines(path))
{
    errors += IsError(line) ? 1 : 0;
    if (++number == 250_000)
    {
        middle = Used(before);
    }
}
Console.WriteLine($"ReadLines:    {errors} errors, {middle:0.0} MB in use in the middle");

Console.WriteLine($"the first error: {File.ReadLines(path).First(IsError)}");      // reads a thousand lines, not 500,000

// The file is open for as long as the sequence is being read
foreach (string line in File.ReadLines(path))
{
    try
    {
        File.WriteAllText(path, "");
    }
    catch (IOException e)
    {
        Console.WriteLine($"in the loop: {e.GetType().Name}");
    }
    break;                                                         // leaves the loop, and closes the file
}
File.WriteAllText(path, "");
Console.WriteLine($"after the loop: {new FileInfo(path).Length} bytes");
Directory.Delete(folder, recursive: true);

static bool IsError(string line) => line.Contains(";ERROR;");

// GC.GetTotalMemory(true) collects the garbage first: good in a demonstration, never in a real program (Chapter 46)
static double Used(long before) => Math.Max(0, GC.GetTotalMemory(forceFullCollection: true) - before) / 1_000_000.0;
