// Listing 41.32: an archive built entry by entry, and entries that must not be trusted
using System.IO.Compression;
using System.Text;

string folder = Directory.CreateDirectory("files-41-32").FullName;
string zip = Path.Combine(folder, "upload.zip"), target = Path.Combine(folder, "uploads");

using (ZipArchive archive = ZipFile.Open(zip, ZipArchiveMode.Create))
{
    AddText(archive, "books/dune.txt", "Dune");                    // no file is needed for an entry
    AddText(archive, "../secret.txt", "I do not belong here");
}
using (ZipArchive archive = ZipFile.Open(zip, ZipArchiveMode.Update))
{
    AddText(archive, "books/emma.txt", "Emma");
    archive.GetEntry("books/dune.txt")!.Delete();
}
try
{
    ZipFile.ExtractToDirectory(zip, target);
}
catch (IOException e)
{
    Console.WriteLine($"ExtractToDirectory: {e.GetType().Name}: {e.Message}");
}

// A loop of our own has to check the names and the sizes by itself
Directory.CreateDirectory(target);
using (ZipArchive archive = ZipFile.OpenRead(zip))
{
    foreach (ZipArchiveEntry entry in archive.Entries)
    {
        string full = Path.GetFullPath(Path.Combine(target, entry.FullName));
        string relative = Path.GetRelativePath(target, full);
        bool inside = relative is not ("." or "..") && !relative.StartsWith(".." + Path.DirectorySeparatorChar) && !Path.IsPathRooted(relative);
        Console.WriteLine($"  {entry.FullName}: {(inside ? "accepted" : "refused")}");
        if (inside && entry.Name != "" && entry.Length <= 1_000_000)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(full)!);
            entry.ExtractToFile(full, overwrite: true);
        }
    }
}

// One wrong bit is noticed when the entry is read (since .NET 11)
byte[] bytes = File.ReadAllBytes(zip);
int position = Encoding.Latin1.GetString(bytes).IndexOf("books/emma.txt", StringComparison.Ordinal) + "books/emma.txt".Length;
bytes[position + 2] ^= 1;
using (var archive = new ZipArchive(new MemoryStream(bytes)))
{
    try
    {
        using var reader = new StreamReader(archive.GetEntry("books/emma.txt")!.Open());
        Console.WriteLine($"damaged: {reader.ReadToEnd()}");
    }
    catch (InvalidDataException e)
    {
        Console.WriteLine($"damaged: {e.GetType().Name}: {e.Message}");
    }
}
Directory.Delete(folder, recursive: true);

static void AddText(ZipArchive archive, string name, string text)
{
    using var writer = new StreamWriter(archive.CreateEntry(name).Open());
    writer.Write(text);
}
