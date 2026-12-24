// Exercise 35.2: recursive functions on arrays, written with list patterns
int[][] samples = [[], [5], [3, 3, 3], [1, 2, 2, 5], [1, 4, 2, 6, 3], [9, 9, 1, 1, 1, 9]];
foreach (int[] values in samples)
{
    Console.WriteLine($"[{string.Join(",", values),-11}] sorted {IsSorted(values),-5} peaks {Peaks(values)}  " +
                      $"runs {string.Join(" ", Runs(values).Select(r => $"{r.Value}x{r.Count}"))}  {Shape(values)}");
}

// Two elements at a time: the array is sorted if each pair is in order
static bool IsSorted(int[] values) => values switch
{
    [] or [_] => true,
    [var a, var b, ..] => a <= b && IsSorted(values[1..]),
};

// A peak is an element larger than both its neighbors; the window moves one element at a time
static int Peaks(int[] values) => values switch
{
    [var a, var b, var c, ..] => (b > a && b > c ? 1 : 0) + Peaks(values[1..]),
    _ => 0,
};

// Runs of equal elements: the first element and how many times it repeats at the start
static IEnumerable<(int Value, int Count)> Runs(int[] values) => values switch
{
    [] => [],
    [var first, ..] => [(first, RunLength(values)), .. Runs(values[RunLength(values)..])],
};

// How many elements at the start are equal to the first one
static int RunLength(int[] values) => values switch
{
    [var a, var b, ..] when a == b => 1 + RunLength(values[1..]),
    [] => 0,
    [_, ..] => 1,
};

static string Shape(int[] values) => values switch
{
    [] => "empty",
    [_] => "single",
    [var first, .., var last] when first == last => "same at both ends",
    [var first, .., var last] => first < last ? "ends higher" : "ends lower",
};
