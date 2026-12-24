// Listing 41.9: a writer collects the text, and closing it writes the rest
string folder = Directory.CreateDirectory("files-41-9").FullName;
string path = Path.Combine(folder, "report.txt");

StreamWriter forgotten = new(path);                                // without using: a mistake
for (int n = 1; n <= 1_000; n++)
{
    forgotten.WriteLine($"line {n}");
}
Console.WriteLine($"without closing: {Length()} bytes in the file");
forgotten.Flush();
Console.WriteLine($"after Flush:     {Length()} bytes, last line: {LastLine()}");
forgotten.Close();

using (var writer = new StreamWriter(path))                        // replaces the old contents
{
    writer.NewLine = "\n";                                         // the same line end on every system
    writer.WriteLine("Loans on 2027-01-11");
    writer.Write("Dune");
    writer.Write(';');
    writer.WriteLine(14);
    Console.WriteLine($"inside using:    {Length()} bytes");
}                                                                  // Dispose: writes what is left, and closes the file
Console.WriteLine($"after using:     {Length()} bytes");

using (var writer = new StreamWriter(path, append: true))
{
    writer.WriteLine("Emma;7");
}

using (var reader = new StreamReader(path))
{
    Console.WriteLine($"title: {reader.ReadLine()}");
    while (reader.ReadLine() is string line)                       // null: the end of the file
    {
        Console.WriteLine($"loan:  {line.Split(';')[0]}");
    }
}
Directory.Delete(folder, recursive: true);

// Both read a file that is still open for writing (see listing 41.20)
long Length() => new FileInfo(path).Length;

string LastLine()
{
    using var reader = new StreamReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
    return reader.ReadToEnd().TrimEnd().Split('\n')[^1];
}
