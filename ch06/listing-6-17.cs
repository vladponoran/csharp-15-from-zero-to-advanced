// Listing 6.17: comparing strings
using System.Globalization;

string a = "apple", b = "Apple";
Console.WriteLine($"a == b: {a == b}");
Console.WriteLine($"Equals, OrdinalIgnoreCase: {string.Equals(a, b, StringComparison.OrdinalIgnoreCase)}");
Console.WriteLine($"a.Equals(b, InvariantCultureIgnoreCase): {a.Equals(b, StringComparison.InvariantCultureIgnoreCase)}");

string? missing = null;
Console.WriteLine($"string.Equals(null, null): {string.Equals(missing, null)}, missing == \"x\": {missing == "x"}");

Console.WriteLine($"Compare(\"a\", \"B\", Ordinal):          {string.Compare("a", "B", StringComparison.Ordinal)}");
Console.WriteLine($"Compare(\"a\", \"B\", InvariantCulture): {string.Compare("a", "B", StringComparison.InvariantCulture)}");
Console.WriteLine($"\"cat\".CompareTo(\"dog\"): {"cat".CompareTo("dog")}, \"dog\".CompareTo(\"cat\"): {"dog".CompareTo("cat")}");

string[] names = ["banana", "Cherry", "apple", "Banana"];
Console.WriteLine($"Ordinal:           {Sorted(names, StringComparer.Ordinal)}");
Console.WriteLine($"InvariantCulture:  {Sorted(names, StringComparer.InvariantCulture)}");
Console.WriteLine($"OrdinalIgnoreCase: {Sorted(names, StringComparer.OrdinalIgnoreCase)}");

string[] romanian = ["zebră", "șarpe", "sac", "țânțar", "tren", "ac", "ăla"];
CultureInfo ro = CultureInfo.GetCultureInfo("ro-RO");

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine($"ro-RO:   {Sorted(romanian, StringComparer.Create(ro, ignoreCase: false))}");
Console.WriteLine($"Ordinal: {Sorted(romanian, StringComparer.Ordinal)}");

// sorts a copy of the array with the given comparer and joins it into one string
static string Sorted(string[] items, StringComparer comparer)
{
    string[] copy = new string[items.Length];
    Array.Copy(items, copy, items.Length);
    Array.Sort(copy, comparer);
    return string.Join(", ", copy);
}
