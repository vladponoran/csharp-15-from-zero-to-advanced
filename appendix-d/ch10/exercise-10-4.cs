// Exercise 10.4 (solution): merging two sorted arrays
Console.WriteLine(string.Join(", ", Merge([1, 4, 9, 12], [2, 3, 10, 15, 20])));
Console.WriteLine(string.Join(", ", Merge([], [5, 6])));
Console.WriteLine(string.Join(", ", Merge([1, 1, 2], [1, 3])));

static int[] Merge(int[] a, int[] b)
{
    int[] result = new int[a.Length + b.Length];
    int i = 0, j = 0, k = 0;
    while (i < a.Length && j < b.Length)
    {
        if (a[i] <= b[j])
        {
            result[k++] = a[i++];
        }
        else
        {
            result[k++] = b[j++];
        }
    }
    while (i < a.Length)
    {
        result[k++] = a[i++];
    }
    while (j < b.Length)
    {
        result[k++] = b[j++];
    }
    return result;
}
