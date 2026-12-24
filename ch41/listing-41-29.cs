// Listing 41.29: a compressing stream around another stream
using System.IO.Compression;

string folder = Directory.CreateDirectory("files-41-29").FullName;
string path = Path.Combine(folder, "log.txt"), packed = path + ".gz";
File.WriteAllLines(path, Enumerable.Range(1, 20_000).Select(n => $"reader {n % 977} borrowed book {n * 7 % 5_000}"));

using (FileStream source = File.OpenRead(path))
using (FileStream target = File.Create(packed))
using (var gzip = new GZipStream(target, CompressionLevel.Optimal))
{
    source.CopyTo(gzip);                                           // text goes in, compressed bytes go on to the file
}
long before = new FileInfo(path).Length, after = new FileInfo(packed).Length;
Console.WriteLine($"smaller than a third: {after * 3 < before}, the first bytes: {Convert.ToHexString(File.ReadAllBytes(packed)[..2])}");

// Reading line by line, without ever unpacking the file
using (var reader = new StreamReader(new GZipStream(File.OpenRead(packed), CompressionMode.Decompress)))
{
    Console.WriteLine($"first line: {reader.ReadLine()}");
}
using (var gzip = new GZipStream(File.OpenRead(packed), CompressionMode.Decompress))
{
    try
    {
        Console.WriteLine(gzip.Length);
    }
    catch (NotSupportedException)
    {
        Console.WriteLine($"no Length, and seek {gzip.CanSeek}");
    }
}

// Half of the file: the end is missing, and nobody says so
var half = new MemoryStream(File.ReadAllBytes(packed)[..((int)after / 2)]);
int lines = 0;
using (var reader = new StreamReader(new GZipStream(half, CompressionMode.Decompress)))
{
    while (reader.ReadLine() is not null)
    {
        lines++;
    }
}
Console.WriteLine($"half of the file: {(lines is > 5_000 and < 15_000 ? "about half of the lines" : lines)}, and no exception");

// Nothing is complete before the compressing stream has been closed
var memory = new MemoryStream();
var open = new GZipStream(memory, CompressionMode.Compress, leaveOpen: true);
open.Write(File.ReadAllBytes(path));
long early = memory.Length;
open.Dispose();
Console.WriteLine($"more after closing: {memory.Length > early}");

var empty = new MemoryStream();
new GZipStream(empty, CompressionMode.Compress, leaveOpen: true).Dispose();
Console.WriteLine($"nothing, compressed: {empty.Length} bytes");
Directory.Delete(folder, recursive: true);
