// Listing 6.13: extracting and transforming text
string path = "reports/2026/sales-november.csv";

int slash = path.LastIndexOf('/');
int dot = path.LastIndexOf('.');
string fileName = path.Substring(slash + 1);
string baseName = path[(slash + 1)..dot];
string extension = path[(dot + 1)..];
Console.WriteLine($"file: {fileName}, base: {baseName}, extension: {extension}");

Console.WriteLine("banana".Replace('a', 'o'));
Console.WriteLine("one, two, three".Replace(", ", " | "));
Console.WriteLine("Hello World".Remove(5));
Console.WriteLine("Hello World".Remove(5, 1).Insert(5, "_"));
Console.WriteLine($"[{"  padded  ".Trim()}] [{"  padded  ".TrimStart()}] [{"  padded  ".TrimEnd()}]");
Console.WriteLine($"[{"--==title==--".Trim('-', '=')}]");
Console.WriteLine($"[{"42".PadLeft(6)}] [{"42".PadLeft(6, '0')}] [{"42".PadRight(6, '.')}]");
Console.WriteLine($"{"Mixed Case".ToUpperInvariant()} {"Mixed Case".ToLowerInvariant()}");

string chained = "  Hello, World!  ".Trim().ToLowerInvariant().Replace("world", "C#");
Console.WriteLine(chained);
