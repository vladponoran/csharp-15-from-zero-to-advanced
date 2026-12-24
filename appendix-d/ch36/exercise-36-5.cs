// Exercise 36.5: running jobs with retries, and reporting what failed
int calls = 0;
Func<string>[] jobs =
[
    () => "prices",
    () => ++calls < 3 ? throw new IOException($"attempt {calls} failed") : "stock",       // succeeds the third time
    () => throw new IOException("printer offline"),
    () => throw new ArgumentException("no such report"),
];

try
{
    RunAll(jobs, attempts: 3);
}
catch (AggregateException e)
{
    Console.WriteLine($"caught: {e.InnerExceptions.Count} jobs failed");
    foreach (Exception inner in e.InnerExceptions)
    {
        Console.WriteLine($"  {inner.GetType().Name}: {inner.Message}");
    }
    Console.WriteLine($"flattened: {string.Join("; ", e.Flatten().InnerExceptions.Select(x => x.Message))}");
    try
    {
        e.Flatten().Handle(x => x is IOException);
    }
    catch (AggregateException rest)
    {
        Console.WriteLine($"not handled: {string.Join("; ", rest.InnerExceptions.Select(x => x.Message))}");
    }
}

static void RunAll(IEnumerable<Func<string>> jobs, int attempts)
{
    Task<string>[] tasks = jobs.Select(job => Task.Run(() => Retry(job, attempts))).ToArray();
    try
    {
        Task.WaitAll(tasks);
    }
    finally
    {
        Console.WriteLine($"done: {string.Join(", ", tasks.Where(t => t.IsCompletedSuccessfully).Select(t => t.Result))}");
    }
}

// An IOException is worth another attempt; anything else leaves at once
static T Retry<T>(Func<T> job, int attempts)
{
    var failures = new List<Exception>();
    while (failures.Count < attempts)
    {
        try
        {
            return job();
        }
        catch (IOException e)
        {
            failures.Add(e);
            Thread.Sleep(20 * failures.Count);
        }
    }
    throw new AggregateException($"gave up after {attempts} attempts", failures);
}
