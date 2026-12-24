// Listing 41.6: what can go wrong, and which exception says so
string folder = Directory.CreateDirectory("files-41-6").FullName;
string file = Path.Combine(folder, "dune.txt"), locked = Path.Combine(folder, "read-only.txt");
File.WriteAllText(file, "Dune");
File.WriteAllText(locked, "Emma");
File.SetAttributes(locked, FileAttributes.ReadOnly);

Try("a file that is not there", () => File.ReadAllText(Path.Combine(folder, "emma.txt")));
Try("a folder that is not there", () => File.WriteAllText(Path.Combine(folder, "2027", "emma.txt"), ""));
Try("a folder instead of a file", () => File.ReadAllText(folder));
Try("a file instead of a folder", () => Directory.GetFiles(file));
Try("a file that is read-only", () => File.WriteAllText(locked, ""));
Try("an empty path", () => File.ReadAllText(""));
Try("a file that somebody is using", () =>
{
    using FileStream user = File.OpenWrite(file);
    File.ReadAllText(file);
});

File.SetAttributes(locked, FileAttributes.Normal);
Directory.Delete(folder, recursive: true);

static void Try(string what, Action action)
{
    try
    {
        action();
        Console.WriteLine($"{what}: no exception");
    }
    catch (Exception e)
    {
        Console.WriteLine($"{what}:\n  {(e is IOException ? "IOException" : "other"),-11} {e.GetType().Name}: {e.Message}");
    }
}
