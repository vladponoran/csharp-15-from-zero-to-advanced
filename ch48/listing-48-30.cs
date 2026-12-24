// Listing 48.30: what the debugger is told: the program reads its own debugging information
#:property PublishAot=false
#pragma checksum "fines.rules" "{8829d00f-11b8-4213-878b-770e8597ac16}" "BDC5E8953A8CC7758E348D129403B771DF12EF1EF7C164AAF2FCB9C1087737AB"
using System.Reflection.Metadata;
using System.Security.Cryptography;

decimal fine = 0;
#line 2 "fines.rules"
fine += 3 * 0.25m;
#line hidden
fine = Math.Round(fine, 2);                             // help code that nobody wants to step through
#line default
Console.WriteLine(FormattableString.Invariant($"the fine: {fine}"));

using FileStream file = File.OpenRead(Path.ChangeExtension(typeof(Program).Assembly.Location, ".pdb"));
using MetadataReaderProvider provider = MetadataReaderProvider.FromPortablePdbStream(file);
MetadataReader pdb = provider.GetMetadataReader();

foreach (Document document in pdb.Documents.Select(pdb.GetDocument))
{
    string path = pdb.GetString(document.Name);
    if (!path.EndsWith(".g.cs") && !path.EndsWith("Attributes.cs") && !path.EndsWith("Info.cs"))
    {
        bool same = SHA256.HashData(File.ReadAllBytes(path)).AsSpan().SequenceEqual(pdb.GetBlobBytes(document.Hash));
        Console.WriteLine($"{Path.GetFileName(path)}: the file still has the same checksum: {same}");
    }
}

MethodDebugInformation main = pdb.GetMethodDebugInformation(pdb.MethodDebugInformation.First());
foreach (SequencePoint point in main.GetSequencePoints().Take(4))
{
    string name = Path.GetFileName(pdb.GetString(pdb.GetDocument(point.Document).Name));
    Console.WriteLine($"IL {point.Offset,2}: {(point.IsHidden ? "hidden" : $"{name}, line {point.StartLine}, columns {point.StartColumn}-{point.EndColumn}")}");
}
