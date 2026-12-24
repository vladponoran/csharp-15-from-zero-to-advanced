// Listing 52.12: the same lines on two versions of .NET
#:property PublishAot=false
using System.Globalization;
using System.IO.Compression;
using System.Runtime.InteropServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
double price = 1.23;
const double Price = 1.23;
double measured = 655.925;
double light = 300;
double cold = -5.5;

Console.WriteLine(RuntimeInformation.FrameworkDescription);
Console.WriteLine($"(decimal)price            {(decimal)price}");
Console.WriteLine($"(decimal)Price, constant  {(decimal)Price}");
Console.WriteLine($"(decimal)price == 1.23m   {(decimal)price == 1.23m}");
Console.WriteLine($"Math.Round(measured, 2)   {Math.Round(measured, 2, MidpointRounding.AwayFromZero)}");
Console.WriteLine($"(byte)light, (byte)cold   {(byte)light}, {(byte)cold}");
Console.WriteLine($"nothing, compressed       {Compressed([])} bytes");

static long Compressed(byte[] data)
{
    var target = new MemoryStream();
    using (var gzip = new GZipStream(target, CompressionMode.Compress, leaveOpen: true))
    {
        gzip.Write(data);
    }
    return target.Length;
}
