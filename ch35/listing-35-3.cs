// Listing 35.3: recursive functions with list patterns, and what their slices cost
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int[] numbers = [3, 1, 4, 1, 5];
Console.WriteLine($"Sum: {Sum(numbers)}, Max: {Max(numbers)}, Interleave: {string.Join(" ", Interleave(numbers, 0))}");
foreach (string word in new[] { "level", "kayak", "lever", "a", "" })
{
    Console.Write($"{word}: {IsPalindrome(word)}  ");
}
Console.WriteLine();
double[][] readings = [[20.5, 21.0, 21.8, 22.4], [19.0, 18.2, 18.9], [17.5], [22.0, 21.0, 20.0]];
foreach (double[] series in readings)
{
    Console.WriteLine($"{string.Join(" ", series),-22} {Trend(series)}");
}

// Every slice of an array is a new array: the recursive Sum copies almost n * n / 2 elements
int[] large = Enumerable.Range(1, 2_000).ToArray();
Sum(large); SumLoop(large);                              // warm up, so that only the calls are measured
long before = GC.GetAllocatedBytesForCurrentThread();
int recursive = Sum(large);
long between = GC.GetAllocatedBytesForCurrentThread();
int loop = SumLoop(large);
long after = GC.GetAllocatedBytesForCurrentThread();
Console.WriteLine($"recursive: {recursive}, allocated {(between - before) / 1_000_000.0:F1} MB");
Console.WriteLine($"loop:      {loop}, allocated {after - between} bytes");

static int Sum(int[] items) => items switch
{
    [] => 0,
    [var head, .. var tail] => head + Sum(tail),
};

static int Max(int[] items) => items switch
{
    [] => throw new ArgumentException("an empty array has no maximum"),
    [var only] => only,
    [var head, .. var tail] => Math.Max(head, Max(tail)),
};

// A pattern can take an element from each end at once
static bool IsPalindrome(string text) => text switch
{
    [] or [_] => true,
    [var first, .. var middle, var last] => first == last && IsPalindrome(middle),
};

static IEnumerable<int> Interleave(int[] items, int separator) => items switch
{
    [] => [],
    [var only] => [only],
    [var head, .. var tail] => [head, separator, .. Interleave(tail, separator)],
};

// Patterns that look at the end: the last three readings decide
static string Trend(double[] series) => series switch
{
    [.., var a, var b, var c] when a < b && b < c => $"rising, last {c}",
    [.., var a, var b, var c] when a > b && b > c => $"falling, last {c}",
    [.., var last] => $"no trend, last {last}",
    [] => "no readings",
};

static int SumLoop(int[] items)
{
    int total = 0;
    foreach (int item in items)
    {
        total += item;
    }
    return total;
}
