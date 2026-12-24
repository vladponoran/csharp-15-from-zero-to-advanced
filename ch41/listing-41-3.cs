// Listing 41.3: one file: create, look, copy, move, delete
string folder = Directory.CreateDirectory("files-41-3").FullName;
string dune = Path.Combine(folder, "dune.txt"), copy = Path.Combine(folder, "copy.txt");

File.WriteAllText(dune, "Dune, 1965");
Console.WriteLine($"exists: {File.Exists(dune)}, as a directory: {Directory.Exists(dune)}, length: {new FileInfo(dune).Length}");

File.Copy(dune, copy);
Try("copy again", () => File.Copy(dune, copy));
Try("copy again, overwrite", () => File.Copy(dune, copy, overwrite: true));
Try("move onto the copy", () => File.Move(dune, copy));
Try("move, overwrite", () => File.Move(dune, copy, overwrite: true));
Console.WriteLine($"after the move: {string.Join(", ", Directory.GetFiles(folder).Select(Path.GetFileName))}");

Try("delete", () => File.Delete(copy));
Try("delete once more", () => File.Delete(copy));
Try("delete in a folder that is not there", () => File.Delete(Path.Combine(folder, "2027", "dune.txt")));

// A FileInfo keeps what it saw first
var info = new FileInfo(dune);
Console.WriteLine($"info: exists {info.Exists}");
File.WriteAllText(dune, "Dune, 1965");
Console.Write($"info: exists {info.Exists}");
info.Refresh();
Console.WriteLine($", after Refresh {info.Exists}, length {info.Length}");

// Two names for one file (new in .NET 11)
string second = Path.Combine(folder, "second-name.txt");
File.CreateHardLink(second, dune);
File.AppendAllText(second, ", Herbert");
File.Delete(second);
Console.WriteLine($"through the first name: {File.ReadAllText(dune)}");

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
        Console.WriteLine($"{what}: {e.GetType().Name}: {e.Message}");
    }
}
