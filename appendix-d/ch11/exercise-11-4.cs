// Exercise 11.4 (solution): a Try method that the compiler understands
using System.Diagnostics.CodeAnalysis;

string?[] words = ["fig", null, "banana", "kiwi", null, "cherry"];
if (TryFindLongest(words, out string? longest))
{
    Console.WriteLine($"longest: {longest} ({longest.Length} letters)");     // no warning
}
string?[] empty = [null, null];
if (!TryFindLongest(empty, out string? missing))
{
    Console.WriteLine($"no words, missing is null: {missing is null}");
}

static bool TryFindLongest(string?[] items, [NotNullWhen(true)] out string? longest)
{
    longest = null;
    foreach (string? item in items)
    {
        if (item is not null && (longest is null || item.Length > longest.Length))
        {
            longest = item;                         // the first of equal lengths wins
        }
    }
    return longest is not null;
}
