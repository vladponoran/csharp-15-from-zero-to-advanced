// Exercise 46.2: a folder that disappears by itself
string path;
using (var folder = new TemporaryFolder("exercise-46-2"))
{
    path = folder.FullName;
    File.WriteAllText(folder.Combine("a.txt"), "Dune");
    Directory.CreateDirectory(folder.Combine("covers"));
    File.WriteAllText(folder.Combine(Path.Combine("covers", "b.txt")), "Emma");
    Console.WriteLine($"files: {Directory.GetFiles(path, "*", SearchOption.AllDirectories).Length}");
}
Console.WriteLine($"after the block: {Directory.Exists(path)}");

try
{
    using var folder = new TemporaryFolder("exercise-46-2");
    path = folder.FullName;
    throw new InvalidOperationException("something went wrong");
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.Message}, folder left: {Directory.Exists(path)}");
}

// Somebody still has a file open
var last = new TemporaryFolder("exercise-46-2");
using (FileStream open = File.Create(last.Combine("open.txt")))
{
    last.Dispose();
    Console.WriteLine($"with an open file: deleted: {last.IsDeleted}");
}
last.Dispose();                                                // a second attempt
last.Dispose();                                                // and one more does nothing
Console.WriteLine($"after closing it:  deleted: {last.IsDeleted}");
try
{
    last.Combine("late.txt");
}
catch (ObjectDisposedException)
{
    Console.WriteLine("too late");
}

// A new folder in the current one, with a name that nobody else uses. Deletes only what it has created itself
sealed class TemporaryFolder : IDisposable
{
    private readonly string path;
    private bool disposed;

    public TemporaryFolder(string prefix)
    {
        path = Path.Combine(Environment.CurrentDirectory, $"{prefix}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
    }

    public string FullName => path;

    public bool IsDeleted { get; private set; }

    public string Combine(string name)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        return Path.Combine(path, name);
    }

    public void Dispose()
    {
        disposed = true;
        if (IsDeleted)
        {
            return;
        }
        try
        {
            Directory.Delete(path, recursive: true);
            IsDeleted = true;
        }
        catch (DirectoryNotFoundException)
        {
            IsDeleted = true;                                  // somebody was faster
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Dispose does not throw: it often runs while another exception is on its way
        }
    }
}
