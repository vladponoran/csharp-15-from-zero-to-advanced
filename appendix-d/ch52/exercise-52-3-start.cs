// Exercise 52.3: a small shop that was written for .NET 10
#:property PublishAot=false
using System.Globalization;
using System.IO.Compression;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
double[] prices = [0.10, 2.20, 7.05];                       // read from an old file
decimal basket = 0;
foreach (double price in prices)
{
    basket += (decimal)price;
}
Console.WriteLine($"basket {basket}, exact change for 9.35: {basket == 9.35m}");

double brightness = 260;                                    // the display accepts 0 to 255
Console.WriteLine($"display {(byte)brightness}");

byte[] packed = Pack("");
Console.WriteLine(packed.Length == 0 ? "no remarks today" : $"remarks: {packed.Length} bytes");

static byte[] Pack(string text)
{
    var target = new MemoryStream();
    using (var gzip = new GZipStream(target, CompressionMode.Compress))
    {
        gzip.Write(Encoding.UTF8.GetBytes(text));
    }
    return target.ToArray();
}
