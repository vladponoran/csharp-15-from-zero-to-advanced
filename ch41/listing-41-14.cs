// Listing 41.14: a file is a sequence of bytes
string folder = Directory.CreateDirectory("files-41-14").FullName;
string path = Path.Combine(folder, "bytes.dat");

File.WriteAllText(path, "Dune 1965\n");
Console.WriteLine($"text:   {Hex(File.ReadAllBytes(path))}");
File.WriteAllBytes(path, [68, 117, 110, 101]);
Console.WriteLine($"bytes:  {File.ReadAllText(path)}");
File.WriteAllBytes(path, BitConverter.GetBytes(1965));             // the four bytes of an int, not four digits
Console.WriteLine($"number: {Hex(File.ReadAllBytes(path))}");

// The loop behind every copy, checksum and search: fill a buffer, use what is in it, until Read returns 0
File.WriteAllBytes(path, [.. Enumerable.Range(0, 10_000).Select(n => (byte)n)]);
byte[] buffer = new byte[4_096];
long sum = 0;
using (Stream stream = File.OpenRead(path))
{
    int read;
    while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
    {
        Console.WriteLine($"  Read returned {read}, the position is now {stream.Position} of {stream.Length}");
        for (int i = 0; i < read; i++)                             // not buffer.Length: the rest is left over from before
        {
            sum += buffer[i];
        }
    }
}
Console.WriteLine($"sum {sum}, check {File.ReadAllBytes(path).Sum(b => (long)b)}");
Directory.Delete(folder, recursive: true);

static string Hex(byte[] bytes) => string.Join(" ", bytes.Select(b => b.ToString("X2")));
