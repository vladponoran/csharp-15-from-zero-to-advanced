// Exercise 41.5: the diary, repaired
using System.IO.Compression;

string root = Directory.CreateDirectory("files-exercise-41-5").FullName;
var diary = new Diary(Path.Combine(root, "diary"));
diary.Save("monday", "Café with Ana.\nRain.\n");
diary.Save("monday", "Café.\n");                                   // shorter than before
Console.WriteLine($"loaded: {diary.Load("monday").Length} characters, lines: {diary.CountLines("monday")}");
diary.Save("tuesday", "one\r\ntwo\nthree");
Console.WriteLine($"lines with mixed ends: {diary.CountLines("tuesday")}");

string zip = Path.Combine(root, "backup.zip");
diary.BackUp(zip);
using (ZipArchive archive = ZipFile.OpenRead(zip))
{
    Console.WriteLine($"in the backup: {string.Join(", ", archive.Entries.Select(e => e.FullName).Order())}");
}
foreach (string name in new[] { "../secret", "", "a/b" })
{
    try
    {
        diary.Save(name, "");
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"'{name}': {e.Message}");
    }
}
Directory.Delete(root, recursive: true);

class Diary(string folder)
{
    public void Save(string name, string text)
    {
        string path = PathOf(name), temporary = path + ".new";
        Directory.CreateDirectory(folder);
        File.WriteAllText(temporary, text);                        // UTF-8, and the file is closed
        File.Move(temporary, path, overwrite: true);
    }

    public string Load(string name) => File.ReadAllText(PathOf(name));

    public int CountLines(string name) => File.ReadLines(PathOf(name)).Count();

    public void BackUp(string zip)
    {
        string temporary = zip + ".new";
        File.Delete(temporary);
        ZipFile.CreateFromDirectory(folder, temporary);
        File.Move(temporary, zip, overwrite: true);                // the old backup stays until the new one is complete
    }

    private string PathOf(string name)
    {
        if (name == "" || name.AsEnumerable().Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '_')))
        {
            throw new ArgumentException("only letters, digits, - and _ are allowed");
        }
        return Path.Combine(folder, name + ".txt");
    }
}
