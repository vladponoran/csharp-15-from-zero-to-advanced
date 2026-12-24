// Listing 26.7: changing a list while foreach walks over it
List<string> names = ["Ana", "", "Ion", "", "Maria"];

try
{
    foreach (string name in names)
    {
        if (name.Length == 0)
        {
            names.Remove(name);                      // changes the list during the loop
        }
    }
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
Console.WriteLine($"after the failed loop: [{string.Join(", ", names)}]");

try
{
    foreach (string name in names)
    {
        names[0] = "ANA";                            // even replacing an element counts as a change
    }
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"replacing an element:  {e.Message}");
}

names = ["Ana", "", "Ion", "", "Maria"];
foreach (string name in names.ToArray())             // fix 1: walk over a copy
{
    if (name.Length == 0)
    {
        names.Remove(name);
    }
}
Console.WriteLine($"fix 1, a copy:         [{string.Join(", ", names)}]");

names = ["Ana", "", "Ion", "", "Maria"];
for (int i = names.Count - 1; i >= 0; i--)           // fix 2: a for loop, backwards
{
    if (names[i].Length == 0)
    {
        names.RemoveAt(i);
    }
}
Console.WriteLine($"fix 2, backwards:      [{string.Join(", ", names)}]");

names = ["Ana", "", "Ion", "", "Maria"];
int kept = 0;
for (int i = 0; i < names.Count; i++)                // fix 3: compact in place, then cut once
{
    if (names[i].Length != 0)
    {
        names[kept++] = names[i];
    }
}
names.RemoveRange(kept, names.Count - kept);
Console.WriteLine($"fix 3, compact:        [{string.Join(", ", names)}]");

names = ["Ana", "", "", "Ion", "Maria"];             // two empty strings, one after the other
for (int i = 0; i < names.Count; i++)                // the classic bug: a forward loop skips elements
{
    if (names[i].Length == 0)
    {
        names.RemoveAt(i);
    }
}
Console.WriteLine($"forward loop:          [{string.Join(", ", names)}]");
