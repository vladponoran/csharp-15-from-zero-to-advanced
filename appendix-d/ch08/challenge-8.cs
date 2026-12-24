// Challenge 8 (solution): a matrix in spiral order
int[,] big = { { 1, 2, 3, 4 }, { 5, 6, 7, 8 }, { 9, 10, 11, 12 } };
int[,] row = { { 1, 2, 3 } };
int[,] column = { { 1 }, { 2 }, { 3 } };

Console.WriteLine(Spiral(big));
Console.WriteLine(Spiral(row));
Console.WriteLine(Spiral(column));

static string Spiral(int[,] m)
{
    int[] result = new int[m.Length];   // Length of a 2D array: all its elements
    int count = 0;
    int top = 0, bottom = m.GetLength(0) - 1;
    int left = 0, right = m.GetLength(1) - 1;

    while (top <= bottom && left <= right)
    {
        for (int c = left; c <= right; c++)
        {
            result[count++] = m[top, c];
        }
        top++;

        for (int r = top; r <= bottom; r++)
        {
            result[count++] = m[r, right];
        }
        right--;

        if (top <= bottom)
        {
            for (int c = right; c >= left; c--)
            {
                result[count++] = m[bottom, c];
            }
            bottom--;
        }

        if (left <= right)
        {
            for (int r = bottom; r >= top; r--)
            {
                result[count++] = m[r, left];
            }
            left++;
        }
    }
    return string.Join(" ", result);
}
