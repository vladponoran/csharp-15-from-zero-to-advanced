// Listing 41.24: the same text in different encodings
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Encoding[] encodings = [Encoding.UTF8, Encoding.Unicode, Encoding.BigEndianUnicode, Encoding.UTF32, Encoding.Latin1, Encoding.ASCII];

foreach (string text in new[] { "A", "é", "ă", "€", "😀" })
{
    Console.WriteLine($"{text}  U+{Rune.GetRuneAt(text, 0).Value:X4}");
    foreach (Encoding encoding in encodings)
    {
        byte[] bytes = encoding.GetBytes(text);
        string back = encoding.GetString(bytes);
        Console.WriteLine($"   {encoding.WebName,-11} {Convert.ToHexString(bytes),-9} {(back == text ? "" : $"comes back as {back}")}");
    }
}

string book = string.Concat(Enumerable.Repeat("Ana reads. ", 1_000)), romanian = string.Concat(Enumerable.Repeat("Ana citește. ", 1_000));
Console.WriteLine($"English:  UTF-8 {Encoding.UTF8.GetByteCount(book)}, UTF-16 {Encoding.Unicode.GetByteCount(book)} bytes");
Console.WriteLine($"Romanian: UTF-8 {Encoding.UTF8.GetByteCount(romanian)}, UTF-16 {Encoding.Unicode.GetByteCount(romanian)} bytes");
