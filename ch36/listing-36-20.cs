// Listing 36.20: nested AggregateExceptions, and Flatten
Task branch = Task.Run(() =>
{
    Task shelves = Task.Run(() => { throw new IOException("shelf list unreadable"); });
    Task loans = Task.Run(() => { throw new FormatException("loan 17 has no date"); });
    Task.WaitAll(shelves, loans);                              // throws inside the outer task
});
Task total = Task.Run(() => 0).ContinueWith(_ => { throw new TimeoutException("server did not answer"); });

try
{
    Task.WaitAll(branch, total);
}
catch (AggregateException e)
{
    Console.WriteLine("as caught:");
    Print(e, 1);
    Console.WriteLine("flattened:");
    Print(e.Flatten(), 1);
}

// Reading Result in a continuation adds a level for each link of the chain
Task<int> first = Task.Run(() => int.Parse("x"));
Task<int> second = first.ContinueWith(t => t.Result + 1);
Task<int> third = second.ContinueWith(t => t.Result * 2);
try
{
    Console.WriteLine(third.Result);
}
catch (AggregateException e)
{
    Console.WriteLine("a chain of three:");
    Print(e, 1);
    Console.WriteLine($"  GetBaseException: {e.GetBaseException().GetType().Name}");
}

static void Print(Exception e, int level)
{
    string text = e is AggregateException ? "" : $": {e.Message.Split('.')[0]}";
    Console.WriteLine($"{new string(' ', level * 2)}{e.GetType().Name}{text}");
    if (e is AggregateException several)
    {
        foreach (Exception inner in several.InnerExceptions)
        {
            Print(inner, level + 1);
        }
    }
}
