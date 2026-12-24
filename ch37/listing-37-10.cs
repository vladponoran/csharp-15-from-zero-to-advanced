// Listing 37.10: exceptions in async methods
Task<int> task = Catalog.PagesAsync("");                               // the exception does not come out here...
Console.WriteLine($"the call returned, the task is {task.Status}");
try
{
    await task;                                                // ...but here
}
catch (ArgumentException e)
{
    Console.WriteLine($"await threw {e.GetType().Name}");
}

try
{
    _ = Catalog.CheckedPagesAsync("");                                 // a check outside the async method throws at once
    Console.WriteLine("this line is never reached");
}
catch (ArgumentException e)
{
    Console.WriteLine($"the call threw {e.GetType().Name}");
}

try
{
    await Catalog.ReportAsync("Emma");
}
catch (Exception e)
{
    Console.WriteLine(e);
}

static class Catalog
{
    public static async Task ReportAsync(string title) => Console.WriteLine(await SummaryAsync(title));

    public static async Task<string> SummaryAsync(string title)
    {
        await Task.Delay(10);
        return $"{title}: {await PagesAsync(title)}";
    }

    public static async Task<int> PagesAsync(string title)
    {
        ArgumentException.ThrowIfNullOrEmpty(title);               // inside the async method: goes into the task
        await Task.Delay(10);
        return title == "Dune" ? 412 : throw new IOException($"no page count for {title}");
    }

    public static Task<int> CheckedPagesAsync(string title)
    {
        ArgumentException.ThrowIfNullOrEmpty(title);               // an ordinary method: goes to the caller
        return PagesAsync(title);
    }
}
