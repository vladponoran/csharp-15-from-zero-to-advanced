// Challenge 9 (solution): recursive binary search with a ref counter
int[] sorted = new int[1000];
for (int i = 0; i < sorted.Length; i++)
{
    sorted[i] = i * 3;                      // 0, 3, 6, ..., 2997
}

foreach (int wanted in (int[])[0, 1500, 2997, 1501, -3])
{
    int binarySteps = 0;
    int index = BinarySearch(sorted, wanted, 0, sorted.Length - 1, ref binarySteps);
    int linearSteps = 0;
    int check = LinearSearch(sorted, wanted, ref linearSteps);
    Console.WriteLine($"{wanted,5}: index {index,4} ({binarySteps,2} comparisons; linear: {linearSteps,4}, same result: {index == check})");
}

static int BinarySearch(int[] values, int wanted, int low, int high, ref int steps)
{
    if (low > high)
    {
        return -1;
    }
    int middle = low + (high - low) / 2;
    steps++;
    if (values[middle] == wanted)
    {
        return middle;
    }
    return values[middle] < wanted
        ? BinarySearch(values, wanted, middle + 1, high, ref steps)
        : BinarySearch(values, wanted, low, middle - 1, ref steps);
}

static int LinearSearch(int[] values, int wanted, ref int steps)
{
    for (int i = 0; i < values.Length; i++)
    {
        steps++;
        if (values[i] == wanted)
        {
            return i;
        }
    }
    return -1;
}
