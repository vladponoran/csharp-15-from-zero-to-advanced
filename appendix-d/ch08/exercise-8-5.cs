// Exercise 8.5 (solution): the first pair with a given sum, with a labeled break
int[] values = [3, 9, 14, 2, 7, 11];

foreach (int target in (int[])[16, 25, 100])
{
    int first = -1, second = -1;
    search:
    for (int i = 0; i < values.Length; i++)
    {
        for (int j = i + 1; j < values.Length; j++)
        {
            if (values[i] + values[j] == target)
            {
                first = i;
                second = j;
                break search;
            }
        }
    }
    Console.WriteLine(first >= 0
        ? $"{target}: positions {first} and {second} ({values[first]} + {values[second]})"
        : $"{target}: no pair");
}
