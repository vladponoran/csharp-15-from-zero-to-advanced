#!/usr/bin/env dotnet
#:property Optimize=true
// Listing 46.35: garbage that nobody sees in the code
using System.Globalization;
using System.Runtime.CompilerServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
int[] pages = [412, 474, 368, 1296];
var shelf = new List<int>(pages);

Measure("a lambda that captures", () => CountWithLambda(shelf, 400));
Measure("a lambda without a capture", () => shelf.FindAll(static p => p > 5_000).Count);
Measure("a loop", () => CountWithLoop(shelf, 400));
Measure("LINQ", () => shelf.Where(p => p > 400).Select(p => p * 2).Sum());
Measure("foreach over List<int>", () => SumOfList(shelf));
Measure("foreach over IEnumerable<int>", () => SumOfAny(shelf));
Measure("a number as an object", () => string.Format("{0}", pages[3]).Length);
Measure("the same, interpolated", () => $"{pages[3]}".Length);
Measure("a copy to be safe", () => shelf.ToArray().Length);
Measure("new int[0]", () => LengthOf(new int[0]));
Measure("[]", () => LengthOf([]));

static int CountWithLambda(List<int> numbers, int limit) => numbers.FindAll(p => p > limit).Count;

static int CountWithLoop(List<int> numbers, int limit)
{
    int count = 0;
    foreach (int number in numbers)
    {
        count += number > limit ? 1 : 0;
    }
    return count;
}

static int SumOfList(List<int> numbers)
{
    int sum = 0;
    foreach (int number in numbers)
    {
        sum += number;
    }
    return sum;
}

static int SumOfAny(IEnumerable<int> numbers)
{
    int sum = 0;
    foreach (int number in numbers)
    {
        sum += number;
    }
    return sum;
}

[MethodImpl(MethodImplOptions.NoInlining)]
static int LengthOf(int[] numbers) => numbers.Length;

static void Measure(string name, Func<int> work)
{
    for (int i = 0; i < 1_000; i++)
    {
        work();
    }
    Thread.Sleep(200);                                         // time for the runtime to optimize what runs often
    long before = GC.GetAllocatedBytesForCurrentThread();
    work();
    long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
    Console.WriteLine($"{name,-30} {bytes,4} bytes");
}
