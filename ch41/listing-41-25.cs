// Listing 41.25: the byte order mark: who writes it, who reads it, and who stumbles over it
using System.Text;

string folder = Directory.CreateDirectory("files-41-25").FullName;
string path = Path.Combine(folder, "text.txt");

File.WriteAllText(path, "Emma");
Show("WriteAllText(path, text)");
File.WriteAllText(path, "Emma", Encoding.UTF8);
Show("the same with Encoding.UTF8");
File.WriteAllText(path, "Emma", new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
Show("new UTF8Encoding(false)");
File.WriteAllText(path, "Emma", Encoding.Unicode);
Show("Encoding.Unicode");
File.WriteAllBytes(path, Encoding.Unicode.GetBytes("Emma"));
Show("GetBytes writes no mark");

// ReadAllText and StreamReader look for a mark at the beginning, and remove it. GetString does not.
File.WriteAllText(path, "Emma", Encoding.UTF8);
string careful = File.ReadAllText(path), careless = Encoding.UTF8.GetString(File.ReadAllBytes(path));
Console.WriteLine($"ReadAllText: {careful.Length} characters, GetString: {careless.Length}, the first one is U+{(int)careless[0]:X4}");
Console.WriteLine($"careless == \"Emma\": {careless == "Emma"}, StartsWith(\"E\", Ordinal): {careless.StartsWith("E", StringComparison.Ordinal)}");

// Which encoding was it? Known only after the first read
using (var reader = new StreamReader(path, Encoding.Latin1, detectEncodingFromByteOrderMarks: true))
{
    Console.Write($"before reading: {reader.CurrentEncoding.WebName}, ");
    reader.Peek();
    Console.WriteLine($"after: {reader.CurrentEncoding.WebName}");
}
Directory.Delete(folder, recursive: true);

void Show(string title) => Console.WriteLine($"{title,-28} {Convert.ToHexString(File.ReadAllBytes(path)),-21} "
    + $"read as {File.ReadAllText(path).Replace("\0", "\\0")}");
