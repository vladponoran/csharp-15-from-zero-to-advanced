// Challenge 10 (solution): Conway's Game of Life
bool[,] grid = new bool[6, 6];
grid[1, 2] = true;                                  // a glider
grid[2, 3] = true;
grid[3, 1] = grid[3, 2] = grid[3, 3] = true;

for (int generation = 0; generation <= 4; generation++)
{
    Console.WriteLine($"generation {generation}:");
    Print(grid);
    grid = Next(grid);
}

static bool[,] Next(bool[,] current)
{
    int rows = current.GetLength(0), columns = current.GetLength(1);
    bool[,] next = new bool[rows, columns];
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < columns; c++)
        {
            int neighbors = CountNeighbors(current, r, c);
            next[r, c] = current[r, c] ? neighbors is 2 or 3 : neighbors == 3;
        }
    }
    return next;
}

static int CountNeighbors(bool[,] cells, int row, int column)
{
    int count = 0;
    for (int dr = -1; dr <= 1; dr++)
    {
        for (int dc = -1; dc <= 1; dc++)
        {
            if (dr == 0 && dc == 0)
            {
                continue;
            }
            int r = row + dr, c = column + dc;
            if (r >= 0 && r < cells.GetLength(0) && c >= 0 && c < cells.GetLength(1) && cells[r, c])
            {
                count++;
            }
        }
    }
    return count;
}

static void Print(bool[,] cells)
{
    for (int r = 0; r < cells.GetLength(0); r++)
    {
        for (int c = 0; c < cells.GetLength(1); c++)
        {
            Console.Write(cells[r, c] ? "# " : ". ");
        }
        Console.WriteLine();
    }
}
