#!/usr/bin/env dotnet
#:property Optimize=true
// Listing 46.32: comparing files with new buffers and with borrowed ones
using System.Buffers;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string folder = Directory.CreateDirectory("listing-46-32-files").FullName;
string left = Path.Combine(folder, "left.bin"), right = Path.Combine(folder, "right.bin");
byte[] content = new byte[300_000];
new Random(46).NextBytes(content);
File.WriteAllBytes(left, content);
File.WriteAllBytes(right, content);

try
{
    Measure("new buffers", () => SameWithNew(left, right));
    Measure("borrowed", () => SameWithPool(left, right));
}
finally
{
    File.Delete(left);
    File.Delete(right);
    Directory.Delete(folder);
}

static bool SameWithNew(string left, string right)
{
    using FileStream a = File.OpenRead(left), b = File.OpenRead(right);
    return Same(a, b, new byte[100_000], new byte[100_000]);
}

static bool SameWithPool(string left, string right)
{
    const int Size = 100_000;
    using FileStream a = File.OpenRead(left), b = File.OpenRead(right);
    byte[] first = ArrayPool<byte>.Shared.Rent(Size);
    byte[] second = ArrayPool<byte>.Shared.Rent(Size);
    try
    {
        return Same(a, b, first.AsSpan(0, Size), second.AsSpan(0, Size));       // never more than we asked for
    }
    finally
    {
        ArrayPool<byte>.Shared.Return(first);
        ArrayPool<byte>.Shared.Return(second);
    }
}

static bool Same(Stream a, Stream b, Span<byte> first, Span<byte> second)
{
    while (true)
    {
        int read = a.ReadAtLeast(first, first.Length, throwOnEndOfStream: false);
        int other = b.ReadAtLeast(second, second.Length, throwOnEndOfStream: false);
        if (!first[..read].SequenceEqual(second[..other]))
        {
            return false;
        }
        if (read < first.Length)
        {
            return true;
        }
    }
}

static void Measure(string name, Func<bool> compare)
{
    compare();
    int full = GC.CollectionCount(2);
    long before = GC.GetAllocatedBytesForCurrentThread();
    bool same = true;
    for (int i = 0; i < 500; i++)
    {
        same &= compare();
    }
    Console.WriteLine($"{name,-12} equal: {same}, {(GC.GetAllocatedBytesForCurrentThread() - before) / 500,8:N0} bytes per comparison, {GC.CollectionCount(2) - full} collections of generation 2");
}
