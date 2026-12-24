// Listing 32.2: ElementAt, indices from the end, and how far each element operator reads
string[] titles = ["Dune", "Emma", "Kim", "Ulysses", "Beloved", "Ivanhoe"];

// ElementAt: the item at a position, counted from 0, or from the end with ^
Console.WriteLine($"ElementAt(2):          {titles.ElementAt(2)}");
Console.WriteLine($"ElementAt(^1):         {titles.ElementAt(^1)}");
Console.WriteLine($"ElementAtOrDefault(9): {titles.ElementAtOrDefault(9) ?? "null"}");
try
{
    Console.WriteLine(titles.ElementAt(9));
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"ElementAt(9): {e.GetType().Name}");
}

// How many items does each operator read? A source that counts its reads tells us.
int reads = 0;
IEnumerable<string> Counted()
{
    foreach (string title in titles)
    {
        reads++;
        yield return title;
    }
}
Measure("First(7 letters)", () => Counted().First(t => t.Length == 7));
Measure("Single(Kim)", () => Counted().Single(t => t == "Kim"));
Measure("Last()", () => Counted().Last());
Measure("ElementAt(3)", () => Counted().ElementAt(3));
Measure("ElementAt(^2)", () => Counted().ElementAt(^2));
try
{
    Measure("Single(7 letters)", () => Counted().Single(t => t.Length == 7));
}
catch (InvalidOperationException)
{
    Console.WriteLine($"{"Single(7 letters)",-18} threw after reading {reads}");
}

// On a list, Last and ElementAt use the indexer: there is nothing to count, and nothing to walk
List<string> list = [.. titles];
Console.WriteLine($"list.Last(): {list.Last()}, list.ElementAt(^2): {list.ElementAt(^2)}");

void Measure(string label, Func<string> query)
{
    reads = 0;
    string result = query();
    Console.WriteLine($"{label,-18} = {result,-8} read {reads} of {titles.Length}");
}
