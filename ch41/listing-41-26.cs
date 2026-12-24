// Listing 41.26: the wrong encoding, and how to notice it
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
string folder = Directory.CreateDirectory("files-41-26").FullName;
string path = Path.Combine(folder, "text.txt"), text = "Café, 5 €";

// Written as UTF-8, read as Latin-1: every byte is some character, so nothing fails
File.WriteAllText(path, text);
string garbled = File.ReadAllText(path, Encoding.Latin1);
Console.WriteLine($"UTF-8 read as Latin-1: {garbled.Length} characters instead of {text.Length}, begins with {garbled[..5]}");
Console.WriteLine($"repaired: {Encoding.UTF8.GetString(Encoding.Latin1.GetBytes(garbled))}");

// The other way round: the byte E9 alone is not valid in UTF-8
File.WriteAllText(path, "Café", Encoding.Latin1);
string damaged = File.ReadAllText(path);
Console.WriteLine($"Latin-1 read as UTF-8: {damaged}, the last character is U+{(int)damaged[^1]:X4}");
File.WriteAllText(path, damaged);
Console.WriteLine($"saved again: {Convert.ToHexString(File.ReadAllBytes(path))}");

// An encoding that refuses to guess
var strict = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
File.WriteAllText(path, "Café", Encoding.Latin1);
try
{
    File.ReadAllText(path, strict);
}
catch (DecoderFallbackException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
Encoding strictAscii = Encoding.GetEncoding("us-ascii", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
try
{
    File.WriteAllText(path, text, strictAscii);
}
catch (EncoderFallbackException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
Directory.Delete(folder, recursive: true);
