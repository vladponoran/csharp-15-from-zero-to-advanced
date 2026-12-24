// Listing 31.14: a query does nothing until it is enumerated, and then it works one item at a time
int[] numbers = [3, 8, 5, 12];

IEnumerable<int> query = numbers
    .Where(n =>
    {
        Console.WriteLine($"  Where  tests  {n}");
        return n > 4;
    })
    .Select(n =>
    {
        Console.WriteLine($"  Select maps   {n}");
        return n * 10;
    });
Console.WriteLine("the query is defined; nothing has run");

foreach (int result in query)
{
    Console.WriteLine($"foreach receives {result}");
}

// The same pipeline, driven by hand: each MoveNext pulls one result through both stages
Console.WriteLine("by hand:");
using IEnumerator<int> e = query.GetEnumerator();
Console.WriteLine($"MoveNext: {e.MoveNext()}, Current: {e.Current}");
Console.WriteLine($"MoveNext: {e.MoveNext()}, Current: {e.Current}");
