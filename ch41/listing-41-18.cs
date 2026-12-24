// Listing 41.18: a binary format of our own
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string folder = Directory.CreateDirectory("files-41-18").FullName;
string path = Path.Combine(folder, "books.bin");
Book[] books = [new("Dune", 1965, 12.5m), new("Emma", 1815, 9.99m)];

using (var writer = new BinaryWriter(File.Create(path)))           // closes the stream as well
{
    writer.Write("BOOK"u8);                                        // four bytes that say what kind of file this is
    writer.Write((byte)1);                                         // the version of the format
    writer.Write(books.Length);
    foreach (Book book in books)
    {
        writer.Write(book.Title);
        writer.Write(book.Year);
        writer.Write(book.Price);
    }
}

byte[] bytes = File.ReadAllBytes(path);
Console.WriteLine($"{bytes.Length} bytes");
for (int i = 0; i < 32; i += 16)
{
    Console.WriteLine($"  {i:X4}  {string.Join(" ", bytes[i..(i + 16)].Select(b => b.ToString("X2")))}  "
        + string.Concat(bytes[i..(i + 16)].Select(b => b is >= 32 and < 127 ? (char)b : '.')));
}

Console.WriteLine($"read:      {string.Join(" / ", Read(path))}");
Damage("cut off", bytes[..40]);
Damage("too new", [.. bytes[..4], 2, .. bytes[5..]]);
Damage("a picture", [0x89, .. "PNG and so on"u8]);
Directory.Delete(folder, recursive: true);

void Damage(string title, byte[] contents)
{
    File.WriteAllBytes(path, contents);
    try
    {
        Console.WriteLine($"{title}: {Read(path).Count} books");
    }
    catch (Exception e) when (e is EndOfStreamException or InvalidDataException)
    {
        Console.WriteLine($"{title + ":",-11}{e.GetType().Name}: {e.Message}");
    }
}

static List<Book> Read(string path)
{
    using var reader = new BinaryReader(File.OpenRead(path));
    if (!reader.ReadBytes(4).SequenceEqual("BOOK"u8.ToArray()))
    {
        throw new InvalidDataException("this is not a file with books");
    }
    byte version = reader.ReadByte();
    if (version != 1)
    {
        throw new InvalidDataException($"version {version} is not known");
    }
    int count = reader.ReadInt32();
    var books = new List<Book>();
    for (int i = 0; i < count; i++)                                // the same calls in the same order as when writing
    {
        books.Add(new(reader.ReadString(), reader.ReadInt32(), reader.ReadDecimal()));
    }
    return books;
}

record Book(string Title, int Year, decimal Price);
