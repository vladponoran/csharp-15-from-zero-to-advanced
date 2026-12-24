// Listing 38.4: stopping in good order: undo the unfinished, and do not stop halfway through the last step
foreach (int patience in new[] { 120, 230, 1_000 })
{
    var disk = new SortedSet<string> { "catalog.txt (old)" };
    using var source = new CancellationTokenSource();
    Task saving = SaveAsync(disk, source.Token);
    await Task.WhenAny(saving, Task.Delay(patience));
    source.Cancel();                                           // without effect if the work has ended
    try
    {
        await saving;
        Console.WriteLine($"request after {patience,4} ms: saved.    Disk: {string.Join(", ", disk)}");
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine($"request after {patience,4} ms: stopped.  Disk: {string.Join(", ", disk)}");
    }
}

static async Task SaveAsync(SortedSet<string> disk, CancellationToken token)
{
    disk.Add("catalog.tmp");
    try
    {
        await Task.Delay(200, token);                          // writing the new file: may be stopped at any time
        token.ThrowIfCancellationRequested();                  // the last chance
    }
    catch                                                      // whatever the reason: clean up, and pass it on
    {
        await DeleteAsync(disk, "catalog.tmp", CancellationToken.None);         // not with the canceled token
        throw;
    }

    await Task.Delay(100, CancellationToken.None);             // replacing the old file: from here on, no way back
    disk.Clear();
    disk.Add("catalog.txt (new)");
}

static async Task DeleteAsync(SortedSet<string> disk, string file, CancellationToken token)
{
    await Task.Delay(10, token);
    disk.Remove(file);
}
