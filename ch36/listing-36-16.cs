// Listing 36.16: one continuation for success, one for failure
foreach (string text in new[] { "1965", "MCMLXV" })
{
    Task<int> parse = Task.Run(() => int.Parse(text));
    Task success = parse.ContinueWith(t => Console.WriteLine($"  success: {t.Result}"),
                                      TaskContinuationOptions.OnlyOnRanToCompletion);
    Task failure = parse.ContinueWith(t => Console.WriteLine($"  failure: {t.Exception!.InnerException!.Message}"),
                                      TaskContinuationOptions.OnlyOnFaulted);
    Console.WriteLine($"{text}:");
    try
    {
        Task.WaitAll(success, failure);
    }
    catch (AggregateException e)
    {
        Console.WriteLine($"  WaitAll: {e.InnerException!.GetType().Name}");
    }
    Console.WriteLine($"  success is {success.Status}, failure is {failure.Status}");
}
