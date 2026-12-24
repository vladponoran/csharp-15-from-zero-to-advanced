// Listing 26.1: creating a list and using it like an array
List<string> empty = new List<string>();                 // a constructor call
List<string> titles = ["Dune", "Emma", "Walden"];        // a collection expression (section 10.5)
List<string> more = new() { "Ulysses", "Beloved" };      // a collection initializer: calls Add twice
string[] fromShelf = ["Ivanhoe", "Persuasion"];
List<string> copy = new List<string>(fromShelf);         // copies the elements of the array
List<int> years = [with(capacity: 100), 1965, 1815];     // C# 15: arguments for the constructor

Console.WriteLine($"counts:      {empty.Count}, {titles.Count}, {more.Count}, {copy.Count}, {years.Count}");
Console.WriteLine($"capacity:    {years.Capacity}");

titles.Add("Middlemarch");                                // the list grows by one
titles[0] = "Dune Messiah";                               // the indexer reads and writes, like an array
Console.WriteLine($"first, last: {titles[0]}, {titles[^1]}");

List<string> middle = titles[1..^1];                     // a range copies part of the list into a new list
middle[0] = "(changed)";
Console.WriteLine($"range:       {string.Join(", ", middle)}");
Console.WriteLine($"original:    {string.Join(", ", titles)}");

foreach (string title in titles)
{
    Console.Write($"[{title}] ");
}
Console.WriteLine();

for (int i = 0; i < titles.Count; i++)                    // Count, not Length
{
    titles[i] = titles[i].ToUpperInvariant();
}
Console.WriteLine($"for loop:    {string.Join(", ", titles)}");

string[] back = titles.ToArray();                         // a new array with the same elements
Console.WriteLine($"ToArray:     {back.GetType().Name}, length {back.Length}");

try
{
    Console.WriteLine(titles[4]);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

Console.WriteLine($"params:      {CountWithZero(1965, 1815)}, {CountWithZero()}");
List<int> mine = [1, 2];
Console.WriteLine($"params list: {CountWithZero(mine)}, and mine now has {mine.Count} elements");

static int CountWithZero(params List<int> years)      // C# 13: a params collection
{
    years.Add(0);                                     // changes the list that it receives
    return years.Count;
}
