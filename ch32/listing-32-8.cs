// Listing 32.8: SequenceEqual compares two sequences item by item
using System.Collections.Immutable;

// Arrays compare by reference; SequenceEqual compares their contents (SameContents of listing 10.2)
int[] original = [100, 2, 3];
int[] same = [100, 2, 3];
Console.WriteLine($"==: {original == same}, Equals: {original.Equals(same)}, SequenceEqual: {original.SequenceEqual(same)}");

// The two sequences may be of different types, as long as their items are of the same type
List<int> list = [100, 2, 3];
ImmutableArray<int> frozen = [100, 2, 3];
Console.WriteLine($"array and list: {original.SequenceEqual(list)}, array and immutable array: {original.SequenceEqual(frozen)}");

// Same items in another order, or one item more, are different sequences
Console.WriteLine($"another order: {original.SequenceEqual([3, 2, 100])}, one more: {original.SequenceEqual([100, 2, 3, 4])}");
// To ignore the order, compare sorted copies or sets
Console.WriteLine($"sorted copies: {original.Order().SequenceEqual(new[] { 3, 2, 100 }.Order())}");
Console.WriteLine($"as sets:       {original.ToHashSet().SetEquals([3, 2, 100, 100])}");

// A comparer decides what equal items are
string[] a = ["Dune", "Emma"];
string[] b = ["DUNE", "emma"];
Console.WriteLine($"ordinal: {a.SequenceEqual(b)}, ignoring case: {a.SequenceEqual(b, StringComparer.OrdinalIgnoreCase)}");

// A record with an array compares the array by reference; SequenceEqual can compare it by contents
var first = new Shelf("A", ["Dune", "Emma"]);
var second = new Shelf("A", ["Dune", "Emma"]);
Console.WriteLine($"records equal: {first == second}, same label and titles: {first.Label == second.Label && first.Titles.SequenceEqual(second.Titles)}");

// SequenceEqual stops at the first difference, so it works on an endless sequence that differs early
Console.WriteLine($"endless vs short: {Naturals().SequenceEqual([1, 2, 4])}");

static IEnumerable<int> Naturals()
{
    for (int n = 1; ; n++)
    {
        yield return n;
    }
}

record Shelf(string Label, string[] Titles);
