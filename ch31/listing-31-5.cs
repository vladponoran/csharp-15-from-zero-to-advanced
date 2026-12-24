// Listing 31.5: one set of operators for every sequence
using System.Collections;

// An array and a list
int[] scores = [72, 95, 58, 88];
List<string> names = ["ana", "ion", "maria"];
Console.WriteLine($"array:      {string.Join(" ", scores.Where(s => s >= 60))}");
Console.WriteLine($"list:       {string.Join(" ", names.Select(n => char.ToUpperInvariant(n[0]) + n[1..]))}");

// A string is an IEnumerable<char>
string code = "RO49 AAAA 1B31";
Console.WriteLine($"string:     {string.Concat(code.Where(char.IsDigit))}");
Console.WriteLine($"            {string.Concat(code.Where(c => c != ' ').Select(char.ToLowerInvariant))}");

// A dictionary is a sequence of KeyValuePair<TKey, TValue>
Dictionary<string, int> stock = new() { ["Dune"] = 3, ["Emma"] = 0, ["Hyperion"] = 1 };
Console.WriteLine($"dictionary: {string.Join(", ", stock.Where(p => p.Value > 0).Select(p => $"{p.Key} x{p.Value}"))}");

// A set, and a sequence produced by an iterator method
HashSet<int> seen = [3, 1, 4, 1, 5, 9, 2, 6];
Console.WriteLine($"set:        {string.Join(" ", seen.Where(n => n % 2 == 1))}");
Console.WriteLine($"iterator:   {string.Join(" ", Powers(2).TakeWhile(p => p < 100))}");

// Old, non-generic collections: Cast<T> converts every item, OfType<T> keeps the items of type T
ArrayList legacy = [10, 20, 30];
Console.WriteLine($"Cast<int>:  {string.Join(" ", legacy.Cast<int>().Select(n => n + 1))}");
object[] mixed = ["one", 2, "three", 4.5, null!, "six"];
Console.WriteLine($"OfType:     {string.Join(" ", mixed.OfType<string>())}");
try
{
    Console.WriteLine(string.Join(" ", mixed.Cast<string>()));
}
catch (InvalidCastException e)
{
    Console.WriteLine($"Cast<string> failed: {e.Message}");
}

static IEnumerable<int> Powers(int b)
{
    for (int p = 1; ; p *= b)
    {
        yield return p;
    }
}
