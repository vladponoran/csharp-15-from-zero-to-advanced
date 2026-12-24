// Listing 10.6: the order of traversal and the speed of 2D arrays
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int Size = 3000;
int[,] grid = new int[Size, Size];
int[][] jagged = new int[Size][];
for (int r = 0; r < Size; r++)
{
    jagged[r] = new int[Size];
    for (int c = 0; c < Size; c++)
    {
        grid[r, c] = jagged[r][c] = (r + c) % 10;
    }
}

for (int round = 1; round <= 2; round++)            // the first round also warms up the code
{
    Stopwatch watch = Stopwatch.StartNew();
    long byRows = 0;
    for (int r = 0; r < Size; r++)
    {
        for (int c = 0; c < Size; c++)
        {
            byRows += grid[r, c];                   // consecutive addresses in memory
        }
    }
    double rowsMs = watch.Elapsed.TotalMilliseconds;

    watch.Restart();
    long byColumns = 0;
    for (int c = 0; c < Size; c++)
    {
        for (int r = 0; r < Size; r++)
        {
            byColumns += grid[r, c];                // jumps of Size * 4 bytes
        }
    }
    double columnsMs = watch.Elapsed.TotalMilliseconds;

    watch.Restart();
    long byJaggedRows = 0;
    for (int r = 0; r < Size; r++)
    {
        int[] row = jagged[r];                      // one row, read once
        for (int c = 0; c < row.Length; c++)
        {
            byJaggedRows += row[c];
        }
    }
    double jaggedMs = watch.Elapsed.TotalMilliseconds;

    Console.WriteLine($"round {round}: sums {byRows} {byColumns} {byJaggedRows}");
    Console.WriteLine($"  columns / rows: {columnsMs / rowsMs:F1}x slower, rows / jagged rows: {rowsMs / jaggedMs:F1}x");
}
