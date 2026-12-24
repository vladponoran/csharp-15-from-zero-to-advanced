// Listing 36.19: WaitAll collects every failure, and Handle sorts them
string[] files = ["north.txt", "south.txt", "harbor.txt", "", "hill.txt"];

Console.WriteLine("all the failures are expected:");
Load(files[..3]);
Console.WriteLine("one is not:");
try
{
    Load(files);
}
catch (AggregateException e)
{
    Console.WriteLine($"  left for the caller: {e.InnerExceptions.Count}, {e.InnerException!.GetType().Name}");
}

static void Load(string[] files)
{
    Task<int>[] tasks = files.Select(file => Task.Run(() => CountLines(file))).ToArray();
    try
    {
        Task.WaitAll(tasks);
    }
    catch (AggregateException e)
    {
        Console.WriteLine($"  {e.InnerExceptions.Count} of {tasks.Length} tasks failed: {string.Join(", ", e.InnerExceptions.Select(x => x.GetType().Name))}");
        e.Handle(x =>
        {
            if (x is IOException)
            {
                Console.WriteLine($"  handled: {x.Message}");
                return true;                                   // dealt with
            }
            return false;                                      // goes on, in a new AggregateException
        });
    }
    finally
    {
        int lines = tasks.Where(t => t.IsCompletedSuccessfully).Sum(t => t.Result);
        Console.WriteLine($"  lines in the files that were read: {lines}");
    }
}

// Reading is simulated: the names decide what happens
static int CountLines(string file)
{
    ArgumentException.ThrowIfNullOrEmpty(file);
    Thread.Sleep(file.Length * 5);
    return file switch
    {
        "south.txt" => throw new FileNotFoundException("south.txt is missing"),
        "harbor.txt" => throw new IOException("harbor.txt is in use"),
        _ => file.Length * 100,
    };
}
