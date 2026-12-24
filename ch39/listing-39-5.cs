// Listing 39.5: ordinary collections are damaged when several threads change them
const int Tasks = 4, Each = 100_000;

for (int attempt = 1; attempt <= 3; attempt++)
{
    var list = new List<int>();
    Console.WriteLine($"List:       {await FillAsync(list.Add)}, {list.Count} of {Tasks * Each} elements");
}
for (int attempt = 1; attempt <= 3; attempt++)
{
    var dictionary = new Dictionary<int, int>();
    Console.WriteLine($"Dictionary: {await FillAsync(n => dictionary[n] = n)}, {dictionary.Count} of {Tasks * Each} elements");
}

// Four tasks add different numbers; the answer tells how many of the tasks have failed, and why
static async Task<string> FillAsync(Action<int> add)
{
    Task[] tasks = [.. Enumerable.Range(0, Tasks).Select(t => Task.Run(() =>
    {
        for (int i = 0; i < Each; i++)
        {
            add(t * Each + i);
        }
    }))];
    await Task.WhenAll(tasks).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
    string[] failures = [.. tasks.Where(t => t.IsFaulted).Select(t => t.Exception!.InnerException!.GetType().Name)];
    return failures is [] ? "no exception" : $"{failures.Length} x {string.Join("/", failures.Distinct())}";
}
