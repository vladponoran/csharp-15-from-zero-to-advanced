// Listing 41.20: who may open a file that is already open
string folder = Directory.CreateDirectory("files-41-20").FullName;
string path = Path.Combine(folder, "log.txt");
File.WriteAllText(path, "first line\n");

Console.WriteLine("open for reading, others may read (File.OpenRead):");
using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
{
    TryAll();
}
Console.WriteLine("open for writing, others may read (new StreamWriter):");
using (new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read))
{
    TryAll();
}
Console.WriteLine("open for writing, others may read and write:");
using (new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
{
    TryAll();
}
Console.WriteLine("open for reading, others may do everything:");
using (new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
{
    TryAll();
}
Directory.Delete(folder, recursive: true);

void TryAll()
{
    Try("  File.ReadAllText        ", () => File.ReadAllText(path));
    Try("  reader, share ReadWrite ", () => new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite).Dispose());
    Try("  File.AppendAllText      ", () => File.AppendAllText(path, "another line\n"));
}

static void Try(string what, Action action)
{
    try
    {
        action();
        Console.WriteLine($"{what} yes");
    }
    catch (IOException)
    {
        Console.WriteLine($"{what} no");
    }
}
