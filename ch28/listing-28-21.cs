// Listing 28.21: a lazy sequence reads its source when it is walked, not when it is created
List<string> shelf = ["Dune", "Emma"];
IEnumerable<string> loud = Shout(shelf);                // nothing is read yet

shelf.Add("Walden");                                    // a change after the sequence was created
Console.WriteLine($"walk 1: {string.Join(" ", loud)}");
shelf.Remove("Dune");
Console.WriteLine($"walk 2: {string.Join(" ", loud)}");

try
{
    foreach (string title in loud)
    {
        Console.Write($"{title} ");
        shelf.Add("Persuasion");                        // changes the list that Shout is walking
    }
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"| {e.Message}");
}

// Errors arrive in the middle of the walk, after some elements have already been used.
string[] lines = ["12", "7", "x", "30"];
int total = 0;
try
{
    foreach (int number in Parse(lines))
    {
        total += number;
        Console.Write($"+{number} ");
    }
}
catch (FormatException e)
{
    Console.WriteLine($"| stopped with total {total}: {e.Message}");
}

static IEnumerable<string> Shout(List<string> titles)
{
    foreach (string title in titles)                    // the list's own enumerator checks for changes
    {
        yield return title.ToUpperInvariant();
    }
}

static IEnumerable<int> Parse(string[] lines)
{
    foreach (string line in lines)
    {
        yield return int.Parse(line);
    }
}
