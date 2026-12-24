// Listing 21.15: stability, tuples, NaN and culture in sorting
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// 1. Array.Sort is not stable
Loan[] loans = new Loan[20];
for (int i = 0; i < loans.Length; i++)
    loans[i] = new Loan((char)('a' + i), i % 3);       // a0 b1 c2 d0 e1 ...
Loan[] copy = [.. loans];
Array.Sort(copy, new ByDays());
Console.WriteLine($"unstable: {Join(copy)}");

// stable: sort tuple keys (days, original position), and the loans along with them
(int Days, int Position)[] keys = new (int, int)[loans.Length];
for (int i = 0; i < loans.Length; i++) keys[i] = (loans[i].Days, i);
Loan[] stable = [.. loans];
Array.Sort(keys, stable);
Console.WriteLine($"stable:   {Join(stable)}");

// 2. tuples compare element by element
Console.WriteLine($"(1, \"b\") vs (1, \"a\"): {(1, "b").CompareTo((1, "a"))}, (2, 0) vs (1, 9): {(2, 0).CompareTo((1, 9))}");

// 3. NaN: the operators say "unordered", CompareTo puts it first
double[] values = [3.5, double.NaN, -1, double.NegativeInfinity, 0];
Array.Sort(values);
Console.WriteLine($"sorted doubles: {string.Join(" ", values)}");
Console.WriteLine($"NaN < -Infinity: {double.NaN < double.NegativeInfinity}, NaN.CompareTo(-Infinity): {double.NaN.CompareTo(double.NegativeInfinity)}");

// 4. strings: culture-aware or ordinal
string[] words = ["apple", "Banana", "cherry", "Apple", "éclair", "zebra"];
string[] ordinal = [.. words];
Array.Sort(ordinal, StringComparer.Ordinal);
Console.WriteLine($"ordinal:   {string.Join(" ", ordinal)}");
string[] invariant = [.. words];
Array.Sort(invariant, StringComparer.InvariantCulture);
Console.WriteLine($"invariant: {string.Join(" ", invariant)}");
Console.WriteLine($"default string.CompareTo(\"a\", \"B\"): {"a".CompareTo("B")}, CompareOrdinal: {string.CompareOrdinal("a", "B")}");

static string Join(Loan[] items)
{
    string text = "";
    foreach (Loan l in items) text += $"{l.Reader}{l.Days} ";
    return text;
}

readonly struct Loan(char reader, int days)
{
    public char Reader { get; } = reader;
    public int Days { get; } = days;
}

sealed class ByDays : IComparer<Loan>
{
    public int Compare(Loan x, Loan y) => x.Days.CompareTo(y.Days);
}
