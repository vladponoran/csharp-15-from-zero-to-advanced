// Listing 28.22: eager and lazy versions of the same method
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;   // 1,000,000 on every machine
const int Limit = 1_000_000;

long before = GC.GetAllocatedBytesForCurrentThread();
int seen = 0;
foreach (long square in Squares.Eager(Limit))
{
    if (++seen == 3) break;
}
long eagerBytes = GC.GetAllocatedBytesForCurrentThread() - before;
Console.WriteLine($"eager: computed {Squares.Computed:N0} squares, allocated {eagerBytes:N0} bytes, used {seen}");

Squares.Computed = 0;
before = GC.GetAllocatedBytesForCurrentThread();
seen = 0;
foreach (long square in Squares.Lazy(Limit))
{
    if (++seen == 3) break;
}
long lazyBytes = GC.GetAllocatedBytesForCurrentThread() - before;
Console.WriteLine($"lazy:  computed {Squares.Computed:N0} squares, allocated {lazyBytes:N0} bytes, used {seen}");

static class Squares
{
    public static int Computed;

    public static List<long> Eager(int count)            // does all the work before returning
    {
        List<long> result = [];
        for (int i = 1; i <= count; i++)
        {
            Computed++;
            result.Add((long)i * i);
        }
        return result;
    }

    public static IEnumerable<long> Lazy(int count)      // does the work one element at a time, on request
    {
        for (int i = 1; i <= count; i++)
        {
            Computed++;
            yield return (long)i * i;
        }
    }
}
