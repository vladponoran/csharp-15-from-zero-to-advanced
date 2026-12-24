// Listing 10.3: empty arrays, null and size limits
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int[] a = [];
int[] b = [];
int[] c = new int[0];
Console.WriteLine($"a.Length = {a.Length}, a == b: {a == b}, a == c: {a == c}");

int[] evens = EvensBelow(0);                        // no even numbers below 0: an empty array
Console.WriteLine($"EvensBelow(0): {evens.Length} element(s), sum {Sum(evens)}");
Console.WriteLine($"EvensBelow(9): {string.Join(", ", EvensBelow(9))}, sum {Sum(EvensBelow(9))}");

int[]? missing = null;                              // the ? allows null (Chapter 11)
try
{
    Console.WriteLine(missing!.Length);                // ! silences the compiler's warning (Chapter 11)
}
catch (NullReferenceException)
{
    Console.WriteLine("missing.Length: NullReferenceException, there is no array at all");
}

Console.WriteLine($"Array.MaxLength = {Array.MaxLength:N0}");
long before = GC.GetAllocatedBytesForCurrentThread();
int[] million = new int[1_000_000];
long after = GC.GetAllocatedBytesForCurrentThread();
Console.WriteLine($"new int[1_000_000] allocated {after - before:N0} bytes, LongLength = {million.LongLength}");

try
{
    int[] tooBig = new int[Array.MaxLength + 1];
    Console.WriteLine(tooBig.Length);
}
catch (OutOfMemoryException e)
{
    Console.WriteLine($"new int[Array.MaxLength + 1]: OutOfMemoryException: {e.Message}");
}

static int[] EvensBelow(int limit)
{
    if (limit <= 0)
    {
        return [];                                  // empty, not null: callers need no special case
    }
    int[] result = new int[(limit + 1) / 2];
    for (int i = 0; i < result.Length; i++)
    {
        result[i] = 2 * i;
    }
    return result;
}

static int Sum(int[] values)
{
    int sum = 0;
    foreach (int v in values)
    {
        sum += v;
    }
    return sum;
}
