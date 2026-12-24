// Exercise 41.3: a folder of old text files, converted to UTF-8
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
Encoding windows = Encoding.GetEncoding(1252);
string folder = Directory.CreateDirectory("files-exercise-41-3").FullName;
File.WriteAllText(Path.Combine(folder, "ascii.txt"), "plain text");
File.WriteAllText(Path.Combine(folder, "modern.txt"), "café, 5 €");
File.WriteAllText(Path.Combine(folder, "marked.txt"), "café, 5 €", Encoding.UTF8);
File.WriteAllText(Path.Combine(folder, "utf16.txt"), "café, 5 €", Encoding.Unicode);
File.WriteAllText(Path.Combine(folder, "windows.txt"), "café, 5 €", windows);
File.WriteAllText(Path.Combine(folder, "unlucky.txt"), "Ã©", windows);          // two characters that look like one in UTF-8

foreach (string path in Directory.GetFiles(folder, "*.txt").Order(StringComparer.Ordinal))
{
    long before = new FileInfo(path).Length;
    string found = Convert(path, windows);
    Console.WriteLine($"{Path.GetFileName(path),-12} {found,-17} {before,2} -> {new FileInfo(path).Length,2} bytes: {File.ReadAllText(path)}");
}
Console.WriteLine($"second time: {string.Join(", ", Directory.GetFiles(folder).Select(path => Convert(path, windows)).Distinct())}");
Directory.Delete(folder, recursive: true);

// Rewrites the file as UTF-8 without a mark, if it is something else. Returns what it was.
static string Convert(string path, Encoding old)
{
    var strict = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
    string text, found;
    try
    {
        using var reader = new StreamReader(path, strict);         // a mark is stronger than the encoding given here
        text = reader.ReadToEnd();
        found = reader.CurrentEncoding == strict ? "UTF-8" : $"{reader.CurrentEncoding.WebName} with mark";
    }
    catch (DecoderFallbackException)
    {
        text = File.ReadAllText(path, old);
        found = old.WebName;
    }
    if (found != "UTF-8")
    {
        string temporary = path + ".new";
        File.WriteAllText(temporary, text, strict);
        File.Move(temporary, path, overwrite: true);
    }
    return found;
}
