// Exercise 46.5: the repaired class
using System.Buffers;
using System.Text;

string path = Path.Combine(Environment.CurrentDirectory, "exercise-46-5.txt");
var library = new Library();
using (var log = new LoanLog(library, path))
{
    library.Lend("Dune");
    library.Lend(new string('x', 3_000));                      // longer than any usual title
    library.Lend("Émile");
}
library.Lend("Emma");                                          // nobody writes it down any more
string[] lines = File.ReadAllLines(path);
Console.WriteLine($"{lines.Length} lines: {lines[0]}, {lines[1].Length} letters, {lines[2]}");
Console.WriteLine($"checksum of Dune: {LoanLog.Checksum("Dune")}, twice the same: {LoanLog.Checksum("Dune") == LoanLog.Checksum("Dune")}");
File.Delete(path);

class Library
{
    public event Action<string>? Lent;

    public void Lend(string title) => Lent?.Invoke(title);
}

sealed class LoanLog : IDisposable
{
    private readonly FileStream file;
    private readonly Library library;
    private bool disposed;

    public LoanLog(Library library, string path)
    {
        file = File.Create(path);
        this.library = library;
        library.Lent += Write;
    }

    private void Write(string title)
    {
        ObjectDisposedException.ThrowIf(disposed, this);
        byte[] buffer = ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetMaxByteCount(title.Length) + 1);
        try
        {
            int length = Encoding.UTF8.GetBytes(title, buffer);
            buffer[length++] = (byte)'\n';
            file.Write(buffer, 0, length);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    public static int Checksum(ReadOnlySpan<char> title)
    {
        int sum = 0;
        foreach (char c in title)
        {
            sum = sum * 31 + c;
        }
        return sum;
    }

    public void Dispose()
    {
        if (!disposed)
        {
            disposed = true;
            library.Lent -= Write;
            file.Dispose();
        }
    }
}
