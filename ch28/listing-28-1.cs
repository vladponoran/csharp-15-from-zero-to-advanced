// Listing 28.1: walking a collection through IEnumerable<T> and IEnumerator<T>, by hand
using System.Collections;

List<string> list = ["Dune", "Emma", "Walden"];
IEnumerable<string> titles = list;                   // the only thing foreach needs: something to walk

IEnumerator<string> cursor = titles.GetEnumerator(); // a new cursor, placed before the first element
Console.WriteLine($"before MoveNext, Current is null: {cursor.Current is null}");
while (cursor.MoveNext())                            // advance; false when there is nothing left
{
    Console.WriteLine($"  Current: {cursor.Current}");
}
Console.WriteLine($"MoveNext at the end: {cursor.MoveNext()}, again: {cursor.MoveNext()}");
try
{
    object? current = ((IEnumerator)cursor).Current; // the non-generic Current checks the position
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"non-generic Current: {e.Message}");
}
cursor.Dispose();                                    // IEnumerator<T> is IDisposable

// An enumerable hands out as many independent cursors as you ask for.
IEnumerator<string> first = titles.GetEnumerator();
IEnumerator<string> second = titles.GetEnumerator();
first.MoveNext();
first.MoveNext();
second.MoveNext();
Console.WriteLine($"first is on {first.Current}, second is on {second.Current}");

// That is why two foreach loops over the same list can be nested.
foreach (string a in list)
{
    foreach (string b in list)
    {
        if (string.CompareOrdinal(a, b) < 0)
        {
            Console.Write($"{a}+{b}  ");
        }
    }
}
Console.WriteLine();
