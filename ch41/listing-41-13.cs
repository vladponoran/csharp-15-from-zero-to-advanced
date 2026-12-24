// Listing 41.13: replacing a file so that nobody ever sees half of it
string folder = Directory.CreateDirectory("files-41-13").FullName;
string path = Path.Combine(folder, "catalog.txt");
await File.WriteAllLinesAsync(path, ["Dune", "Emma", "Kim"]);

// A program that breaks down in the middle of saving
Console.WriteLine("in place:");
await TryAsync(() => WriteInPlaceAsync(path, Titles(failAt: 3)));
Console.WriteLine($"  the file contains: {string.Join(", ", File.ReadLines(path))}");

await File.WriteAllLinesAsync(path, ["Dune", "Emma", "Kim"]);
Console.WriteLine("by replacing:");
await TryAsync(() => ReplaceAsync(path, Titles(failAt: 3)));
Console.WriteLine($"  the file contains: {string.Join(", ", File.ReadLines(path))}");
await TryAsync(() => ReplaceAsync(path, Titles(failAt: 0)));
Console.WriteLine($"  the file contains: {string.Join(", ", File.ReadLines(path))}");
Console.WriteLine($"  files in the folder: {Directory.GetFiles(folder).Length}");
Directory.Delete(folder, recursive: true);

static async Task WriteInPlaceAsync(string path, IEnumerable<string> lines)
{
    await using var writer = new StreamWriter(path);               // from here on the old contents are gone
    foreach (string line in lines)
    {
        await writer.WriteLineAsync(line);
    }
}

static async Task ReplaceAsync(string path, IEnumerable<string> lines)
{
    string temporary = path + ".new";                              // in the same folder, hence on the same drive
    try
    {
        await WriteInPlaceAsync(temporary, lines);
        File.Move(temporary, path, overwrite: true);               // one step: before it the old file, after it the new one
    }
    catch
    {
        File.Delete(temporary);
        throw;
    }
}

static IEnumerable<string> Titles(int failAt)
{
    string[] titles = ["Dune", "Emma", "Kim", "Ulysses"];
    for (int i = 0; i < titles.Length; i++)
    {
        yield return i + 1 == failAt ? throw new InvalidOperationException("a bug") : titles[i];
    }
}

static async Task TryAsync(Func<Task> action)
{
    try
    {
        await action();
        Console.WriteLine("  saved");
    }
    catch (InvalidOperationException e)
    {
        Console.WriteLine($"  failed: {e.Message}");
    }
}
