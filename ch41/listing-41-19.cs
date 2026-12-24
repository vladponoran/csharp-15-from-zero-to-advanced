// Listing 41.19: records of the same size: read and change number n without reading the others
string folder = Directory.CreateDirectory("files-41-19").FullName;
string path = Path.Combine(folder, "counters.bin");

using (var counters = new CounterFile(path))
{
    for (int i = 0; i < 100_000; i++)
    {
        counters[i] = i * 10L;
    }
    counters[70_000]++;                                            // one read, one write, 8 bytes each
    Console.WriteLine($"{counters.Count} counters, number 70000 is {counters[70_000]}");
    counters[100_002] = 5;                                         // two places after the end
    Console.WriteLine($"{counters.Count} counters, number 100001 is {counters[100_001]}");
}
using (var again = new CounterFile(path))
{
    Console.WriteLine($"opened again: {again[70_000]}, {new FileInfo(path).Length} bytes");
}
Directory.Delete(folder, recursive: true);

// An array of long numbers that lives in a file.
sealed class CounterFile(string path) : IDisposable
{
    private readonly FileStream stream = new(path, FileMode.OpenOrCreate, FileAccess.ReadWrite);
    private readonly byte[] buffer = new byte[sizeof(long)];

    public int Count => (int)(stream.Length / sizeof(long));

    public long this[int index]
    {
        get
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);
            GoTo(index);
            stream.ReadExactly(buffer);
            return BitConverter.ToInt64(buffer);
        }
        set
        {
            GoTo(index);
            stream.Write(BitConverter.GetBytes(value));
        }
    }

    public void Dispose() => stream.Dispose();

    private void GoTo(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        stream.Position = (long)index * sizeof(long);              // long: an int would overflow after 268 million records
    }
}
