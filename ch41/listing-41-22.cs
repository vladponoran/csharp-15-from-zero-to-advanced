// Listing 41.22: a stream around a stream, and a copy that reports and can be stopped
string folder = Directory.CreateDirectory("files-41-22").FullName;
string source = Path.Combine(folder, "film.bin"), target = Path.Combine(folder, "copy.bin");
await File.WriteAllBytesAsync(source, new byte[1_000_000]);

await CopyAsync(source, target, new Progressing(percent => Console.Write($"{percent}% ")));
Console.WriteLine($"copied {new FileInfo(target).Length} bytes");

File.Delete(target);
using var stop = new CancellationTokenSource();
try
{
    await CopyAsync(source, target, new Progressing(percent => { if (percent >= 40) { stop.Cancel(); } }), stop.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine($"stopped, the target exists: {File.Exists(target)}");
}
Directory.Delete(folder, recursive: true);

static async Task CopyAsync(string source, string target, IProgress<int> progress, CancellationToken token = default)
{
    string temporary = target + ".new";
    try
    {
        await using (var input = new FileStream(source, new FileStreamOptions { Options = FileOptions.Asynchronous }))
        await using (var output = new FileStream(temporary, new FileStreamOptions
        {
            Mode = FileMode.Create, Access = FileAccess.Write, Options = FileOptions.Asynchronous,
        }))
        {
            var counted = new CountingStream(input, read => progress.Report((int)(100 * read / input.Length)));
            await counted.CopyToAsync(output, bufferSize: 200_000, token);
        }
        File.Move(temporary, target, overwrite: true);             // after both files have been closed
    }
    catch
    {
        File.Delete(temporary);
        throw;
    }
}

sealed class Progressing(Action<int> action) : IProgress<int>
{
    public void Report(int percent) => action(percent);
}

// Passes everything on to the inner stream and counts what has been read.
sealed class CountingStream(Stream inner, Action<long> onRead) : Stream
{
    private long total;

    public override int Read(byte[] buffer, int offset, int count) => Count(inner.Read(buffer, offset, count));

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken token = default) =>
        Count(await inner.ReadAsync(buffer, token));

    private int Count(int read)
    {
        total += read;
        if (read > 0)
        {
            onRead(total);
        }
        return read;
    }

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => inner.Length;
    public override long Position { get => total; set => throw new NotSupportedException(); }
    public override void Flush() { }
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}
