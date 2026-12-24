// Listing 41.30: formats and levels, compared
#:property Optimize=true
using System.Diagnostics;
using System.IO.Compression;
using System.Text;

string[] words = "the a reader book library loan returned late fine north south desk shelf author title year page and of in to".Split(' ');
var random = new Random(41);
var builder = new StringBuilder();
while (builder.Length < 2_000_000)
{
    builder.Append(words[random.Next(words.Length)]).Append(random.Next(20) == 0 ? ".\n" : " ").Append(random.Next(10) == 0 ? random.Next(3_000) : "");
}
byte[] text = Encoding.UTF8.GetBytes(builder.ToString()), noise = new byte[text.Length];
random.NextBytes(noise);

foreach (CompressionLevel level in new[] { CompressionLevel.Fastest, CompressionLevel.Optimal, CompressionLevel.SmallestSize })
{
    Console.WriteLine(level);
    Show("GZip", text, s => new GZipStream(s, level, leaveOpen: true), s => new GZipStream(s, CompressionMode.Decompress));
    Show("Brotli", text, s => new BrotliStream(s, level, leaveOpen: true), s => new BrotliStream(s, CompressionMode.Decompress));
    Show("Zstandard", text, s => new ZstandardStream(s, level, leaveOpen: true), s => new ZstandardStream(s, CompressionMode.Decompress));
}
Console.WriteLine("random bytes");
Show("GZip", noise, s => new GZipStream(s, CompressionLevel.Optimal, leaveOpen: true), s => new GZipStream(s, CompressionMode.Decompress));

static void Show(string name, byte[] data, Func<Stream, Stream> compress, Func<Stream, Stream> decompress)
{
    var packed = new MemoryStream();
    var watch = Stopwatch.StartNew();
    using (Stream stream = compress(packed))
    {
        stream.Write(data);
    }
    double packing = watch.Elapsed.TotalMilliseconds;

    packed.Position = 0;
    var unpacked = new MemoryStream();
    watch.Restart();
    using (Stream stream = decompress(packed))
    {
        stream.CopyTo(unpacked);
    }
    Console.WriteLine($"  {name,-10}{100.0 * packed.ToArray().Length / data.Length,6:0.0} %, packed in {packing,6:0} ms, unpacked in {watch.Elapsed.TotalMilliseconds,4:0} ms, "
        + $"same: {unpacked.ToArray().AsEnumerable().SequenceEqual(data)}");
}
