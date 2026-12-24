// Listing 41.16: the modes of opening a file, and moving around in it
using System.Text;

string folder = Directory.CreateDirectory("files-41-16").FullName;
string path = Path.Combine(folder, "text.txt"), missing = Path.Combine(folder, "missing.txt");

Console.WriteLine($"{"mode",-13} {"on ABCDEFGH, write xyz",-26} on a missing file");
foreach (FileMode mode in Enum.GetValues<FileMode>())
{
    File.WriteAllText(path, "ABCDEFGH");
    File.Delete(missing);
    Console.WriteLine($"{mode,-13} {Write(path, mode),-26} {Write(missing, mode)}");
}

// Position, Seek and SetLength
File.WriteAllText(path, "ABCDEFGH");
using (var stream = new FileStream(path, FileMode.Open, FileAccess.ReadWrite))
{
    stream.Position = 2;
    Console.Write($"at 2: {(char)stream.ReadByte()}, now at {stream.Position}; ");
    stream.Seek(-1, SeekOrigin.End);
    Console.WriteLine($"last: {(char)stream.ReadByte()}, and then {stream.ReadByte()}");
    stream.Position = 0;
    stream.WriteByte((byte)'*');                                   // replaces, never inserts
    stream.SetLength(4);                                           // cuts off the rest
    stream.Seek(2, SeekOrigin.End);
    stream.WriteByte((byte)'!');                                   // beyond the end: the gap is filled with zeros
}
Console.WriteLine($"now:  {File.ReadAllText(path).Replace('\0', '0')}");
Directory.Delete(folder, recursive: true);

static string Write(string path, FileMode mode)
{
    try
    {
        using (var stream = new FileStream(path, mode, FileAccess.Write))
        {
            stream.Write(Encoding.ASCII.GetBytes("xyz"));
        }
        return File.ReadAllText(path);
    }
    catch (IOException e)
    {
        return e.GetType().Name;
    }
}
