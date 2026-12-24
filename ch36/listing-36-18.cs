// Listing 36.18: one failed task, seen in five ways
Task<int> parse = Task.Run(() => ParsePages("four hundred"));

try                                                            // 1. Wait
{
    parse.Wait();
}
catch (AggregateException e)
{
    Console.WriteLine($"Wait:       {e.GetType().Name}: {e.Message}");
    Console.WriteLine($"            inside: {e.InnerException!.GetType().Name}, {e.InnerExceptions.Count} in all");
}

try                                                            // 2. Result
{
    Console.WriteLine(parse.Result);
}
catch (AggregateException e) when (e.InnerException is FormatException format)
{
    Console.WriteLine($"Result:     the filter found {format.GetType().Name}");
}

AggregateException? stored = parse.Exception;                  // 3. The property, without throwing
Console.WriteLine($"Exception:  {stored?.InnerException?.Message}");

Task<string> next = parse.ContinueWith(t => t.IsFaulted ? $"failed: {t.Exception!.InnerException!.GetType().Name}" : "fine");
Console.WriteLine($"In a continuation: {next.Result}");       // 4. The antecedent

try                                                            // 5. The original exception
{
    parse.GetAwaiter().GetResult();
}
catch (FormatException e)
{
    Console.WriteLine($"GetResult:  {e.GetType().Name}, the same object: {ReferenceEquals(e, stored!.InnerException)}");
}

static int ParsePages(string text) => int.Parse(text);
