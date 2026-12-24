// Listing 41.21: many small steps, with and without a buffer
#:property Optimize=true
using System.Diagnostics;

string folder = Directory.CreateDirectory("files-41-21").FullName;
string path = Path.Combine(folder, "data.bin");
const int Size = 100_000;

Measure("WriteByte, no buffer     ", () => WriteBytes(bufferSize: 0));
Measure("WriteByte, buffer of 4 KB", () => WriteBytes(bufferSize: 4_096));
Measure("one array                ", () => File.WriteAllBytes(path, new byte[Size]));

Measure("ReadByte, no buffer      ", () => ReadBytes(bufferSize: 0));
Measure("ReadByte, buffer of 4 KB ", () => ReadBytes(bufferSize: 4_096));
Measure("blocks of 80 KB          ", () =>
{
    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 0);
    byte[] block = new byte[81_920];
    while (stream.Read(block, 0, block.Length) > 0) { }
});
Directory.Delete(folder, recursive: true);

void WriteBytes(int bufferSize)
{
    using var stream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize);
    for (int i = 0; i < Size; i++)
    {
        stream.WriteByte((byte)i);
    }
}

void ReadBytes(int bufferSize)
{
    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize);
    while (stream.ReadByte() >= 0) { }
}

static void Measure(string title, Action action)
{
    var watch = Stopwatch.StartNew();
    action();
    Console.WriteLine($"{title} {watch.Elapsed.TotalMilliseconds,7:0.0} ms");
}
