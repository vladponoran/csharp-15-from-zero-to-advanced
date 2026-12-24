// Listing 27.14: building is slower, reading is faster
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
const int Keys = 1_000;
const int Lookups = 2_000_000;

string[] isbns = new string[Keys];
for (int i = 0; i < Keys; i++)
{
    isbns[i] = $"978-{i * 7919 % 1_000_000:000000}";
}
var source = new Dictionary<string, int>();
for (int i = 0; i < Keys; i++)
{
    source[isbns[i]] = i;
}

for (int pass = 1; pass <= 2; pass++)                   // pass 1 includes the JIT compilation
{
    Console.WriteLine($"pass {pass}:");
    var stopwatch = Stopwatch.StartNew();
    var dictionary = new Dictionary<string, int>(source);
    Report("build Dictionary", stopwatch);
    FrozenDictionary<string, int> frozen = source.ToFrozenDictionary();
    Report("build FrozenDictionary", stopwatch);
    ImmutableDictionary<string, int> immutable = source.ToImmutableDictionary();
    Report("build ImmutableDictionary", stopwatch);

    long sum = 0;
    for (int i = 0; i < Lookups; i++)
    {
        sum += dictionary[isbns[i % Keys]];
    }
    Report("2,000,000 lookups, Dictionary", stopwatch);
    for (int i = 0; i < Lookups; i++)
    {
        sum += frozen[isbns[i % Keys]];
    }
    Report("2,000,000 lookups, Frozen", stopwatch);
    for (int i = 0; i < Lookups; i++)
    {
        sum += immutable[isbns[i % Keys]];
    }
    Report("2,000,000 lookups, Immutable", stopwatch);
    Console.WriteLine($"  checksum {sum}");
}

static void Report(string what, Stopwatch stopwatch)
{
    Console.WriteLine($"  {what,-32}{stopwatch.Elapsed.TotalMilliseconds,8:0.00} ms");
    stopwatch.Restart();
}
