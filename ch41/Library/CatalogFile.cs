using System.Collections.Immutable;

namespace Library;

// The catalog as a binary file: a signature, the version of the format, the number of books, and the books.
public static class CatalogFile
{
    private const byte Version = 1;
    private static readonly byte[] signature = [.. "LIBC"u8];

    // Whoever opens the file sees the old catalog or the new one, never a part of it.
    public static async Task SaveAsync(string path, IReadOnlyCollection<Book> books, CancellationToken token = default)
    {
        var memory = new MemoryStream();                                      // BinaryWriter has no asynchronous methods
        using (var writer = new BinaryWriter(memory))
        {
            writer.Write(signature);
            writer.Write(Version);
            writer.Write(books.Count);
            foreach (Book book in books)
            {
                writer.Write(book.Isbn);
                writer.Write(book.Title);
                writer.Write(book.Author);
                writer.Write(book.Year);
                writer.Write(book.Pages);
            }
        }

        string temporary = path + ".new";
        try
        {
            await File.WriteAllBytesAsync(temporary, memory.ToArray(), token);
            File.Move(temporary, path, overwrite: true);
        }
        catch
        {
            File.Delete(temporary);
            throw;
        }
    }

    // A file that is not a catalog, or a damaged one, is a Problem. A missing file, or one that is locked, is an exception.
    public static async Task<Result<ImmutableArray<Book>>> LoadAsync(string path, CancellationToken token = default)
    {
        var memory = new MemoryStream(await File.ReadAllBytesAsync(path, token));
        using var reader = new BinaryReader(memory);
        try
        {
            if (!reader.ReadBytes(signature.Length).SequenceEqual(signature))
            {
                return new Problem($"{Path.GetFileName(path)} is not a catalog");
            }
            if (reader.ReadByte() is not Version and var version)
            {
                return new Problem($"{Path.GetFileName(path)} has the unknown version {version}");
            }
            int count = reader.ReadInt32();
            var books = ImmutableArray.CreateBuilder<Book>();                 // no capacity: the count may be damaged as well
            for (int i = 0; i < count; i++)
            {
                books.Add(new(reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadInt32(), reader.ReadInt32()));
            }
            return memory.Position == memory.Length ? books.ToImmutable() : new Problem($"{Path.GetFileName(path)} is longer than it should be");
        }
        catch (Exception e) when (e is IOException or FormatException)        // the end came too early, or a length makes no sense
        {
            return new Problem($"{Path.GetFileName(path)} is damaged: {e.Message}");
        }
    }
}
