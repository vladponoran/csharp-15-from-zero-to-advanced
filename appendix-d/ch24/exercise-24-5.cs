// Exercise 24.5: a two-dimensional grid of any element type
var seats = new Grid<char>(2, 4);
seats.Fill('.');
seats[0, 1] = 'X';
seats[1, 3] = 'X';
Print(seats);
Console.WriteLine($"taken: {seats.Count('X')}, free: {seats.Count('.')}");

Grid<char> turned = seats.Transpose();
Console.WriteLine($"transposed to {turned.Rows}x{turned.Columns}:");
Print(turned);

var shelves = new Grid<string?>(2, 2);
shelves[0, 0] = "Dune";
Console.WriteLine($"empty slots: {shelves.Count(null)}");

try
{
    seats[2, 0] = 'X';
}
catch (IndexOutOfRangeException e)
{
    Console.WriteLine(e.Message);
}

static void Print<T>(Grid<T> grid)
{
    for (int row = 0; row < grid.Rows; row++)
    {
        var line = new string[grid.Columns];
        for (int column = 0; column < grid.Columns; column++)
        {
            line[column] = grid[row, column]?.ToString() ?? "-";
        }
        Console.WriteLine("  " + string.Join(" ", line));
    }
}

class Grid<T>
{
    private readonly T[] cells;

    public Grid(int rows, int columns)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);
        Rows = rows;
        Columns = columns;
        cells = new T[rows * columns];
    }

    public int Rows { get; }
    public int Columns { get; }

    public T this[int row, int column]
    {
        get => cells[IndexOf(row, column)];
        set => cells[IndexOf(row, column)] = value;
    }

    private int IndexOf(int row, int column)
    {
        if ((uint)row >= (uint)Rows || (uint)column >= (uint)Columns)
        {
            throw new IndexOutOfRangeException($"Cell ({row}, {column}) is outside a {Rows}x{Columns} grid.");
        }
        return row * Columns + column;
    }

    public void Fill(T value) => Array.Fill(cells, value);

    public int Count(T value)
    {
        int count = 0;
        foreach (T cell in cells)
        {
            if (EqualityComparer<T>.Default.Equals(cell, value))
            {
                count++;
            }
        }
        return count;
    }

    public Grid<T> Transpose()
    {
        var result = new Grid<T>(Columns, Rows);
        for (int row = 0; row < Rows; row++)
        {
            for (int column = 0; column < Columns; column++)
            {
                result[column, row] = this[row, column];
            }
        }
        return result;
    }
}
