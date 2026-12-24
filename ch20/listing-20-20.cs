// Listing 20.20: comparing tuples
var a = (Name: "Ana", Age: 30);
var b = (Title: "Ana", Count: 30);
Console.WriteLine($"a == b:         {a == b}   (names are ignored)");
Console.WriteLine($"a.Equals(b):    {a.Equals(b)}");
Console.WriteLine($"same hash code: {a.GetHashCode() == b.GetHashCode()}");

Console.WriteLine($"(1, 2L) == (1L, 2): {(1, 2L) == (1L, 2)}   (each pair converted)");
Console.WriteLine($"(1, 2).Equals((1L, 2)): {(1, 2).Equals((1L, 2))}   (different types)");

int? missing = null;
Console.WriteLine($"(1, missing) == (1, null): {(1, missing) == (1, null)}");

var withNaN = (double.NaN, 1);
Console.WriteLine($"(NaN, 1) == (NaN, 1): {withNaN == (double.NaN, 1)}, Equals: {withNaN.Equals((double.NaN, 1))}");

var nested = (1, (2, 3));
Console.WriteLine($"nested: {nested}, equal: {nested == (1, (2, 3))}");

int calls = 0;
bool equal = (Next(ref calls, 1), Next(ref calls, 2)) == (Next(ref calls, 9), Next(ref calls, 2));
Console.WriteLine($"equal: {equal}, operands evaluated: {calls}");

Tuple<int, int> old1 = Tuple.Create(1, 2);
Tuple<int, int> old2 = Tuple.Create(1, 2);
Console.WriteLine($"System.Tuple: == {old1 == old2}, Equals {old1.Equals(old2)}, printed {old1}");

static int Next(ref int counter, int value)
{
    counter++;
    return value;
}
