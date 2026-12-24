// Listing 33.17: what a query costs in allocations, and which implementation of LINQ runs it
List<int> numbers = [.. Enumerable.Range(1, 1000)];
int[] array = [.. numbers];

// 1. Which iterator classes did LINQ choose?
Console.WriteLine($"list.Where:          {numbers.Where(n => n % 2 == 0).GetType().Name}");
Console.WriteLine($"list.Select:         {numbers.Select(n => n * 2).GetType().Name}");
Console.WriteLine($"array.Where.Select:  {array.Where(n => n % 2 == 0).Select(n => n * 2).GetType().Name}");

// 2. Does a Select over a list know its count without enumerating?
bool known = numbers.Select(n => n * 2).TryGetNonEnumeratedCount(out int count);
Console.WriteLine($"Select count known:  {known} ({count})");

// 3. Does OrderBy().First() sort everything, or only look for the smallest?
long comparisons = 0;
var comparer = Comparer<int>.Create((x, y) =>
{
    comparisons++;
    return x.CompareTo(y);
});
int smallest = array.OrderBy(n => -n, comparer).First();
Console.WriteLine($"OrderBy().First():   {smallest}, {comparisons} comparisons for {array.Length} items");

// 4. Bytes allocated by three ways of adding the even numbers (each measured after a warm-up run)
int threshold = 500;
Measure("for loop", () =>
{
    int sum = 0;
    for (int i = 0; i < numbers.Count; i++)
    {
        if (numbers[i] % 2 == 0)
        {
            sum += numbers[i];
        }
    }
    return sum;
});
Measure("Where().Sum()", () => numbers.Where(static n => n % 2 == 0).Sum());
Measure("with a capture", () => EvenAbove(numbers, threshold));

// The lambda captures the parameter: every call creates a closure object and a new delegate
static int EvenAbove(List<int> numbers, int threshold) => numbers.Where(n => n > threshold && n % 2 == 0).Sum();

static void Measure(string label, Func<int> work)
{
    work();                                       // warm-up: the first run also pays for loading and compiling
    long before = GC.GetAllocatedBytesForCurrentThread();
    int result = work();
    long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
    Console.WriteLine($"{label + ":",-20} {result,7}, {bytes,4} bytes allocated");
}
