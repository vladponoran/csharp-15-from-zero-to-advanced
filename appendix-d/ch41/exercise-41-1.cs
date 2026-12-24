// Exercise 41.1: files with the same contents
string root = Directory.CreateDirectory("files-exercise-41-1").FullName;
foreach (var (name, text) in new[] { ("dune.txt", "Arrakis"), ("copy/dune-2.txt", "Arrakis"), ("emma.txt", "Donwell"), ("kim.txt", "Lahore, 1901"),
                                     ("copy/kim.txt", "Lahore, 1901"), ("copy/old/kim.bak", "Lahore, 1901"), ("empty-1.txt", ""), ("empty-2.txt", "") })
{
    string path = Path.Combine(root, name);
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, text);
}

int compared = 0;
foreach (List<string> group in FindDuplicates(root))
{
    Console.WriteLine(string.Join(" = ", group.Select(f => Path.GetRelativePath(root, f).Replace('\\', '/'))));
}
Console.WriteLine($"pairs of files compared: {compared}");
Directory.Delete(root, recursive: true);

IEnumerable<List<string>> FindDuplicates(string folder)
{
    var bySize = Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
        .Order(StringComparer.Ordinal)
        .GroupBy(file => new FileInfo(file).Length)                // costs almost nothing: no file is opened
        .Where(group => group.Count() > 1);
    foreach (var sameSize in bySize)
    {
        var groups = new List<List<string>>();
        foreach (string file in sameSize)
        {
            if (groups.Find(g => SameContents(g[0], file)) is List<string> found)
            {
                found.Add(file);
            }
            else
            {
                groups.Add([file]);
            }
        }
        foreach (List<string> group in groups.Where(g => g.Count > 1))
        {
            yield return group;
        }
    }
}

bool SameContents(string first, string second)
{
    compared++;
    using FileStream a = File.OpenRead(first), b = File.OpenRead(second);
    byte[] blockA = new byte[81_920], blockB = new byte[81_920];
    while (true)
    {
        int readA = a.ReadAtLeast(blockA, blockA.Length, throwOnEndOfStream: false);       // full blocks, except for the last
        int readB = b.ReadAtLeast(blockB, blockB.Length, throwOnEndOfStream: false);
        if (readA != readB || !blockA.Take(readA).SequenceEqual(blockB.Take(readB)))
        {
            return false;
        }
        if (readA < blockA.Length)
        {
            return true;
        }
    }
}
