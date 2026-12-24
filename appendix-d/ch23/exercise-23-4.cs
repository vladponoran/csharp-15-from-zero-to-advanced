// Exercise 23.4: a two-dimensional indexer and operators for a grid
Grid a = new Grid(2, 3);
Grid b = new Grid(2, 3);
for (int row = 0; row < a.Rows; row++)
{
    for (int column = 0; column < a.Columns; column++)
    {
        a[row, column] = row * 10 + column;       // the extension indexer's set accessor
        b[row, column] = 1;
    }
}

Console.WriteLine($"a:\n{a.Render()}");
Console.WriteLine($"a + b:\n{(a + b).Render()}");
Console.WriteLine($"a * 2:\n{(a * 2).Render()}");
Console.WriteLine($"sum of a: {a.Sum}, a[1, 2] = {a[1, 2]}");

Grid sameValues = a * 1;
Console.WriteLine($"a == a * 1: {a == sameValues}, SameValues: {a.SameValues(sameValues)}");

try
{
    Grid wrong = a + new Grid(3, 2);
}
catch (ArgumentException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

// The vendor's class: no indexer and no operators
sealed class Grid(int rows, int columns)
{
    private readonly int[] cells = new int[rows * columns];
    public int Rows => rows;
    public int Columns => columns;
    public int Get(int row, int column) => cells[row * columns + column];
    public void Set(int row, int column, int value) => cells[row * columns + column] = value;
}

static class GridExtensions
{
    extension(Grid grid)
    {
        public int this[int row, int column]
        {
            get => grid.Get(row, column);
            set => grid.Set(row, column, value);
        }

        public int Sum
        {
            get
            {
                int total = 0;
                for (int r = 0; r < grid.Rows; r++)
                    for (int c = 0; c < grid.Columns; c++)
                        total += grid[r, c];
                return total;
            }
        }

        public bool SameValues(Grid other)
        {
            if (grid.Rows != other.Rows || grid.Columns != other.Columns) return false;
            for (int r = 0; r < grid.Rows; r++)
                for (int c = 0; c < grid.Columns; c++)
                    if (grid[r, c] != other[r, c]) return false;
            return true;
        }

        public string Render()
        {
            string text = "";
            for (int r = 0; r < grid.Rows; r++)
            {
                for (int c = 0; c < grid.Columns; c++) text += $"{grid[r, c],4}";
                if (r < grid.Rows - 1) text += "\n";
            }
            return text;
        }
    }

    extension(Grid)
    {
        public static Grid operator +(Grid left, Grid right)
        {
            if (left.Rows != right.Rows || left.Columns != right.Columns)
            {
                throw new ArgumentException($"cannot add a {left.Rows}x{left.Columns} grid and a {right.Rows}x{right.Columns} grid");
            }
            Grid result = new Grid(left.Rows, left.Columns);
            for (int r = 0; r < left.Rows; r++)
                for (int c = 0; c < left.Columns; c++)
                    result[r, c] = left[r, c] + right[r, c];
            return result;
        }

        public static Grid operator *(Grid grid, int factor)
        {
            Grid result = new Grid(grid.Rows, grid.Columns);
            for (int r = 0; r < grid.Rows; r++)
                for (int c = 0; c < grid.Columns; c++)
                    result[r, c] = grid[r, c] * factor;
            return result;
        }
    }
}
