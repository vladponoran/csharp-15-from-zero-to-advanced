using System.Reflection;
using Barcodes;

foreach (string code in (string[])["9780441013593", "9780441013539", "978044101359"])
{
    Console.WriteLine($"{code}: {(Ean.IsValid(code) ? "valid" : "not valid")}");
}
Console.WriteLine($"completed: {Ean.Complete("978014143958")}");
Console.WriteLine($"public types: {string.Join(", ", typeof(Ean).Assembly.GetExportedTypes().Select(type => type.Name))}");
