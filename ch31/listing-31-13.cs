// Listing 31.13: sorting strings depends on the comparer; items that cannot be compared; the two Reverse methods
using System.Globalization;

string[] words = ["zebra", "Apple", "apple", "Ångström", "banana", "Zebra"];

// Without a comparer, strings are compared with the rules of the current culture
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.WriteLine($"invariant culture: {string.Join(" ", words.Order())}");
CultureInfo.CurrentCulture = new CultureInfo("sv-SE");
Console.WriteLine($"Swedish culture:   {string.Join(" ", words.Order())}");
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// With a comparer, the order is the comparer's, whatever the culture
Console.WriteLine($"Ordinal:           {string.Join(" ", words.Order(StringComparer.Ordinal))}");
Console.WriteLine($"OrdinalIgnoreCase: {string.Join(" ", words.Order(StringComparer.OrdinalIgnoreCase))}");

// A type without IComparable cannot be sorted by default; the error appears when the query runs
Point[] points = [new(2, 1), new(1, 5)];
var byDefault = points.Order();                                    // no error yet
try
{
    Console.WriteLine(string.Join(" ", byDefault));
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
    Console.WriteLine($"  inner: {e.InnerException?.GetType().Name}: {e.InnerException?.Message}");
}
Console.WriteLine($"with a key:        {string.Join(" ", points.OrderBy(p => p.X))}");

// Reverse: List<T> has its own method, which reverses the list in place and returns nothing;
// for other sequences, LINQ's Reverse returns a new, reversed sequence and leaves the source alone
List<int> list = [1, 2, 3];
list.Reverse();                                                     // the list's method
Console.WriteLine($"list after list.Reverse():     {string.Join(" ", list)}");
int[] array = [1, 2, 3];
array.Reverse();                                                    // LINQ: the result is thrown away
Console.WriteLine($"array after array.Reverse():   {string.Join(" ", array)}");
Console.WriteLine($"array.Reverse() as a sequence: {string.Join(" ", array.Reverse())}");
IEnumerable<int> seen = list;
Console.WriteLine($"the list seen as IEnumerable:  {string.Join(" ", seen.Reverse())}, list: {string.Join(" ", list)}");

record Point(int X, int Y);
