// Listing 10.4: rectangular (multidimensional) arrays
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int[,] table =
{
    { 1, 2, 3, 4 },
    { 5, 6, 7, 8 },
    { 9, 10, 11, 12 },
};
Console.WriteLine($"Rank = {table.Rank}, Length = {table.Length}, rows = {table.GetLength(0)}, columns = {table.GetLength(1)}");
Console.WriteLine($"table[1, 2] = {table[1, 2]}");

for (int r = 0; r < table.GetLength(0); r++)
{
    int rowSum = 0;
    for (int c = 0; c < table.GetLength(1); c++)
    {
        Console.Write($"{table[r, c],4}");
        rowSum += table[r, c];
    }
    Console.WriteLine($"   | row sum {rowSum}");
}

double[,] grid = new double[2, 3];                 // all 0.0
grid[1, 2] = 0.5;
Console.WriteLine($"grid[1, 2] = {grid[1, 2]}, grid[0, 0] = {grid[0, 0]}");

int[,,] cube = new int[2, 3, 4];                    // three dimensions
cube[1, 2, 3] = 99;
Console.WriteLine($"cube: Rank {cube.Rank}, Length {cube.Length}, cube[1, 2, 3] = {cube[1, 2, 3]}");

int[,] transposed = Transpose(table);
Console.WriteLine($"transposed is {transposed.GetLength(0)} x {transposed.GetLength(1)}, transposed[3, 0] = {transposed[3, 0]}");

static int[,] Transpose(int[,] m)
{
    int rows = m.GetLength(0), columns = m.GetLength(1);
    int[,] result = new int[columns, rows];
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < columns; c++)
        {
            result[c, r] = m[r, c];
        }
    }
    return result;
}
