// Listing 20.19: tuples as return values, and deconstruction of tuples
int[] temperatures = [12, -3, 25, 7, 18, -8, 30];
(int Min, int Max) range = MinMax(temperatures);
Console.WriteLine($"min {range.Min}, max {range.Max}");

var (low, high) = MinMax(temperatures);           // deconstructed at once
Console.WriteLine($"spread {high - low}");

(int quotient, int remainder) = Math.DivRem(17, 5);
Console.WriteLine($"17 = 5 * {quotient} + {remainder}");

var (offset, length) = (2..^1).GetOffsetAndLength(10);
Console.WriteLine($"2..^1 in 10 elements: offset {offset}, length {length}");

(_, int max) = MinMax([4, 9, 2]);                 // only the second element
Console.WriteLine($"max only: {max}");

int a = 1, b = 2;
(a, b) = (b, a);                                  // swap
Console.WriteLine($"a = {a}, b = {b}");

if (TryParsePair("12x34", out (int Width, int Height) size))
{
    Console.WriteLine($"{size.Width} by {size.Height}");
}
Console.WriteLine($"\"12-34\": {TryParsePair("12-34", out _)}");

static (int Min, int Max) MinMax(int[] values)
{
    int min = values[0], max = values[0];
    foreach (int v in values)
    {
        if (v < min)
        {
            min = v;
        }
        if (v > max)
        {
            max = v;
        }
    }
    return (min, max);
}

static bool TryParsePair(string text, out (int, int) result)
{
    string[] parts = text.Split('x');
    if (parts.Length == 2 && int.TryParse(parts[0], out int w) && int.TryParse(parts[1], out int h))
    {
        result = (w, h);
        return true;
    }
    result = default;
    return false;
}
