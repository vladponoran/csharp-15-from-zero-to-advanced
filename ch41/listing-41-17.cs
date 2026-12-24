// Listing 41.17: one method for every kind of stream, and who closes what
using System.Text;

string folder = Directory.CreateDirectory("files-41-17").FullName;
string path = Path.Combine(folder, "loans.txt");

using (var file = File.Create(path))
{
    WriteReport(file);
}
var memory = new MemoryStream();                                   // a stream whose bytes are in an array
WriteReport(memory);
Console.WriteLine($"file: {new FileInfo(path).Length} bytes, memory: {memory.Length} bytes, "
    + $"equal: {File.ReadAllBytes(path).SequenceEqual(memory.ToArray())}");

Console.WriteLine($"lines from here on: {CountLines(memory, leaveOpen: true)}");    // the position is at the end
memory.Position = 0;
Console.WriteLine($"after going back:   {CountLines(memory, leaveOpen: true)}");
Console.WriteLine($"from the file:      {CountLines(File.OpenRead(path))}");
Console.WriteLine($"from a string:      {CountLines(new StringStream("Dune\nEmma\nKim", Encoding.UTF8))}");   // new in .NET 11

foreach (Stream stream in new Stream[] { new MemoryStream(), File.OpenRead(path), Stream.Null })
{
    using (stream)
    {
        Console.WriteLine($"{stream.GetType().Name,-13} read {stream.CanRead}, write {stream.CanWrite}, seek {stream.CanSeek}");
    }
}

// A writer closes the stream below it, unless it is told not to
var first = new MemoryStream();
new StreamWriter(first).Dispose();
var second = new MemoryStream();
new StreamWriter(second, leaveOpen: true).Dispose();
Console.WriteLine($"still open: {first.CanWrite}, with leaveOpen: {second.CanWrite}");
Directory.Delete(folder, recursive: true);

// The stream belongs to the caller, so this method leaves it open.
static void WriteReport(Stream target)
{
    using var writer = new StreamWriter(target, leaveOpen: true) { NewLine = "\n" };
    writer.WriteLine("Dune;Ana");
    writer.WriteLine("Emma;Ion");
}

// Takes the stream over and closes it, unless the caller still needs it.
static int CountLines(Stream source, bool leaveOpen = false)
{
    using var reader = new StreamReader(source, leaveOpen: leaveOpen);
    int lines = 0;
    while (reader.ReadLine() is not null)
    {
        lines++;
    }
    return lines;
}
