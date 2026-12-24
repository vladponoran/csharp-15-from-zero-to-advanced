// Listing 46.9: a class that owns something
string folder = Directory.CreateDirectory("listing-46-9-files").FullName, path = Path.Combine(folder, "visits.txt");

var log = new VisitLog(path);
log.Add("Ana");
log.Add("Ion");
Console.WriteLine($"before Dispose: {new FileInfo(path).Length} bytes in the file");
log.Dispose();
log.Dispose();                                                 // a second time does nothing
Console.WriteLine($"after Dispose:  {File.ReadAllText(path).Length} characters in the file, {log.Count} visits");
try
{
    log.Add("Mara");
}
catch (ObjectDisposedException e)
{
    Console.WriteLine(e.Message.ReplaceLineEndings(" "));
}

// If the constructor fails, there is no object that somebody could close
try
{
    using var broken = new VisitLog(path, header: "");
}
catch (ArgumentException e)
{
    Console.WriteLine($"no log: {e.Message}");
}
File.Delete(path);                                             // possible only because nobody holds the file open
Directory.Delete(folder);

// Owns a file. Whoever creates a VisitLog has to dispose of it
sealed class VisitLog : IDisposable
{
    private readonly StreamWriter writer;
    private bool disposed;

    public VisitLog(string path, string header = "visits:")
    {
        writer = new StreamWriter(path) { NewLine = "\n" };
        try
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(header);
            writer.WriteLine(header);
        }
        catch
        {
            writer.Dispose();                                  // nobody else can do it
            throw;
        }
    }

    public int Count { get; private set; }                     // works after Dispose too: it needs no file

    public void Add(string visitor)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        writer.WriteLine(visitor);
        Count++;
    }

    public void Dispose()
    {
        if (!disposed)
        {
            disposed = true;
            writer.Dispose();                                  // passes the end on to what it owns
        }
    }
}
