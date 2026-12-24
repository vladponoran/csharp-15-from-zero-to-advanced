using System.IO.Compression;

namespace Library;

// Copies of the data folder as ZIP files, one for each day. Nobody may write to the folder in the meantime.
public static class Backup
{
    public static async Task<string> CreateAsync(string data, string backups, DateOnly today)
    {
        Directory.CreateDirectory(backups);
        string path = Path.Combine(backups, $"library-{today:yyyy-MM-dd}.zip"), temporary = path + ".new";
        File.Delete(temporary);                                               // left over from a backup that broke down
        await ZipFile.CreateFromDirectoryAsync(data, temporary);
        File.Move(temporary, path, overwrite: true);
        return path;
    }

    // Deletes all but the newest. The dates in the names are written so that their order is that of the texts.
    public static int KeepNewest(string backups, int count)
    {
        string[] old = [.. Directory.GetFiles(backups, "library-????-??-??.zip").OrderDescending(StringComparer.Ordinal).Skip(count)];
        foreach (string path in old)
        {
            File.Delete(path);
        }
        return old.Length;
    }

    // Brings back a single file. What has happened to the others since the backup is not touched.
    public static async Task RestoreAsync(string backup, string path)
    {
        string name = Path.GetFileName(path), temporary = path + ".new";
        await using ZipArchive archive = await ZipFile.OpenReadAsync(backup);
        ZipArchiveEntry entry = archive.GetEntry(name) ?? throw new FileNotFoundException($"{name} is not in the backup");
        await entry.ExtractToFileAsync(temporary, overwrite: true);
        File.Move(temporary, path, overwrite: true);
    }
}
