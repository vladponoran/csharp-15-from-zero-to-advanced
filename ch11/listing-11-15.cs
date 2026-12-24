// Listing 11.15: null in loops, collections and string comparisons
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

string[]? noWords = null;
foreach (string word in noWords ?? [])              // no loop, no exception
{
    Console.WriteLine(word);
}
Console.WriteLine($"noWords?.Length ?? 0 = {noWords?.Length ?? 0}");

string?[] withNulls = ["b", null, "a"];
Console.WriteLine($"Join with null elements: [{string.Join(",", withNulls)}]");
try
{
    Console.WriteLine(string.Join(",", noWords!));
}
catch (ArgumentNullException)
{
    Console.WriteLine("Join with a null array: ArgumentNullException");
}

int?[] measures = [7, null, 3, null, 5];
Array.Sort(measures);                               // null is smaller than every value
Console.WriteLine($"sorted int?[]: {string.Join(", ", Show(measures))}");

long before = GC.GetAllocatedBytesForCurrentThread();
int?[] many = new int?[1_000_000];
long after = GC.GetAllocatedBytesForCurrentThread();
Console.WriteLine($"new int?[1_000_000] allocated {after - before:N0} bytes for {many.Length:N0} elements");

// Reading lines until the input ends
Console.SetIn(new StringReader("one\ntwo"));
string? line;
int lines = 0;
while ((line = Console.ReadLine()) is not null)     // the assignment's value is tested
{
    lines++;
    Console.WriteLine($"line {lines}: {line.ToUpper()}");
}

// String comparisons that accept null
string? left = null;
string? right = "Ada";
Console.WriteLine($"string.Equals(left, right): {string.Equals(left, right)}, string.Equals(null, null): {string.Equals(null, null)}");
Console.WriteLine($"string.Compare(left, right): {string.Compare(left, right)}, left == right: {left == right}");
Console.WriteLine($"left?.Equals(right) is null: {left?.Equals(right) is null}, right?.Equals(\"Ada\") = {right?.Equals("Ada")}");

char? first = left?[0];                             // a char becomes char? after ?[]
char? initial = right?[0];
Console.WriteLine($"left?[0] is null: {first is null}, right?[0] = {initial}");

static string[] Show(int?[] items)
{
    string[] result = new string[items.Length];
    for (int i = 0; i < items.Length; i++)
    {
        result[i] = items[i]?.ToString() ?? "null";
    }
    return result;
}
