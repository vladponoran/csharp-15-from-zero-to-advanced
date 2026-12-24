// Listing 24.29: the cost of object compared with a generic type argument
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int N = 100_000;
var objects = new object[N];
var numbers = new int[N];

long before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < N; i++)
{
    objects[i] = i;                                // boxing: a new object on the heap
}
long boxedBytes = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < N; i++)
{
    numbers[i] = i;                                // stored directly in the array
}
long plainBytes = GC.GetAllocatedBytesForCurrentThread() - before;

Console.WriteLine($"object[] of {N:N0} ints: {ArrayBytes(objects):N0} bytes of array + {boxedBytes:N0} bytes of boxes");
Console.WriteLine($"int[]    of {N:N0} ints: {ArrayBytes(numbers):N0} bytes of array + {plainBytes:N0} bytes of boxes");

var watch = Stopwatch.StartNew();
long sum = 0;
for (int i = 0; i < N; i++)
{
    sum += (int)objects[i];                        // unboxing on every read
}
TimeSpan unboxing = watch.Elapsed;

watch.Restart();
long sum2 = 0;
for (int i = 0; i < N; i++)
{
    sum2 += numbers[i];
}
TimeSpan direct = watch.Elapsed;
Console.WriteLine($"sums equal: {sum == sum2}; reading the boxes took {unboxing.TotalMilliseconds / direct.TotalMilliseconds:F1} times as long");

static long ArrayBytes<T>(T[] array) => 24 + (long)array.Length * Unsafe.SizeOf<T>();
