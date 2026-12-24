// Listing 41.5: walking a tree of folders, with recursion and with a stack
string root = Directory.CreateDirectory("files-41-5").FullName;
foreach (var (name, size) in new[] { ("readme.txt", 120), ("novels/dune.txt", 4_000), ("novels/emma.txt", 3_000),
                                     ("novels/covers/dune.png", 90_000), ("maps/europe.png", 250_000) })
{
    string path = Path.Combine(root, name);
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllBytes(path, new byte[size]);
}
Directory.CreateDirectory(Path.Combine(root, "empty"));

long total = Print(new DirectoryInfo(root), 0);
Console.WriteLine($"total:    {total}");
Console.WriteLine($"by stack: {Files(root).Sum(file => new FileInfo(file).Length)}");
Console.WriteLine($"in one:   {new DirectoryInfo(root).EnumerateFiles("*", SearchOption.AllDirectories).Sum(file => file.Length)}");
Directory.Delete(root, recursive: true);

// The size of a folder is that of its files plus that of its folders: the definition is recursive, and so is the method. Links to folders are not followed.
static long Print(DirectoryInfo folder, int depth)
{
    long size = folder.EnumerateFiles().Sum(file => file.Length);
    Console.WriteLine($"{new string(' ', 2 * depth)}{folder.Name}/  {size} in files of its own");
    foreach (DirectoryInfo child in folder.EnumerateDirectories().Where(d => d.LinkTarget is null).OrderBy(d => d.Name, StringComparer.Ordinal))
    {
        size += Print(child, depth + 1);
    }
    return size;
}

// The same walk without recursion. A folder that may not be read is skipped.
static IEnumerable<string> Files(string root)
{
    var waiting = new Stack<DirectoryInfo>([new DirectoryInfo(root)]);
    while (waiting.TryPop(out DirectoryInfo? folder))
    {
        FileSystemInfo[] entries;
        try
        {
            entries = folder.GetFileSystemInfos();
        }
        catch (Exception e) when (e is UnauthorizedAccessException or DirectoryNotFoundException)
        {
            continue;                                              // locked, or deleted in the meantime
        }
        foreach (FileSystemInfo entry in entries)
        {
            if (entry is DirectoryInfo child && child.LinkTarget is null)
            {
                waiting.Push(child);
            }
            else if (entry is FileInfo)
            {
                yield return entry.FullName;
            }
        }
    }
}
