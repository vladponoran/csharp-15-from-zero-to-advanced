// Exercise 10.3 (solution): multiplying matrices
int[,] a = { { 1, 2, 3 }, { 4, 5, 6 } };           // 2 x 3
int[,] b = { { 7, 8 }, { 9, 10 }, { 11, 12 } };     // 3 x 2
Print(Multiply(a, b));
Print(Multiply(b, a));
try
{
    Multiply(a, a);
}
catch (ArgumentException e)
{
    Console.WriteLine($"ArgumentException: {e.Message}");
}

static int[,] Multiply(int[,] x, int[,] y)
{
    int n = x.GetLength(0), m = x.GetLength(1), p = y.GetLength(1);
    if (y.GetLength(0) != m)
    {
        throw new ArgumentException($"Cannot multiply {n}x{m} by {y.GetLength(0)}x{p}.");
    }
    int[,] result = new int[n, p];
    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < p; j++)
        {
            int sum = 0;
            for (int k = 0; k < m; k++)
            {
                sum += x[i, k] * y[k, j];
            }
            result[i, j] = sum;
        }
    }
    return result;
}

static void Print(int[,] m)
{
    for (int r = 0; r < m.GetLength(0); r++)
    {
        for (int c = 0; c < m.GetLength(1); c++)
        {
            Console.Write($"{m[r, c],5}");
        }
        Console.WriteLine();
    }
    Console.WriteLine();
}
