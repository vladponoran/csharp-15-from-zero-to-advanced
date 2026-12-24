using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;

namespace Library;

// The list of a supplier as a file: a text, or a text compressed with gzip, in any encoding.
public static class SupplierList
{
    // Opens the file at the first element, and closes it when the loop ends, however it ends.
    // A byte order mark in the file is stronger than the encoding given here.
    public static async IAsyncEnumerable<string> ReadLinesAsync(
        string path, Encoding? encoding = null, [EnumeratorCancellation] CancellationToken token = default)
    {
        await using var file = new FileStream(path, new FileStreamOptions { Options = FileOptions.Asynchronous });
        bool packed = Path.GetExtension(path).Equals(".gz", StringComparison.OrdinalIgnoreCase);
        await using Stream stream = packed ? new GZipStream(file, CompressionMode.Decompress) : file;
        using var reader = new StreamReader(stream, encoding ?? Encoding.UTF8);
        while (await reader.ReadLineAsync(token) is string line)
        {
            yield return line;
        }
    }
}
