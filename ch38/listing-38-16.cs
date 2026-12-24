// Listing 38.16: an async iterator and its consumer, step by step
Console.WriteLine("calling the iterator");
IAsyncEnumerable<string> arrivals = ArriveAsync(3);
Console.WriteLine("the call has returned, nothing has happened yet");

await foreach (string book in arrivals)
{
    Console.WriteLine($"loop:     {book} begins");
    await Task.Delay(20);                                      // the iterator waits, too: one step at a time
    Console.WriteLine($"loop:     {book} ends");
    if (book == "book 2")
    {
        break;                                                 // the rest is never produced
    }
}
Console.WriteLine($"a second loop starts again: {string.Join(", ", await arrivals.ToListAsync())}");

static async IAsyncEnumerable<string> ArriveAsync(int count)
{
    Console.WriteLine("iterator: starts");
    try
    {
        for (int i = 1; i <= count; i++)
        {
            await Task.Delay(20);                              // await and yield return in the same method
            Console.WriteLine($"iterator: yields book {i}");
            yield return $"book {i}";
        }
        Console.WriteLine("iterator: nothing more to come");
    }
    finally
    {
        await Task.Delay(20);                                  // cleaning up may wait, too
        Console.WriteLine("iterator: cleaned up");
    }
}
