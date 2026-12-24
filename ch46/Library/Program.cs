using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using Library;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = Encoding.UTF8;

string root = Directory.CreateDirectory("library-files").FullName, path = Path.Combine(root, "national.csv");
try
{
    WriteExample(path, 200_000);
    Console.WriteLine($"the file: {new FileInfo(path).Length / 1_000_000.0:F1} MB");

    // 1. The same file, read in two ways
    Dictionary<string, int> simple = Measure("with strings", () => ReadWithStrings(path));
    IndexReport report = Measure("with views", () => NationalIndex.Read(new StreamReader(path)));
    NationalIndex index = report.Index;
    Console.WriteLine($"{report.Lines:N0} lines, {report.Refused} refused, {index.Count:N0} different books");
    bool same = simple.Count == index.Count
        && simple.All(pair => IsbnCode.TryParse(pair.Key, out IsbnCode code) && index.CopiesOf(code) == pair.Value);
    Console.WriteLine($"both know the same: {same}");

    // 2. The desk asks
    foreach (string text in (string[])["978-0441013593", "978 0 14 143958 7", "978-0141183633", "978-0441013539"])
    {
        Console.WriteLine(IsbnCode.TryParse(text, out IsbnCode code)
            ? $"{code}: {index.CopiesOf(code)} copies in the country"
            : $"{text}: not an ISBN");
    }
    Ask(index);
    long before = GC.GetAllocatedBytesForCurrentThread();
    int copies = Ask(index);
    long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
    Console.WriteLine($"a thousand questions: {copies:N0} copies, {bytes} bytes allocated");
}
finally
{
    File.Delete(path);
    Directory.Delete(root);
}

static int Ask(NationalIndex index)
{
    int copies = 0;
    for (int i = 0; i < 1_000; i++)
    {
        copies += IsbnCode.TryParse("978-0441013593", out IsbnCode code) ? index.CopiesOf(code) : 0;
    }
    return copies;
}

// The way of the last chapters: a string for each line, for each field and for each number
static Dictionary<string, int> ReadWithStrings(string path)
{
    var copies = new Dictionary<string, int>();
    foreach (string line in File.ReadLines(path))
    {
        if (Fields.Split(line) is ImmutableArray<string> and [var number, _, var amount]
            && Isbn.Parse(number) is string key && int.TryParse(amount, out int count) && count >= 0)
        {
            copies[key] = copies.GetValueOrDefault(key) + count;
        }
    }
    return copies;
}

static T Measure<T>(string name, Func<T> work)
{
    GC.Collect();                                                             // the same beginning for both
    long before = GC.GetAllocatedBytesForCurrentThread(), kept = GC.GetTotalMemory(forceFullCollection: true);
    int collections = GC.CollectionCount(0);
    long start = Stopwatch.GetTimestamp();
    T result = work();
    double milliseconds = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
    collections = GC.CollectionCount(0) - collections;
    Console.WriteLine($"{name,-13} {milliseconds,5:F0} ms, {bytes / 1e6,7:F1} MB allocated, {collections,3} collections, "
        + $"{(GC.GetTotalMemory(forceFullCollection: true) - kept) / 1e6:F1} MB kept");
    GC.KeepAlive(result);
    return result;
}

// Invented books, always the same ones, and a few lines with mistakes
static void WriteExample(string path, int count)
{
    var random = new Random(46);
    using var writer = new StreamWriter(path) { NewLine = "\n" };
    writer.WriteLine("978-0441013593;Dune;212");
    writer.WriteLine("9780141439587;\"Emma; with an introduction\";97");
    writer.WriteLine("978-0441013539;Dune;3");
    writer.WriteLine("978-0141439587;\"Emma\" by Austen;1");
    writer.WriteLine("978-0441013593;\"Dune, the \"\"new\"\" edition\";30");
    writer.WriteLine("978-0141183633;Kim");
    for (int i = 6; i < count; i++)
    {
        long number = 978_000_000_000 + random.Next(1_000_000_000);           // twelve digits; the last one is calculated
        int sum = 0;
        long rest = number;
        for (int weight = 3; rest > 0; rest /= 10, weight = 4 - weight)
        {
            sum += (int)(rest % 10) * weight;
        }
        writer.WriteLine($"{number / 1_000_000_000}-{number % 1_000_000_000:D9}{(10 - sum % 10) % 10};The adventures of volume {i};{random.Next(50)}");
    }
}
