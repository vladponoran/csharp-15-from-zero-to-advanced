// Listing 6.10: every escape sequence, and UTF-8 literals
using System.Text;
Console.OutputEncoding = Encoding.UTF8;

string escapes = "\'\"\\\0\a\b\e\f\n\r\t\v";
Console.Write("Codes:");
foreach (char c in escapes)
{
    Console.Write($" {(int)c}");
}
Console.WriteLine();

Console.WriteLine("\u0041 \x41 \U00000041 are all the letter A");
string fourDigits = "\x41BC";
string separate = "\x0041" + "BC";
Console.WriteLine($"\"\\x41BC\" has length {fourDigits.Length}, code U+{(int)fourDigits[0]:X4}");
Console.WriteLine($"\"\\x0041\" + \"BC\" = {separate}");

ReadOnlySpan<byte> utf8 = "Ș€"u8;
Console.Write($"\"Ș€\"u8 has {utf8.Length} bytes:");
foreach (byte b in utf8)
{
    Console.Write($" {b:X2}");
}
Console.WriteLine();
byte[] bytes = "café"u8.ToArray();
Console.WriteLine($"café: {bytes.Length} bytes, back to text: {Encoding.UTF8.GetString(bytes)}");
