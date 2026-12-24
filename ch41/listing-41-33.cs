// Listing 41.33: a password, and the asynchronous methods (new in .NET 11 and .NET 10)
using System.IO.Compression;

string folder = Directory.CreateDirectory("files-41-33").FullName;
string zip = Path.Combine(folder, "members.zip");

await using (ZipArchive archive = await ZipFile.OpenAsync(zip, ZipArchiveMode.Create))
{
    ZipArchiveEntry entry = archive.CreateEntry("members.txt", "correct horse", ZipEncryptionMethod.Aes256);
    await using var writer = new StreamWriter(await entry.OpenAsync());
    await writer.WriteLineAsync("1;Ana");
}

await using (ZipArchive archive = await ZipFile.OpenReadAsync(zip))
{
    ZipArchiveEntry entry = archive.GetEntry("members.txt")!;      // the name can be read by everybody
    Console.WriteLine($"{entry.FullName}: encrypted {entry.IsEncrypted}, {entry.EncryptionMethod}");
    foreach (string? password in new[] { "correct horse", "wrong", null })
    {
        try
        {
            await using Stream stream = password is null ? await entry.OpenAsync() : await entry.OpenAsync(password);
            using var reader = new StreamReader(stream);
            Console.WriteLine($"  {password ?? "no password"}: {await reader.ReadLineAsync()}");
        }
        catch (Exception e)
        {
            Console.WriteLine($"  {password ?? "no password"}: {e.GetType().Name}: {e.Message}");
        }
    }
}
Directory.Delete(folder, recursive: true);
