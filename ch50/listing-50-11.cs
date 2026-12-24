// Listing 50.11: what is inside of a package
using System.IO.Compression;

using ZipArchive package = ZipFile.OpenRead(args[0]);
foreach (ZipArchiveEntry entry in package.Entries.OrderBy(e => e.FullName, StringComparer.Ordinal))
{
    Console.WriteLine(entry.FullName);
}

ZipArchiveEntry description = package.Entries.Single(e => e.FullName.EndsWith(".nuspec"));
using var reader = new StreamReader(description.Open());
Console.WriteLine();
Console.WriteLine(reader.ReadToEnd());
