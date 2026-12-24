// Listing 35.2: what a list pattern needs, and what it calls
using System.Collections.Immutable;

// A type of our own: a count, an int indexer and a Slice method are enough
var shelf = new Shelf(["Dune", "Emma", "Persuasion", "Ulysses"]);
string result = shelf switch
{
    [] => "empty",
    [var only] => $"only {only}",
    [var first, .., "Ulysses"] => $"from {first} to Ulysses",
    [var first, .. var middle, var last] => $"{first}, {middle.Count} more, {last}",
};
Console.WriteLine($"result: {result}");
Console.WriteLine($"calls:  {string.Join(" ", shelf.Calls)}");

shelf.Calls.Clear();
if (shelf is [_, .. var inside, _])
{
    Console.WriteLine($"inside: {string.Join(", ", inside.Titles)}");
}
Console.WriteLine($"calls:  {string.Join(" ", shelf.Calls)}");

// The slice has the type that the type's own slicing produces
ImmutableArray<int> frozen = [1, 2, 3, 4];
if (frozen is [_, .. var tail])
{
    Console.WriteLine($"ImmutableArray slice: {tail.GetType().Name} with {tail.Length} elements");
}
char[] letters = ['a', 'b', 'c'];
if (letters is [.. var start, 'c'])
{
    Console.WriteLine($"char[] slice: {start.GetType().Name} \"{new string(start)}\"");
}

// A pattern that tests only the length reads only Count
shelf.Calls.Clear();
Console.WriteLine($"at least two: {shelf is [_, _, ..]}, exactly five: {shelf is [_, _, _, _, _]}, calls: {string.Join(" ", shelf.Calls)}");

sealed class Shelf(List<string> titles)
{
    public List<string> Calls { get; } = [];
    public IReadOnlyList<string> Titles => titles;
    public int Count { get { Calls.Add("Count"); return titles.Count; } }
    public string this[int index] { get { Calls.Add($"[{index}]"); return titles[index]; } }
    public Shelf Slice(int start, int length)
    {
        Calls.Add($"Slice({start}, {length})");
        return new Shelf(titles.GetRange(start, length));
    }
}
