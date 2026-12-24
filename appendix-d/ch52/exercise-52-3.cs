// Exercise 52.3 (solution): the same results on .NET 10 and on .NET 11
#:property PublishAot=false
using System.Globalization;
using System.IO.Compression;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
double[] prices = [0.10, 2.20, 7.05];                       // read from an old file
decimal basket = 0;
foreach (double price in prices)
{
    basket += Math.Round((decimal)price, 2);                // a price has two decimals, so we say it
}
Console.WriteLine($"basket {basket:0.00}, exact change for 9.35: {basket == 9.35m}");

double brightness = 260;                                    // the display accepts 0 to 255
Console.WriteLine($"display {(byte)Math.Clamp(brightness, 0, 255)}");

string remarks = "";
Console.WriteLine(remarks.Length == 0 ? "no remarks today" : $"remarks: {Pack(remarks).Length} bytes");

static byte[] Pack(string text)
{
    var target = new MemoryStream();
    using (var gzip = new GZipStream(target, CompressionMode.Compress))
    {
        gzip.Write(Encoding.UTF8.GetBytes(text));
    }
    return target.ToArray();
}
