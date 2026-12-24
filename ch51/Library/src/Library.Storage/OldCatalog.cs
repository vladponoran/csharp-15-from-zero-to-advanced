using System.Collections.Immutable;

namespace Library;

// The binary catalog of Chapter 41. It is read one last time, and never written again.
public static class OldCatalog
{
    // The number of converted books, 0 if there is nothing to convert.
    public static async Task<Result<int>> ConvertAsync(string folder, CancellationToken token = default)
    {
        string old = Path.Combine(folder, "catalog.bin"), path = Path.Combine(folder, "catalog.json");
        if (File.Exists(path) || !File.Exists(old))
        {
            return 0;
        }
        switch (Read(await File.ReadAllBytesAsync(old, token)))
        {
            case ImmutableArray<Book> books:
                await CatalogFile.SaveAsync(path, books, token);
                File.Move(old, old + ".old", overwrite: true);                // out of the way, but not deleted
                return books.Length;
            case Problem problem:
                return problem;
            default:
                throw new InvalidOperationException("an empty result");
        }
    }

    private static Result<ImmutableArray<Book>> Read(byte[] bytes)
    {
        using var reader = new BinaryReader(new MemoryStream(bytes));
        try
        {
            if (!reader.ReadBytes(4).SequenceEqual("LIBC"u8.ToArray()) || reader.ReadByte() != 1)
            {
                return new Problem("catalog.bin is not a catalog of version 1");
            }
            int count = reader.ReadInt32();
            var books = ImmutableArray.CreateBuilder<Book>();
            for (int i = 0; i < count; i++)
            {
                books.Add(new(reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadInt32(), reader.ReadInt32()));
            }
            return books.ToImmutable();
        }
        catch (Exception e) when (e is IOException or FormatException)
        {
            return new Problem($"catalog.bin is damaged: {e.Message}");
        }
    }
}
