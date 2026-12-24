// Listing 41.11: text files without blocking a thread
string folder = Directory.CreateDirectory("files-41-11").FullName;
string[] branches = ["North", "South", "East"];

// Three files at the same time
await Task.WhenAll(branches.Select(name => WriteAsync(name, books: name.Length * 100)));
string[] texts = await Task.WhenAll(branches.Select(name => File.ReadAllTextAsync(PathOf(name))));
Console.WriteLine(string.Join(", ", branches.Zip(texts, (name, text) => $"{name}: {text.Length} characters")));

// Line by line, as an async stream, with a token
using var stop = new CancellationTokenSource();
int count = 0;
try
{
    await foreach (string line in File.ReadLinesAsync(PathOf("North"), stop.Token))
    {
        if (++count == 100)
        {
            stop.Cancel();
        }
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine($"canceled after {count} lines");
}

// The same with a reader of our own
using (var reader = new StreamReader(PathOf("South")))
{
    int lines = 0;
    while (await reader.ReadLineAsync() is not null)
    {
        lines++;
    }
    Console.WriteLine($"South has {lines} lines");
}
Directory.Delete(folder, recursive: true);

string PathOf(string name) => Path.Combine(folder, name + ".txt");

async Task WriteAsync(string name, int books)
{
    await using var writer = new StreamWriter(PathOf(name)) { NewLine = "\n" };
    for (int n = 1; n <= books; n++)
    {
        await writer.WriteLineAsync($"{name}-{n:0000}");
    }
}                                                                  // DisposeAsync writes the rest, without blocking
