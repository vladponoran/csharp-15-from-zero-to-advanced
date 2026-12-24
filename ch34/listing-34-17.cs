// Listing 34.17: how a switch is evaluated: order, guards, side effects, and the value nobody handled
using System.Globalization;
using System.Runtime.CompilerServices;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Guards run in the order of the arms, and only for arms whose patterns matched
bool Check(string label, bool answer)
{
    Console.Write($"[{label}]");
    return answer;
}
int n = 5;
string chosen = n switch
{
    > 10 when Check("A", true) => "a",
    > 0 when Check("B", false) => "b",
    5 when Check("C", true) => "c",
    _ when Check("D", true) => "d",
    _ => "e",
};
Console.WriteLine($" -> {chosen}");

// The patterns themselves have no fixed order: the compiler builds one decision tree for all the arms,
// reads each property at most once, and tests what it needs in the order it chooses
var watched = new Watched(year: 1965, pages: 412);
string era = watched switch
{
    { Year: < 1900 } => "classic",
    { Pages: > 1000 } => "reference",
    { Year: < 2000, Pages: > 300 } => "a long book of the 20th century",
    _ => "other",
};
Console.WriteLine($"{era}; reads: {string.Join(", ", watched.Log)}");

// A switch without a matching arm throws SwitchExpressionException, which carries the value
#pragma warning disable CS8509           // the compiler warns that the switch is not exhaustive: that is what is shown here
static int Sign(int value) => value switch { > 0 => 1, < 0 => -1 };
static string Corner((int X, int Y) p) => p switch { (0, 0) => "origin", (> 0, > 0) => "top right" };
#pragma warning restore CS8509
foreach (Func<string> attempt in new Func<string>[] { () => $"{Sign(-7)}", () => $"{Sign(0)}", () => Corner((-1, 3)) })
{
    try
    {
        Console.WriteLine($"result: {attempt()}");
    }
    catch (SwitchExpressionException e)
    {
        Console.WriteLine($"{e.GetType().Name}: unmatched value {e.UnmatchedValue}");
        Console.WriteLine($"  message: {e.Message.ReplaceLineEndings(" / ")}");
    }
}

// The switch statement takes the same patterns; several labels can share a section, which cannot use the variables they declare
foreach (object? input in (object?[])[3, -3, 2.5, "go", "", null])
{
    switch (input)
    {
        case int i when i > 0:
            Console.WriteLine($"{i}: a positive int");
            break;
        case int:
        case long:
            Console.WriteLine($"{input}: another integer");
            break;
        case double d and > 2:
            Console.WriteLine($"{d}: a double above 2");
            break;
        case string { Length: 0 }:
        case null:
            Console.WriteLine("nothing to show");
            break;
        default:
            Console.WriteLine($"{input}: {input.GetType().Name}");
            break;
    }
}

sealed class Watched(int year, int pages)
{
    public List<string> Log { get; } = [];
    public int Year { get { Log.Add("Year"); return year; } }
    public int Pages { get { Log.Add("Pages"); return pages; } }
}
