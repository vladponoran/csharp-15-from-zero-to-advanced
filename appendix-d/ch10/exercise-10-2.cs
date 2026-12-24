// Exercise 10.2 (solution): rotating an array
int[] data = [1, 2, 3, 4, 5, 6, 7];
Console.WriteLine($"Rotated(data, 2)  = {string.Join(", ", Rotated(data, 2))}");
Console.WriteLine($"Rotated(data, -1) = {string.Join(", ", Rotated(data, -1))}");
Console.WriteLine($"Rotated(data, 9)  = {string.Join(", ", Rotated(data, 9))}");

RotateInPlace(data, 3);
Console.WriteLine($"RotateInPlace(data, 3): {string.Join(", ", data)}");

// A new array, built with ranges and spreads
static int[] Rotated(int[] values, int k)
{
    if (values.Length == 0)
    {
        return [];
    }
    k = ((k % values.Length) + values.Length) % values.Length;   // 0 <= k < Length, also for negative k
    return [.. values[k..], .. values[..k]];
}

// The same rotation in place, with three reversals
static void RotateInPlace(int[] values, int k)
{
    int n = values.Length;
    if (n == 0)
    {
        return;
    }
    k = ((k % n) + n) % n;
    Array.Reverse(values, 0, k);
    Array.Reverse(values, k, n - k);
    Array.Reverse(values);
}
