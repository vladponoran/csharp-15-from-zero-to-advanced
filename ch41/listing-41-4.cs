// Listing 41.4: directories, and the ways of listing what is in them
string root = Directory.CreateDirectory("files-41-4").FullName;
Directory.CreateDirectory(Path.Combine(root, "2026", "autumn"));                   // creates the levels in between as well
Directory.CreateDirectory(Path.Combine(root, "2026", "autumn"));                   // already there: nothing happens
foreach (string name in new[] { "index.txt", "notes.TXT", "cover.png", "2026/emma.txt", "2026/autumn/kim.txt", "2026/autumn/kim.txt.bak" })
{
    File.WriteAllText(Path.Combine(root, name), name);
}
string hidden = Path.Combine(root, ".settings.txt");
File.WriteAllText(hidden, "");
if (OperatingSystem.IsWindows())
{
    File.SetAttributes(hidden, FileAttributes.Hidden);                             // elsewhere the dot is enough
}

Show("files", Directory.EnumerateFiles(root));
Show("*.txt", Directory.EnumerateFiles(root, "*.txt"));
Show("*.txt, all levels", Directory.EnumerateFiles(root, "*.txt", SearchOption.AllDirectories));
Show("the same, with options", Directory.EnumerateFiles(root, "*.txt", new EnumerationOptions { RecurseSubdirectories = true }));
Show("case-sensitive", Directory.EnumerateFiles(root, "*.txt", new EnumerationOptions { MatchCasing = MatchCasing.CaseSensitive }));
Show("directories", Directory.EnumerateDirectories(root, "*", SearchOption.AllDirectories));
Show("both kinds", Directory.EnumerateFileSystemEntries(Path.Combine(root, "2026")));

try
{
    Directory.Delete(root);
}
catch (IOException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
Directory.Delete(root, recursive: true);                                           // with everything in it, and without a recycle bin
Console.WriteLine($"still there: {Directory.Exists(root)}");

void Show(string title, IEnumerable<string> entries) => Console.WriteLine($"{title + ":",-24}"
    + string.Join(", ", entries.Select(e => Path.GetRelativePath(root, e).Replace('\\', '/')).Order(StringComparer.Ordinal)));
