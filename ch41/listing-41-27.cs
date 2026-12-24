// Listing 41.27: files from an old Windows program, converted to UTF-8
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.WriteLine($"Encoding.Default: {Encoding.Default.WebName}");
try
{
    Encoding.GetEncoding(1250);
}
catch (NotSupportedException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message[..44]}...");
}
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);     // once, at the start of the program
Encoding centralEuropean = Encoding.GetEncoding(1250), western = Encoding.GetEncoding(1252);

string folder = Directory.CreateDirectory("files-41-27").FullName;
string path = Path.Combine(folder, "old.txt");
File.WriteAllBytes(path, [0x8A, 0x74, 0x65, 0x66, 0x61, 0x6E, 0x20, 0xBA, 0x69, 0x20, 0x80]);

Console.WriteLine($"as 1250:  {File.ReadAllText(path, centralEuropean)}");
Console.WriteLine($"as 1252:  {File.ReadAllText(path, western)}");
Console.WriteLine($"Latin-1:  {File.ReadAllText(path, Encoding.Latin1).Count(char.IsControl)} control characters");

// The conversion: decode with the old encoding, encode with the new one, never more than a few KB in memory
string converted = Path.Combine(folder, "new.txt");
using (var reader = new StreamReader(path, centralEuropean))
using (var writer = new StreamWriter(converted))
{
    char[] block = new char[4_096];
    int read;
    while ((read = reader.Read(block, 0, block.Length)) > 0)
    {
        writer.Write(block, 0, read);
    }
}
Console.WriteLine($"as UTF-8: {File.ReadAllText(converted)}, {new FileInfo(path).Length} bytes became {new FileInfo(converted).Length}");
Directory.Delete(folder, recursive: true);
