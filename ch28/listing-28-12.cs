// Listing 28.12: the object an iterator returns
IEnumerable<string> titles = Titles();

IEnumerator<string> first = titles.GetEnumerator();
IEnumerator<string> second = titles.GetEnumerator();
Console.WriteLine($"first walk reuses the object:  {ReferenceEquals(titles, first)}");
Console.WriteLine($"second walk gets a new object: {ReferenceEquals(titles, second)}");

Console.WriteLine($"Current before MoveNext: '{first.Current}'");
while (first.MoveNext())
{
    Console.Write($"{first.Current} ");
}
Console.WriteLine();
Console.WriteLine($"Current after the end:   '{first.Current}'");
Console.WriteLine($"MoveNext after the end:  {first.MoveNext()}");

second.MoveNext();
Console.WriteLine($"second is independent, on '{second.Current}'");
try
{
    second.Reset();
}
catch (NotSupportedException e)
{
    Console.WriteLine($"Reset: {e.GetType().Name}, {e.Message}");
}

static IEnumerable<string> Titles()
{
    yield return "Dune";
    yield return "Emma";
}
