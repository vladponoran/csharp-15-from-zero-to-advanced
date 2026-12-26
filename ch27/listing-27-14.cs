// Listing 27.14: building is slower, reading is faster
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
const int Keys = 1_000;
const int Lookups = 2_000_000;
const int Passes = 8;                                   // the JIT keeps improving the code during the first ones

StringComparer ignoreCase = StringComparer.OrdinalIgnoreCase;
string[] codes = new string[Keys];
var source = new Dictionary<string, int>();
for (int i = 0; i < Keys; i++)
{
    codes[i] = $"Shelf-{i * 7919 % 1_000_000:000000}";
    source[codes[i]] = i;
}

for (int pass = 1; pass <= Passes; pass++)
{
    bool show = pass == 1 || pass == Passes;            // only the first and the last pass are printed
    if (show)
    {
        Console.WriteLine($"pass {pass}:");
    }
    var stopwatch = Stopwatch.StartNew();
    var dictionary = new Dictionary<string, int>(source, ignoreCase);
    Report("build Dictionary", stopwatch, show);
    FrozenDictionary<string, int> frozen = source.ToFrozenDictionary(ignoreCase);
    Report("build FrozenDictionary", stopwatch, show);
    ImmutableDictionary<string, int> immutable = source.ToImmutableDictionary(ignoreCase);
    Report("build ImmutableDictionary", stopwatch, show);

    long sum = 0;
    for (int i = 0; i < Lookups; i++)
    {
        sum += dictionary[codes[i % Keys]];
    }
    Report("2,000,000 lookups, Dictionary", stopwatch, show);
    for (int i = 0; i < Lookups; i++)
    {
        sum += frozen[codes[i % Keys]];
    }
    Report("2,000,000 lookups, Frozen", stopwatch, show);
    for (int i = 0; i < Lookups; i++)
    {
        sum += immutable[codes[i % Keys]];
    }
    Report("2,000,000 lookups, Immutable", stopwatch, show);
    if (show)
    {
        Console.WriteLine($"  checksum {sum}");
    }
}

static void Report(string what, Stopwatch stopwatch, bool show)
{
    if (show)
    {
        Console.WriteLine($"  {what,-32}{stopwatch.Elapsed.TotalMilliseconds,8:0.00} ms");
    }
    stopwatch.Restart();
}
