// Listing 41.1: a path is a text, and Path takes it apart
string[] paths = ["books/2027/dune.txt", "books/archive.tar.gz", "books/README", "books/.settings", "books/2027/", "dune.txt"];

Console.WriteLine($"{"path",-21} {"directory",-13} {"file name",-17} {"without ext.",-13} extension");
foreach (string path in paths)
{
    Console.WriteLine($"{path,-21} {Quoted(Path.GetDirectoryName(path)),-13} {Quoted(Path.GetFileName(path)),-17} "
        + $"{Quoted(Path.GetFileNameWithoutExtension(path)),-13} {Quoted(Path.GetExtension(path))}");
}

Console.WriteLine($"ChangeExtension: {Path.ChangeExtension("dune.txt", ".bak")}, {Path.ChangeExtension("README", "md")}, "
    + $"{Path.ChangeExtension("archive.tar.gz", null)}");
Console.WriteLine($"does any of them exist? {paths.Any(Path.Exists)}");

static string Quoted(string? text) => $"'{text}'";
