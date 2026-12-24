// Exercise 28.5: sliding windows over a sequence, finite or endless
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
int[] temperatures = [3, 5, 4, 8, 10, 7];
foreach (int[] window in Windows.Of(temperatures, 3))
{
    int sum = 0;
    foreach (int t in window) sum += t;
    Console.WriteLine($"[{string.Join(", ", window)}] average {sum / (double)window.Length:0.00}");
}
Console.WriteLine($"windows of 7 over 6 values: {Count(Windows.Of(temperatures, 7))}");

int shown = 0;
foreach (int[] window in Windows.Of(Naturals(), 2))      // an endless source works too
{
    Console.Write($"({window[0]},{window[1]}) ");
    if (++shown == 4) break;
}
Console.WriteLine();

static int Count(IEnumerable<int[]> windows)
{
    int count = 0;
    foreach (int[] window in windows) count++;
    return count;
}

static IEnumerable<int> Naturals()
{
    for (int n = 1; ; n++) yield return n;
}

static class Windows
{
    public static IEnumerable<T[]> Of<T>(IEnumerable<T> source, int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        return Slide(source, size);

        static IEnumerable<T[]> Slide(IEnumerable<T> source, int size)
        {
            var window = new Queue<T>(size);
            foreach (T item in source)
            {
                if (window.Count == size) window.Dequeue();
                window.Enqueue(item);
                if (window.Count == size)
                {
                    yield return window.ToArray();           // a new array: the caller may keep it
                }
            }
        }
    }
}
