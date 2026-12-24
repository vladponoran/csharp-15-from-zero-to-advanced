// Listing 41.15: Read may return less than was asked for
byte[] data = [.. Enumerable.Range(1, 20).Select(n => (byte)n)];
byte[] buffer = new byte[8];

Stream slow = new SlowStream(new MemoryStream(data));
int read = slow.Read(buffer, 0, 8);
Console.WriteLine($"Read:        asked for 8, received {read}: {string.Join(" ", buffer)}");

slow.ReadExactly(buffer, 0, 8);                                    // calls Read until the buffer is full
Console.WriteLine($"ReadExactly: {string.Join(" ", buffer)}");

read = slow.ReadAtLeast(buffer, 4, throwOnEndOfStream: false);     // at least 4, and at most what fits
Console.WriteLine($"ReadAtLeast: {read}: {string.Join(" ", buffer.Take(read))}");
try
{
    slow.ReadExactly(buffer, 0, 8);
}
catch (EndOfStreamException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
Console.WriteLine($"at the end:  Read {slow.Read(buffer, 0, 8)}, ReadByte {slow.ReadByte()}");

// Delivers at most three bytes at a time, as a network connection may do.
class SlowStream(Stream inner) : Stream
{
    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

    public override int Read(byte[] buffer, int offset, int count) => inner.Read(buffer, offset, Math.Min(count, 3));

    public override void Flush() { }
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}
