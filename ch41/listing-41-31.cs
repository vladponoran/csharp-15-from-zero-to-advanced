// Listing 41.31: a folder becomes a ZIP file, and a folder again
using System.IO.Compression;

string folder = Directory.CreateDirectory("files-41-31").FullName;
string data = Path.Combine(folder, "data"), zip = Path.Combine(folder, "backup.zip"), restored = Path.Combine(folder, "restored");
Directory.CreateDirectory(Path.Combine(data, "novels"));
Directory.CreateDirectory(Path.Combine(data, "empty"));
File.WriteAllText(Path.Combine(data, "index.txt"), string.Concat(Enumerable.Repeat("Dune, Emma, Kim\n", 100)));
File.WriteAllText(Path.Combine(data, "novels", "dune.txt"), "Arrakis");

ZipFile.CreateFromDirectory(data, zip);
using (ZipArchive archive = ZipFile.OpenRead(zip))
{
    foreach (ZipArchiveEntry entry in archive.Entries.OrderBy(e => e.FullName, StringComparer.Ordinal))
    {
        Console.WriteLine($"{entry.FullName,-16} name '{entry.Name}', {entry.Length} bytes, compressed {entry.CompressedLength}");
    }
    using var reader = new StreamReader(archive.GetEntry("novels/dune.txt")!.Open());
    Console.WriteLine($"read from the archive: {reader.ReadToEnd()}");
}
Try("create again", () => ZipFile.CreateFromDirectory(data, zip));

ZipFile.ExtractToDirectory(zip, restored);
Console.WriteLine($"restored: {string.Join(", ", Directory.GetFileSystemEntries(restored, "*", SearchOption.AllDirectories)
    .Select(e => Path.GetRelativePath(restored, e).Replace('\\', '/')).Order(StringComparer.Ordinal))}");
Try("extract again", () => ZipFile.ExtractToDirectory(zip, restored));
Try("extract again, overwrite", () => ZipFile.ExtractToDirectory(zip, restored, overwriteFiles: true));
Directory.Delete(folder, recursive: true);

static void Try(string what, Action action)
{
    try
    {
        action();
        Console.WriteLine($"{what}: done");
    }
    catch (IOException e)
    {
        Console.WriteLine($"{what}: {e.GetType().Name}");
    }
}
