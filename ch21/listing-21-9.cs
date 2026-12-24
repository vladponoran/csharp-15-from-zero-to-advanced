// Listing 21.9: hash codes of built-in types, and how to combine them
Console.WriteLine($"int 42: {42.GetHashCode()}, int -1: {(-1).GetHashCode()}, bool true: {true.GetHashCode()}");
Console.WriteLine($"long 1: {1L.GetHashCode()}, long 2^32: {(1L << 32).GetHashCode()}   (a collision)");

string s1 = "Dune";
string s2 = new string(['D', 'u', 'n', 'e']);
Console.WriteLine($"\"Dune\": {s1.GetHashCode()}, again: {s2.GetHashCode()}   (changes from run to run)");
Console.WriteLine($"\"DUNE\" vs \"dune\": {"DUNE".GetHashCode() == "dune".GetHashCode()}, ignoring case: " +
    $"{"DUNE".GetHashCode(StringComparison.OrdinalIgnoreCase) == "dune".GetHashCode(StringComparison.OrdinalIgnoreCase)}");

Console.WriteLine($"XOR of (1, 2) and (2, 1):  {(1.GetHashCode() ^ 2.GetHashCode())} {(2.GetHashCode() ^ 1.GetHashCode())}");
Console.WriteLine($"XOR of (5, 5) and (7, 7):  {(5 ^ 5)} {(7 ^ 7)}");
Console.WriteLine($"Combine(1, 2) == Combine(2, 1): {HashCode.Combine(1, 2) == HashCode.Combine(2, 1)}");

int[] first = [1, 2, 3];
int[] second = [1, 2, 3];
Console.WriteLine($"two equal arrays, same hash code: {first.GetHashCode() == second.GetHashCode()}");
Console.WriteLine($"with HashCode.Add:                {HashOf(first) == HashOf(second)}");

Shelf shelf = new Shelf { Code = "A1" };
int bucketBefore = (shelf.GetHashCode() & 0x7FFFFFFF) % 1000;
shelf.Code = "B2";
int bucketAfter = (shelf.GetHashCode() & 0x7FFFFFFF) % 1000;
Console.WriteLine($"after changing the code, still in the same bucket (of 1000): {bucketBefore == bucketAfter}");

static int HashOf(int[] values)
{
    HashCode hash = new HashCode();
    foreach (int value in values) hash.Add(value);
    hash.Add(values.Length);
    return hash.ToHashCode();
}

class Shelf
{
    public string Code { get; set; } = "";
    public override bool Equals(object? obj) => obj is Shelf other && Code == other.Code;
    public override int GetHashCode() => Code.GetHashCode();
}
