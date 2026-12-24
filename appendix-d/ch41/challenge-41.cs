// Challenge 41: a dictionary in a file that only grows
string folder = Directory.CreateDirectory("files-challenge-41").FullName;
string path = Path.Combine(folder, "store.log");

using (var store = new LogStore(path))
{
    for (int i = 0; i < 1_000; i++)
    {
        store.Set($"book-{i % 100}", $"title {i}");                // each key is written ten times
    }
    store.Remove("book-7");
    Console.WriteLine($"{store.Count} keys, book-42: {store.Get("book-42")}, book-7: {store.Get("book-7") ?? "none"}");
}
long full = new FileInfo(path).Length;
using (var stream = new FileStream(path, FileMode.Append))
{
    stream.Write([200, 0, 0, 0, 1, 2, 3]);                         // the beginning of a record of 200 bytes
}

using (var store = new LogStore(path))
{
    Console.WriteLine($"opened again: {store.Count} keys, book-99: {store.Get("book-99")}, damaged end removed: {new FileInfo(path).Length == full}");
    store.Compact();
    store.Set("book-7", "back again");
    Console.WriteLine($"after Compact: {store.Count} keys, book-42: {store.Get("book-42")}, book-7: {store.Get("book-7")}");
}
Console.WriteLine($"smaller than an eighth: {new FileInfo(path).Length * 8 < full}");
using (var store = new LogStore(path))
{
    Console.WriteLine($"and once more: {store.Count} keys, book-7: {store.Get("book-7")}");
}
Directory.Delete(folder, recursive: true);

// A record: its length (int), the key, a flag, and the value if the flag is true. The last record of a key counts.
sealed class LogStore : IDisposable
{
    private readonly string path;
    private readonly Dictionary<string, long> index = [];          // key -> position of its last record
    private FileStream stream;

    public LogStore(string path)
    {
        this.path = path;
        stream = Open(path);
        ReadIndex();
    }

    public int Count => index.Count;

    public void Set(string key, string value) => index[key] = Append(stream, key, value);

    public string? Get(string key) => index.TryGetValue(key, out long position) ? ReadRecord(position).Value : null;

    public bool Remove(string key)
    {
        if (!index.Remove(key))
        {
            return false;
        }
        Append(stream, key, null);                                 // the removal has to be in the file as well
        return true;
    }

    // Writes only the living records to a new file, which then takes the place of the old one.
    public void Compact()
    {
        string temporary = path + ".new";
        File.Delete(temporary);
        using (FileStream target = Open(temporary))
        {
            foreach (var (key, position) in index)
            {
                Append(target, key, ReadRecord(position).Value);
            }
            target.Flush(flushToDisk: true);
        }
        stream.Dispose();
        File.Move(temporary, path, overwrite: true);
        stream = Open(path);
        index.Clear();
        ReadIndex();
    }

    public void Dispose() => stream.Dispose();

    private static FileStream Open(string path) => new(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);

    private static long Append(FileStream target, string key, string? value)
    {
        var memory = new MemoryStream();
        using (var writer = new BinaryWriter(memory))
        {
            writer.Write(0);                                       // the place of the length, which is not known yet
            writer.Write(key);
            writer.Write(value is not null);
            if (value is not null)
            {
                writer.Write(value);
            }
            writer.Seek(0, SeekOrigin.Begin);
            writer.Write((int)memory.Length - sizeof(int));
        }
        long position = target.Seek(0, SeekOrigin.End);
        target.Write(memory.ToArray());
        target.Flush();                                            // to the operating system
        return position;
    }

    private (string Key, string? Value) ReadRecord(long position)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, leaveOpen: true);
        stream.Position = position + sizeof(int);
        string key = reader.ReadString();
        return (key, reader.ReadBoolean() ? reader.ReadString() : null);
    }

    private void ReadIndex()
    {
        byte[] length = new byte[sizeof(int)];
        long position = 0;
        while (position + sizeof(int) <= stream.Length)
        {
            stream.Position = position;
            stream.ReadExactly(length);
            long next = position + sizeof(int) + BitConverter.ToInt32(length);
            if (next <= position + sizeof(int) || next > stream.Length)
            {
                break;                                             // the record was never finished
            }
            var (key, value) = ReadRecord(position);
            if (value is null)
            {
                index.Remove(key);
            }
            else
            {
                index[key] = position;
            }
            position = next;
        }
        stream.SetLength(position);
    }
}
