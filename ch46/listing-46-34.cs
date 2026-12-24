#!/usr/bin/env dotnet
#:property Optimize=true
// Listing 46.34: strings without detours
using System.Globalization;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string digits = "9780441013593";

Measure("Insert", () => digits.Insert(12, "-").Insert(7, "-").Insert(4, "-").Insert(3, "-"));
Measure("StringBuilder", () => new StringBuilder(digits).Insert(12, '-').Insert(7, '-').Insert(4, '-').Insert(3, '-').ToString());
Measure("interpolation", () => $"{digits[..3]}-{digits[3]}-{digits[4..7]}-{digits[7..12]}-{digits[12]}");
Measure("with spans", () => $"{digits.AsSpan(0, 3)}-{digits[3]}-{digits.AsSpan(4, 3)}-{digits.AsSpan(7, 5)}-{digits[12]}");
Measure("string.Create", () => string.Create(17, digits, static (target, source) =>
{
    int to = 0;
    for (int from = 0; from < source.Length; from++)
    {
        if (from is 3 or 4 or 7 or 12)
        {
            target[to++] = '-';
        }
        target[to++] = source[from];
    }
}));

static void Measure(string name, Func<string> create)
{
    for (int i = 0; i < 1_000; i++)
    {
        create();
    }
    Thread.Sleep(200);                                         // time for the runtime to optimize what runs often
    long before = GC.GetAllocatedBytesForCurrentThread();
    string text = create();
    long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
    Console.WriteLine($"{name,-14} {text} {bytes,4} bytes");
}
