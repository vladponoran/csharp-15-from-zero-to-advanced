// Listing 37.14: Task.WhenAll when some of the tasks fail
Task<int>[] reads = [ReadAsync("north", 60), ReadAsync("south", 40), ReadAsync("harbor", 20)];
Task<int[]> all = Task.WhenAll(reads);
try
{
    int[] lines = await all;
}
catch (IOException e)                                          // one exception, the first in the list
{
    Console.WriteLine($"await threw: {e.Message}");
    Console.WriteLine($"the task holds {all.Exception!.InnerExceptions.Count}: {string.Join("; ", all.Exception.InnerExceptions.Select(x => x.Message))}");
}
foreach (Task<int> read in reads)                              // every task has ended: look at each
{
    Console.WriteLine($"  {read.Status,-15} {(read.IsCompletedSuccessfully ? $"{await read} lines" : read.Exception!.InnerException!.Message)}");
}

// Without WhenAll, the first failure ends the method, and nobody looks at the second
Task<int> first = ReadAsync("south", 20);
Task<int> second = ReadAsync("harbor", 60);
try
{
    Console.WriteLine(await first + await second);
}
catch (IOException e)
{
    Console.WriteLine($"in turn: {e.Message}; the other task is {second.Status}");
}

// The exceptions of a WhenAll without results: here, in the order in which the tasks failed
Task noResults = Task.WhenAll(SaveAsync("slow", 60), SaveAsync("fast", 20));
await noResults.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);       // waits, and does not throw
Console.WriteLine($"without results: {string.Join("; ", noResults.Exception!.InnerExceptions.Select(x => x.Message))}");

static async Task<int> ReadAsync(string branch, int milliseconds)
{
    await Task.Delay(milliseconds);
    return branch == "north" ? 900 : throw new IOException($"{branch} does not answer");
}

static async Task SaveAsync(string name, int milliseconds)
{
    await Task.Delay(milliseconds);
    throw new IOException($"{name} disk is full");
}
